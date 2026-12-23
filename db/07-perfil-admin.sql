-- Perfil "admin": a pessoa que mantém os usuários e atribui os perfis (tela Usuários do portal).
-- Roda depois dos scripts da Etapa 3 (01, 04, 05, 06). Idempotente: pode rodar mais de uma vez.
--
-- Primeiro administrador (depois de se cadastrar pelo portal como Psicologia ou Estudante):
--   UPDATE usuario SET perfil = 'admin' WHERE email = 'seu-email@dominio';

DO $$
DECLARE
    tipo_coluna text;
    enum_perfil regtype;
    restricao record;
BEGIN
    SELECT data_type, udt_name::regtype
      INTO tipo_coluna, enum_perfil
      FROM information_schema.columns
     WHERE table_schema = 'public' AND table_name = 'usuario' AND column_name = 'perfil';

    IF tipo_coluna = 'USER-DEFINED' THEN
        -- Perfil como tipo enum: só acrescenta o valor.
        EXECUTE format('ALTER TYPE %s ADD VALUE IF NOT EXISTS %L', enum_perfil, 'admin');
        RETURN;
    END IF;

    -- Perfil como texto com CHECK: troca a restrição pela lista com "admin" (o nome vem do DDL da Etapa 3).
    FOR restricao IN
        SELECT con.conname
          FROM pg_constraint con
         WHERE con.conrelid = 'public.usuario'::regclass
           AND con.contype = 'c'
           AND pg_get_constraintdef(con.oid) ILIKE '%perfil%'
    LOOP
        EXECUTE format('ALTER TABLE public.usuario DROP CONSTRAINT %I', restricao.conname);
    END LOOP;

    ALTER TABLE public.usuario
        ADD CONSTRAINT ck_usuario_perfil
        CHECK (perfil IN ('profissional', 'curador', 'gestor', 'estudante', 'admin'));
END $$;
