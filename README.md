# Portal Psico-Observatório CREPOP — Aplicação Web (.NET 10 + Razor Pages + Dapper + PostgreSQL)

Aplicação web em **Clean Architecture** construída sobre o banco de dados finalizado na pasta `../etapa3`, **sem adicionar nenhuma tabela ou coluna extra ao schema do banco**.

## Arquitetura (Clean Architecture)

- **`Observatorio.Domain`** — Entidades fiéis ao DDL da Etapa 3 e DTOs de leitura.
- **`Observatorio.Application`** — Interfaces de repositórios e serviços de aplicação (`AuthService`).
- **`Observatorio.Infra`** — Acesso direto ao PostgreSQL via **Npgsql + Dapper**, propagando `SET LOCAL app.current_user_id` (para **Row Level Security**) e `Application Name=ObservatorioPortal.Web` (para `log_auditoria`).
- **`Observatorio.Web`** — ASP.NET Core 10 Razor Pages, Autenticação por Cookie baseada na tabela `usuario`, autorização por perfis (`profissional`, `curador`, `gestor`, `estudante`), alternância de **Modo Claro / Modo Escuro**, sidebar redimensionável/minimizável e endpoint `/health`.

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
Acesse: `http://localhost:8080`.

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
1. Ajuste a connection string em `Observatorio.Web/appsettings.Development.json` apontando para o seu PostgreSQL com os scripts `01` a `06` executados.
2. Execute:
```bash
dotnet run --project Observatorio.Web
```
Acesse: `http://localhost:5180`.

### 3. Deploy em Kubernetes (`k8s/`)
```bash
docker build -t observatorio-web:latest .
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/configmap.yaml
kubectl apply -f k8s/secret.yaml
kubectl apply -f k8s/postgres.yaml
kubectl apply -f k8s/app-deployment.yaml
kubectl apply -f k8s/app-service.yaml
```
