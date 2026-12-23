# Próximos passos de deploy — 23/12/2026

Roteiro para quem tem acesso à VPS (`/opt/stack/apps/...`), aos bancos PostgreSQL e ao GitHub do Enzo. Cobre as três
entregas de 23/12/2026, que estão em branches já enviadas ao GitHub e **ainda não publicadas**:

| Projeto | Repositório | Branch | O que muda no banco |
| :--- | :--- | :--- | :--- |
| Psico-Observatório | `enzo-allebrand/psico-app-db` | `style/interface-clean` | **Script manual** `db/07-perfil-admin.sql` antes do merge |
| BarberShop | `enzo-allebrand/BarberShop` | `improve/painel-admin-e-agendamento` | Nada manual: migrations aplicadas pela API ao subir |
| Norte Finance | `enzo-allebrand/norte-finance` | `chore/conta-sem-categorias-padrao` | Nada |

Em todos os três, o **merge no branch principal dispara o GitHub Actions**, que testa, gera as imagens no GHCR e faz o
deploy na VPS. Não há passo manual de `docker compose pull` se o Actions concluir.

## Regras para quem executar

1. **Backup antes de qualquer comando que altere banco** (`pg_dump`, abaixo). Guarde o caminho do arquivo gerado.
2. **Nada destrutivo sem confirmação explícita do Enzo**: `DELETE`, `DROP`, remover volume, trocar senha de usuário.
   Os passos marcados com ⚠️ exigem essa confirmação.
3. Não registrar senhas, tokens ou connection strings em arquivos versionados nem em mensagens públicas.
4. Commits, se precisar de algum: autor `Enzo Allebrand <enzoedu445@gmail.com>`, **sem** linha `Co-Authored-By`.
5. Faça um projeto por vez, na ordem abaixo, conferindo o resultado antes de passar ao próximo.

## 0. Reconhecimento (só leitura)

```bash
docker ps --format 'table {{.Names}}\t{{.Image}}\t{{.Status}}'
ls /opt/stack/apps
```

Anote o nome do container PostgreSQL de cada aplicação e o usuário/banco usados (estão no `.env`/compose de cada app:
`ConnectionStrings__...`). Nos comandos abaixo, troque `<pg>`, `<usuario>` e `<banco>` pelos valores reais. O banco do
Psico chama-se `observatorio_psico`.

---

## 1. Psico-Observatório (`psico-app-db`)

O que a branch traz:
- interface mais limpa (todas as telas);
- **novo perfil `admin`** com a tela **Administração > Usuários**, onde o admin atribui os perfis;
- autocadastro aceita só `profissional` e `estudante` (antes qualquer pessoa podia se cadastrar como curador ou gestor);
- a API confere o perfil no banco a cada requisição (trocar o perfil de alguém encerra a sessão dessa pessoa);
- o `docker-compose.yml` não aplica mais a carga de exemplo (`02-carga-observatorio.sql`): bancos novos sobem vazios.

O código novo grava o perfil `admin`, que o banco atual **não aceita** até o script rodar. Por isso o script vem antes
do merge.

### 1.1 Backup

```bash
mkdir -p ~/backups
docker exec <pg> pg_dump -U <usuario> -Fc observatorio_psico > ~/backups/observatorio_psico_$(date +%F_%H%M).dump
ls -lh ~/backups/
```

### 1.2 Conferir a coluna `usuario.perfil`

```bash
docker exec -it <pg> psql -U <usuario> -d observatorio_psico -c '\d usuario'
```

Esperado: `perfil` como texto com uma restrição `CHECK (perfil IN ('profissional','curador','gestor','estudante'))`,
ou como tipo enum. **Se o `CHECK` que menciona `perfil` também validar outra coluna, pare e avise o Enzo**: o script
substitui as restrições que citam `perfil`.

### 1.3 Rodar `db/07-perfil-admin.sql`

O script está na branch. Baixe-o para a VPS (repositório público; se não for, use `git clone` com credencial):

```bash
curl -fsSL -o /tmp/07-perfil-admin.sql \
  https://raw.githubusercontent.com/enzo-allebrand/psico-app-db/style/interface-clean/db/07-perfil-admin.sql
cat /tmp/07-perfil-admin.sql   # leia antes de executar
docker exec -i <pg> psql -U <usuario> -d observatorio_psico -v ON_ERROR_STOP=1 < /tmp/07-perfil-admin.sql
docker exec -it <pg> psql -U <usuario> -d observatorio_psico -c '\d usuario'
```

O script é idempotente (pode rodar de novo sem efeito). Depois dele, `perfil` aceita também `admin`.

### 1.4 Publicar

Peça ao Enzo para abrir e fazer o merge do PR `style/interface-clean` → `main` (ou faça, se ele autorizar). Acompanhe o
Actions até o deploy terminar e confira:

```bash
curl -s https://api-psico.enzoallebrand.dev.br/health   # {"status":"healthy","database":"connected"}
curl -s https://psico.enzoallebrand.dev.br/health       # Healthy
```

### 1.5 Primeiro administrador

1. O Enzo cria a conta dele em https://psico.enzoallebrand.dev.br/Cadastro (perfil Psicologia ou Estudante).
2. Promova pelo e-mail que ele informar:

```bash
docker exec -it <pg> psql -U <usuario> -d observatorio_psico \
  -c "UPDATE usuario SET perfil = 'admin' WHERE email = lower('<email-do-enzo>');"
```

3. Ele sai e entra de novo; o menu **Administração > Usuários** aparece. Confirme que a tela lista os usuários.

### 1.6 ⚠️ Contas de exemplo da carga antiga (segurança)

O banco de produção recebeu a carga `02-carga-observatorio.sql`. As contas abaixo existem com a senha `123456`, que está
no histórico público do repositório, e duas têm perfil administrativo:

| E-mail | Perfil |
| :--- | :--- |
| `helena.becker@observatorio.setrem.br` | `curador` |
| `carla.mendes@observatorio.setrem.br` | `gestor` |
| `ana.silva@cras.rs.gov.br` | `profissional` |
| `marcos.costa@caps.rs.gov.br` | `profissional` |
| `laura.schmidt@setrem.edu.br` | `estudante` |

Qualquer pessoa pode entrar como curadora e alterar o acervo. **Com a confirmação do Enzo**, desative as contas sem
apagá-las (apagar quebraria registros que apontam para `usuario`: listas, anotações, consultas, classificações, logs):

```bash
docker exec -it <pg> psql -U <usuario> -d observatorio_psico -c "
  UPDATE usuario
     SET perfil = 'estudante',
         senha  = md5(gen_random_uuid()::text)
   WHERE email IN ('helena.becker@observatorio.setrem.br', 'carla.mendes@observatorio.setrem.br',
                   'ana.silva@cras.rs.gov.br', 'marcos.costa@caps.rs.gov.br', 'laura.schmidt@setrem.edu.br');"
```

A senha vira um hash aleatório (ninguém consegue entrar) e o perfil perde os privilégios. Se o Enzo preferir apagar as
contas e os dados de exemplo (publicações, leis, classificações da carga), isso precisa de um levantamento das FKs e de
um plano aprovado por ele antes; não faça por conta própria.

### 1.7 Rollback

Volte a imagem anterior no compose de `/opt/stack/apps/psico` (tag `<sha>` anterior no GHCR) e `docker compose up -d`.
O script 07 não precisa ser desfeito (só aceita um valor a mais), mas troque quem estiver como `admin` para outro perfil
antes, porque a versão antiga não conhece esse perfil. Em último caso, restaure o backup do passo 1.1 com `pg_restore`.

---

## 2. BarberShop

O que a branch traz:
- **abertura de agenda por profissional** (aba Funcionários > Agenda > Configurar): sempre aberta, semanal (ex.: abre
  domingo 08:00 liberando até sábado) ou próximos N dias. Clientes não agendam além do último dia liberado; o painel
  admin (agendamento manual) e a rotina de horários fixos não são limitados;
- painel admin rápido (antes baixava o histórico inteiro com fotos a cada 15 s);
- revisão e tela de sucesso com protocolo no `/agendar`;
- sessão em cookie renovada a cada resposta, com teto de 12h desde o login (`Jwt__SessaoMaximaHoras`, padrão 12);
- CI com testes e checagem de migrations antes do deploy.

Banco: duas migrations novas (`IndicesAgendamentosPainel` e `AberturaAgendaFuncionario`) só acrescentam índices e
colunas com valor padrão. A API aplica sozinha ao subir (`Database.Migrate()` no `Program.cs`). Nenhum script manual.

Passos:
1. Backup do banco do BarberShop (mesmo comando do 1.1, com o banco do BarberShop).
2. Merge do PR `improve/painel-admin-e-agendamento` → `master` (o Enzo abre o PR). Acompanhe o Actions.
3. Confira `/health` da API do BarberShop, abra `/agendar` e o painel `/admin` (entrar, ver a agenda do dia).
4. Na aba Funcionários, a coluna Agenda deve mostrar "Sempre aberta" para todos (comportamento de antes).
5. Variável opcional: `Jwt__SessaoMaximaHoras` no `.env` da API (se ausente, vale 12).

Rollback: imagem anterior no compose. As colunas novas podem ficar (a versão antiga as ignora).

---

## 3. Norte Finance

A branch só deixa de criar as 7 categorias padrão no cadastro de uma conta nova (o banco e a conta começam zerados; a
categoria "Transferência" continua sendo criada na primeira transferência). Nenhuma mudança de banco; contas existentes
não são afetadas.

Passos: merge do PR `chore/conta-sem-categorias-padrao` → `main`, acompanhar o Actions e conferir
`https://financeiro.enzoallebrand.dev.br/api/health`.

---

## Checklist final

- [ ] Backups gerados (Psico e BarberShop) e caminhos anotados.
- [ ] `db/07-perfil-admin.sql` aplicado no `observatorio_psico` e conferido com `\d usuario`.
- [ ] Três PRs com merge e Actions verde.
- [ ] `/health` das três APIs respondendo.
- [ ] Enzo promovido a `admin` no Psico e tela Usuários conferida.
- [ ] Contas de exemplo do Psico desativadas (⚠️ só com confirmação do Enzo).
