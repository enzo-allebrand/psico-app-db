# Portal Psico-Observatório CREPOP — Aplicação Web (.NET 10 + Razor Pages + Dapper + PostgreSQL)

Aplicação web em **Clean Architecture** construída sobre o banco de dados finalizado na pasta `../etapa3`, **sem adicionar nenhuma tabela ou coluna extra ao schema do banco**.

## Arquitetura (camadas)

API e front sobem separados: o navegador carrega o `Observatorio.Web` e o JS chama o `Observatorio.Api`.

| Projeto | Papel |
| :--- | :--- |
| `Observatorio.Api` | Controllers enxutas (`ObservatorioControllerBase`), JWT (`Auth/JwtIssuerOptions`), policies por perfil (`Auth/Politicas`), tratamento central de erros (`Erros/ErroApi` + `LogErroActionFilter`), rate limit, CORS, cabeçalhos de segurança e `/health`. |
| `Observatorio.Web` | Razor Pages vazias + JS (`wwwroot/js/core`, `services`, `pages`). Sem acesso ao banco; o controle de acesso às telas (`core/controleAcesso.js`) consulta `api/acesso/verificar-tela`. |
| `Observatorio.Application` | Services com as regras de aplicação (`LoginService`, `UsuarioService`, `AcervoService`...) e `LogErroService`. |
| `Observatorio.Domain` | Entidades fiéis ao DDL da Etapa 3, DTOs, `RetornoApi`, `AuthData`, exceções de domínio e interfaces (services e repositórios). |
| `Observatorio.Persistence` | Acesso ao PostgreSQL via **Npgsql + Dapper** com SQL escrito à mão, propagando `app.current_user_id` (**Row Level Security**) e `Application Name=ObservatorioPortal.Web` (`log_auditoria`). `TradutorErroBanco` transforma regras do banco (triggers, UNIQUE, CHECK) em mensagens. |
| `Observatorio.Infrastructure` | Extração de texto de PDF (PdfPig). |
| `Observatorio.Common` | `SqlSeguro`, `CatalogoTelas`, `Criptografia`, `JsonLog`. |
| `Observatorio.Tests` | xUnit + NSubstitute. |

**Nenhuma tabela ou coluna foi adicionada ao schema.** A auditoria de dados continua no banco (`log_auditoria`); erros da aplicação vão para o log da API com um código que o usuário vê na tela.

### Contrato da API
Toda resposta é `{ status, data, message, token, codigoErro }`: `success`; `aviso` (HTTP 400 — validação ou regra do banco); `error` (401 sessão / 500 erro inesperado com `codigoErro`); `acesso_negado` (403 — perfil sem permissão).

### Segurança
- **Sessão:** JWT (HMAC-SHA256) emitido no login, guardado no cookie `CP-Token` e enviado no header `Authorization`. Validade de 8h, renovada a cada resposta (sessão deslizante). Claims: `sub` = `{idUsuario}.{perfil}` e `Permissao`; sem dados pessoais no token.
- **Autorização:** `FallbackPolicy` exige login em todo endpoint; Curadoria e escrita no acervo/leis exigem `Curador`; Gestão e Auditoria exigem `GestorOuCurador`. O id do usuário vem sempre do token (anti-IDOR).
- **SQL injection:** todo valor entra como parâmetro Dapper (`@Nome`); nunca interpolar/concatenar no SQL. `LIKE/ILIKE` usa `SqlSeguro.EscaparLike` + `ESCAPE ''`, quantidades passam por `SqlSeguro.Limitar` e identificadores dinâmicos só por lista fixa (`SqlSeguro.Identificador`). O teste `SqlInjectionGuardTests` varre os repositórios e falha se encontrar SQL montado dinamicamente.
- **Pendências (dependem do banco/DBA):** a aplicação conecta como `postgres` (superusuário ignora RLS — criar um papel próprio sem `BYPASSRLS` e com `GRANT` mínimo); senhas da carga em MD5 sem salt.

## Recursos do Banco Exercitados Diretamente

| Recurso PostgreSQL (Etapa 3) | Onde a Aplicação Usa |
| :--- | :--- |
| Índice `GIN` (`idx_pagina_texto_gin`) + `to_tsvector` + `ts_headline` | `/Busca` (com cronômetro em ms validando `RNF-N01 <= 2s`) |
| Procedure `registrar_nova_versao()` + `uq_versao_vigente` (`RN-N01`) | `/PublicacaoDetalhe/{id}` (registro atômico de nova versão + upload `BYTEA`) |
| Trigger `trg_impede_delete_versao` (`RN-N02`) | `/PublicacaoDetalhe/{id}` (botão de teste de exclusão bloqueada pelo banco) |
| Function `versao_vigente(id)` | `/Acervo` e `/PublicacaoDetalhe/{id}` |
| Function `total_citacoes_lei(id)` | `/Leis` |
| Triggers `trg_valida_curador_classificacao`, `trg_sincroniza_revisao_classificacao` e `trg_auditoria_*` | `/Curadoria`, `/Acervo` e `/Auditoria` |
| Triggers `trg_guardrail_anotacao`, `trg_guardrail_consulta` e `trg_guardrail_listaleitura` (`RNF-N03`) | `/Busca` e `/Estudo` (bloqueiam CPF com `RAISE EXCEPTION`) |
| Políticas **RLS** (`app.current_user_id`) | `/Estudo` (listas, anotações e consultas isoladas por usuário logado) |
| View `vw_metricas_uso_gestora` + Procedure `expurgar_consultas_vencidas()` (`RN-N05`) | `/Gestao` |

## Como Rodar

### 1. Com Docker Compose (Recomendado — sobe Postgres 17 já com `etapa3/01..06` + Aplicação)
```bash
cd aplicacao
docker compose up --build
```
Antes, defina `JWT_SECRET` (≥ 32 bytes aleatórios), por exemplo `export JWT_SECRET=$(openssl rand -base64 48)`. Acesse: `http://localhost:8080` (API em `http://localhost:8081`). Deploy em VPS/Kubernetes: veja `DEPLOY.md`.

### Contas iniciais da carga (`02-carga-observatorio.sql`)
Senha padrão da carga inicial (armazenada com `md5`): `123456`

| Perfil | E-mail | Município |
| :--- | :--- | :--- |
| `profissional` | `ana.silva@cras.rs.gov.br` | Três de Maio |
| `profissional` | `marcos.costa@caps.rs.gov.br` | Santa Rosa |
| `curador` | `helena.becker@observatorio.setrem.br` | Três de Maio |
| `gestor` | `carla.mendes@observatorio.setrem.br` | Santa Rosa |
| `estudante` | `laura.schmidt@setrem.edu.br` | Horizontina |

### 2. Localmente com `.NET 10` (`appsettings.Development.json`)
1. Em `Observatorio.Api/appsettings.Development.json`, ajuste `ConnectionStrings:DbConnection` para o seu PostgreSQL com os scripts `01` a `06` executados (em Development a chave JWT placeholder do `appsettings.json` é aceita).
2. Suba a API e o front (dois terminais):
```bash
dotnet run --project Observatorio.Api   # http://localhost:5181
dotnet run --project Observatorio.Web   # http://localhost:5180
```
Acesse: `http://localhost:5180`.

### 3. Deploy em Kubernetes (`k8s/`)
```bash
docker build -f Dockerfile.api -t observatorio-api:latest .
docker build -f Dockerfile.web -t observatorio-web:latest .
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/configmap.yaml   # ajuste ApiBaseUrl e Cors__AllowedOrigins__0
kubectl apply -f k8s/secret.yaml      # troque senha do banco e Jwt__Secret
kubectl apply -f k8s/postgres.yaml
kubectl apply -f k8s/api-deployment.yaml
kubectl apply -f k8s/api-service.yaml
kubectl apply -f k8s/app-deployment.yaml
kubectl apply -f k8s/app-service.yaml
```
