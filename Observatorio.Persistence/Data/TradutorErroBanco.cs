using Npgsql;

namespace Observatorio.Persistence.Data;

// Regras de negócio que o próprio banco garante (triggers com RAISE EXCEPTION, UNIQUE, CHECK, FK, tamanho
// de coluna) viram mensagem para o usuário. Devolve null quando a exceção não é uma dessas regras: aí é
// erro real (o ErroApi registra no log e devolve a mensagem genérica com o código).
public static class TradutorErroBanco
{
    public const string MensagemFalhaBanco = "Não foi possível concluir a operação no servidor de dados. Tente novamente.";

    public static string? TraduzirRegra(Exception ex)
    {
        if (ex is not PostgresException pg)
        {
            return null;
        }

        if (pg.SqlState == PostgresErrorCodes.RaiseException)
        {
            var msg = pg.MessageText ?? string.Empty;

            if (msg.Contains("CPF", StringComparison.OrdinalIgnoreCase))
            {
                return "Operação bloqueada pela política de privacidade e sigilo profissional: não é permitido inserir CPF ou dados identificadores de pessoas atendidas neste campo.";
            }

            if (msg.Contains("nao pode ser apagada", StringComparison.OrdinalIgnoreCase))
            {
                return "Por política de preservação documental, versões arquivadas do acervo não podem ser excluídas.";
            }

            if (msg.Contains("perfil curador", StringComparison.OrdinalIgnoreCase))
            {
                return "Somente usuários com perfil de Curador podem homologar classificações temáticas.";
            }

            return msg;
        }

        if (pg.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return pg.ConstraintName switch
            {
                "usuario_email_key" => "Já existe uma conta cadastrada com este endereço de e-mail.",
                "uq_versao_vigente" => "Já existe uma versão vigente cadastrada para esta publicação.",
                "classificacao_publicacao_id_eixo_id_key" => "Esta publicação já está associada a este eixo temático.",
                "lei_numero_key" => "Já existe uma lei cadastrada com este número.",
                "pagina_versao_id_numero_arquivo_key" => "Já existe uma página registrada com este número de arquivo nesta versão.",
                "itemlista_lista_id_publicacao_id_pagina_id_key" => "Este item já consta nesta lista de leitura.",
                "categoria_nome_key" => "Já existe uma categoria com este nome.",
                "eixo_nome_key" => "Já existe um eixo temático com este nome.",
                _ => "Este registro já existe no sistema."
            };
        }

        if (pg.SqlState == PostgresErrorCodes.CheckViolation)
        {
            return pg.ConstraintName switch
            {
                "consulta_prazo_guarda_dias_check" => "O prazo de retenção da consulta deve estar entre 1 e 365 dias.",
                "vinculoedicao_check" => "Selecione duas publicações diferentes para vincular edições.",
                _ => "Os dados informados não atendem às regras de validação do sistema."
            };
        }

        if (pg.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return "Não foi possível concluir a operação pois há registros relacionados ou a referência informada não existe.";
        }

        if (pg.SqlState == PostgresErrorCodes.StringDataRightTruncation)
        {
            return "Um dos textos informados excede o tamanho permitido.";
        }

        return null;
    }
}
