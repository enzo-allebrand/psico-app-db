# Deploy — Psico-Observatório (Api + Web)

A aplicação passou a ter **dois serviços**: `Observatorio.Api` (endpoints, JWT, banco) e `Observatorio.Web`
(páginas + JS). O navegador carrega o Web e chama a API **direto**, então a API precisa de uma URL pública.

> **Repositório público.** Nenhum segredo real fica no git. Senhas, `JWT_SECRET` e connection strings vão só em
> variáveis de ambiente / `.env` / secrets do servidor (o `.gitignore` já ignora `.env` e `appsettings.Development.json`).
> Os valores dos arquivos versionados (`postgres/postgres`, `troque-esta-senha...`, `SUBSTITUA_...`) são exemplos públicos:
> **troque todos em produção.** A API se recusa a subir fora de Development com chave JWT de exemplo.

## 1. O que mudou para quem faz o deploy

| Antes | Agora |
| :--- | :--- |
| 1 imagem `ghcr.io/enzo-allebrand/psico-app-db` | 2 imagens: `ghcr.io/enzo-allebrand/psico-app-db-api` e `ghcr.io/enzo-allebrand/psico-app-db-web` |
| 1 container na porta 8080 | `web` (8080) + `api` (8080 interna; publicar em outra porta/host) |
| Login por cookie do próprio site | JWT emitido pela API (`Jwt__Secret` obrigatório) |
| — | CORS: a API só aceita chamadas da origem do Web (`Cors__AllowedOrigins__0`) |
| — | O Web precisa saber a URL pública da API (`ApiBaseUrl`) |

### Perfil "admin" e banco sem carga (dez/2026)
- **Script a rodar uma vez em cada banco já existente, antes do deploy:** `db/07-perfil-admin.sql` (idempotente;
  acrescenta o perfil `admin` ao `CHECK`/enum de `usuario.perfil`). Confira antes com `\d usuario` no `psql`.
- Primeiro administrador: `UPDATE usuario SET perfil = 'admin' WHERE email = '<seu-email>';` e entrar de novo.
- O autocadastro aceita só `profissional`/`estudante`; curador, gestor e admin são atribuídos na tela Usuários.
- Bancos novos sobem **zerados**: a carga `02-carga-observatorio.sql` saiu do compose. Em bancos que já receberam a
  carga, as contas de exemplo (senha `123456`, inclusive curador e gestor) continuam lá: remova-as ou troque o perfil
  delas para `estudante` (faça backup antes; há tabelas que referenciam `usuario`).
- A API confere o perfil no banco a cada requisição: trocar o perfil de alguém encerra a sessão dessa pessoa.

## 2. Variáveis de ambiente

### `api` (Observatorio.Api)
| Variável | Obrigatória | Exemplo / observação |
| :--- | :--- | :--- |
| `ASPNETCORE_ENVIRONMENT` | sim | `Production` |
| `ConnectionStrings__DbConnection` | sim | `Host=postgres;Port=5432;Database=observatorio_psico;Username=<usuario>;Password=<senha>;` |
| `Jwt__Secret` | sim | ≥ 32 bytes aleatórios. Gerar: `openssl rand -base64 48`. Trocar invalida as sessões abertas. |
| `Cors__AllowedOrigins__0` | sim | URL pública do Web, sem barra final: `https://psico.seudominio.com.br` |
| `Jwt__ExpirationMinutes` | não | padrão `480` (8h, renovadas a cada uso) |
| `Jwt__Issuer` / `Jwt__Audience` | não | padrão `Observatorio.Api` / `Observatorio.Web` |

### `web` (Observatorio.Web)
| Variável | Obrigatória | Exemplo |
| :--- | :--- | :--- |
| `ASPNETCORE_ENVIRONMENT` | sim | `Production` |
| `ApiBaseUrl` | sim | URL pública da API **com barra final**: `https://api-psico.seudominio.com.br/` |

## 3. VPS com Docker Compose (`/opt/stack/apps/psico`)

O workflow (`.github/workflows/deploy.yml`) publica as duas imagens e roda `docker compose pull && docker compose up -d`
na VPS. **O `docker-compose.yml` da VPS não está no repositório** e precisa ser atualizado uma vez:

```yaml
services:
  api:
    image: ghcr.io/enzo-allebrand/psico-app-db-api:latest
    restart: unless-stopped
    env_file: .env            # .env fica só na VPS (chmod 600), nunca no git
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      Cors__AllowedOrigins__0: "https://psico.seudominio.com.br"
    # exponha via proxy reverso (ex.: rede compartilhada com Traefik/Nginx) ou ports: ["8081:8080"]

  web:
    image: ghcr.io/enzo-allebrand/psico-app-db-web:latest
    restart: unless-stopped
    depends_on: [api]
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      ApiBaseUrl: "https://api-psico.seudominio.com.br/"
    # mesmo esquema de exposição que o antigo container "web"
```

`.env` na VPS:
```bash
ConnectionStrings__DbConnection=Host=<host-do-banco>;Port=5432;Database=observatorio_psico;Username=<usuario>;Password=<senha>;
Jwt__Secret=<saida de: openssl rand -base64 48>
```

### Proxy reverso
- Duas rotas: `psico.seudominio.com.br` → `web:8080` e `api-psico.seudominio.com.br` → `api:8080`, ambas com HTTPS.
- A API lê o IP real do cliente em `X-Forwarded-For` (rate limit e logs). O proxy deve **sobrescrever** esse cabeçalho
  com o IP do cliente. Não exponha a porta da API direto na internet sem o proxy na frente.
- Upload de PDF vai até 100 MB: libere esse tamanho no proxy para a rota da API (ex.: Nginx `client_max_body_size 100m;`).

### Conferência pós-deploy
1. `curl https://api-psico.../health` → `{"status":"healthy","database":"connected"}`.
2. `curl https://psico.../health` → `Healthy`.
3. Abrir o Web, fazer login, abrir Acervo e um PDF; com um perfil `estudante`, abrir `/Curadoria` → deve ir para "Acesso negado".
4. No DevTools (aba Network), as chamadas vão para `ApiBaseUrl` e não há erro de CORS.

### Rollback
As imagens antigas continuam no GHCR (`psico-app-db:<sha>`). Para voltar: restaure o compose anterior (um serviço com a
imagem antiga) e rode `docker compose up -d`. O `db/07-perfil-admin.sql` não precisa ser desfeito (só aceita um
valor a mais); antes de voltar, troque quem estiver como `admin` para outro perfil.

## 4. Docker Compose local (repositório)
```bash
export JWT_SECRET=$(openssl rand -base64 48)
docker compose up --build      # Web: http://localhost:8080 | API: http://localhost:8081
```
O compose exige `JWT_SECRET` (falha sem ela) e usa `postgres/postgres` só para o banco local.

## 5. Kubernetes (`k8s/`)
1. `k8s/configmap.yaml`: `ApiBaseUrl` (URL pública da API) e `Cors__AllowedOrigins__0` (URL pública do Web).
2. **Não aplique `k8s/secret.yaml` com os valores do repositório.** Crie os secrets direto no cluster:
   ```bash
   kubectl -n psico-observatorio create secret generic observatorio-secret \
     --from-literal=POSTGRES_USER=<usuario> --from-literal=POSTGRES_PASSWORD=<senha> \
     --from-literal=POSTGRES_DB=observatorio_psico \
     --from-literal=ConnectionStrings__DbConnection='Host=postgres-service;Port=5432;Database=observatorio_psico;Username=<usuario>;Password=<senha>;'
   kubectl -n psico-observatorio create secret generic observatorio-api-secret \
     --from-literal=Jwt__Secret="$(openssl rand -base64 48)"
   ```
3. Imagens: `docker build -f Dockerfile.api -t observatorio-api:latest .` e `docker build -f Dockerfile.web -t observatorio-web:latest .`
   (ou ajuste `image:` nos deployments para as imagens do GHCR).
4. Aplique: `namespace`, `configmap`, `postgres`, `api-deployment`, `api-service`, `app-deployment`, `app-service`.
5. Ingress: um host para `observatorio-web-service` e outro para `observatorio-api-service` (o Ingress não está versionado).

## 6. Segurança — pendências do ambiente
- **Usuário do banco:** hoje a connection string usa `postgres` (superusuário), que **ignora o Row Level Security**.
  Recomendado criar um papel próprio para a aplicação (isso não altera tabelas/colunas), por exemplo:
  ```sql
  CREATE ROLE app_observatorio LOGIN PASSWORD '<senha-forte>' NOSUPERUSER NOBYPASSRLS;
  GRANT CONNECT ON DATABASE observatorio_psico TO app_observatorio;
  GRANT USAGE ON SCHEMA public TO app_observatorio;
  GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO app_observatorio;
  GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO app_observatorio;
  GRANT EXECUTE ON ALL FUNCTIONS IN SCHEMA public TO app_observatorio;
  GRANT EXECUTE ON ALL PROCEDURES IN SCHEMA public TO app_observatorio;
  ```
  Antes de trocar, confirme com os scripts da Etapa 3 se triggers/procedures precisam de `SECURITY DEFINER` ou de grants extras.
- **Senhas padrão:** troque a senha do Postgres se o servidor ainda usa `postgres/postgres`.
- **Senhas dos usuários em MD5** (formato da carga da Etapa 3): migrar para hash com salt é uma melhoria futura.
