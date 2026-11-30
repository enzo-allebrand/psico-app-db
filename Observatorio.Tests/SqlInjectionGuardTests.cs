using System.Text;
using System.Text.RegularExpressions;

namespace Observatorio.Tests;

// Guarda estática contra SQL montado dinamicamente no Observatorio.Persistence (regras do SqlSeguro):
//  - nenhuma string interpolada ($"", $@"", @$"", $""") — valor vindo de fora só entra como parâmetro Dapper;
//  - nada de string.Format / String.Concat / string.Join / StringBuilder;
//  - nenhuma concatenação (+ ou +=) envolvendo string literal;
//  - todo LIKE/ILIKE declara ESCAPE (o valor passa por SqlSeguro.EscaparLike).
// O código é lido por um lexer simples (comentários são ignorados e literais são separados do código),
// então "+" dentro do texto SQL (ex.: data_hora + make_interval(...)) não é falso positivo.
public class SqlInjectionGuardTests
{
    [Fact]
    public void Persistence_NaoDeveMontarSqlDinamicamente()
    {
        var arquivos = ArquivosPersistence();
        var violacoes = new List<string>();
        var literaisSql = 0;

        foreach (var arquivo in arquivos)
        {
            var codigo = File.ReadAllText(arquivo);
            var relativo = Path.GetRelativePath(RaizRepositorio(), arquivo);
            violacoes.AddRange(DetectorSqlDinamico.Analisar(codigo).Select(v => $"{relativo}:{v}"));
            literaisSql += DetectorSqlDinamico.Tokenizar(codigo).Count(t => t.EhLiteral && DetectorSqlDinamico.PareceSql(t.Texto));
        }

        // Sanidade: se o lexer quebrar e não enxergar nenhum SQL, a guarda passaria em branco.
        Assert.True(arquivos.Count >= 7, $"Poucos arquivos lidos em Observatorio.Persistence: {arquivos.Count}.");
        Assert.True(literaisSql >= 30, $"Poucos literais SQL reconhecidos ({literaisSql}): o lexer da guarda pode estar quebrado.");
        Assert.True(violacoes.Count == 0, "SQL montado dinamicamente:" + Environment.NewLine + string.Join(Environment.NewLine, violacoes));
    }

    [Fact]
    public void Persistence_TodoLikeDeveDeclararEscape()
    {
        var semEscape = new List<string>();
        var likes = 0;

        foreach (var arquivo in ArquivosPersistence())
        {
            foreach (var literal in DetectorSqlDinamico.Tokenizar(File.ReadAllText(arquivo)).Where(t => t.EhLiteral))
            {
                likes += DetectorSqlDinamico.RegexLike.Matches(literal.Texto).Count;
                semEscape.AddRange(DetectorSqlDinamico.LikesSemEscape(literal.Texto)
                    .Select(l => $"{Path.GetFileName(arquivo)}:{literal.Linha}: {l}"));
            }
        }

        Assert.True(likes >= 1, "Nenhum LIKE/ILIKE encontrado: confira se a varredura está lendo os repositórios.");
        Assert.True(semEscape.Count == 0, "LIKE/ILIKE sem ESCAPE:" + Environment.NewLine + string.Join(Environment.NewLine, semEscape));
    }

    // ---- Autoteste do detector: a guarda não pode passar em silêncio ----

    public static TheoryData<string, string> TrechosInseguros => new()
    {
        { "interpolada", "conn.QueryAsync<Usuario>($\"SELECT * FROM usuario WHERE email = '{email}'\");" },
        { "interpolada verbatim", "conn.QueryAsync<Usuario>($@\"SELECT * FROM usuario WHERE id = {id}\");" },
        { "verbatim interpolada", "conn.QueryAsync<Usuario>(@$\"SELECT * FROM usuario WHERE id = {id}\");" },
        { "raw interpolada", "conn.QueryAsync<Usuario>($\"\"\"\n    SELECT * FROM usuario WHERE id = {id}\n    \"\"\");" },
        { "raw interpolada $$", "conn.QueryAsync<Usuario>($$\"\"\"\n    SELECT * FROM t ORDER BY {{coluna}}\n    \"\"\");" },
        { "string.Format", "var sql = string.Format(\"SELECT * FROM usuario WHERE id = {0}\", id); conn.Query(sql);" },
        { "String.Format", "conn.Execute(String.Format(\"DELETE FROM t WHERE id = {0}\", id));" },
        { "String.Concat", "conn.Execute(String.Concat(\"DELETE FROM t WHERE id = \", id));" },
        { "string.Join", "conn.Execute(\"DELETE FROM t WHERE id IN (\" + string.Join(\",\", ids) + \")\");" },
        { "StringBuilder", "var sb = new StringBuilder(); sb.Append(\"SELECT 1\"); conn.Query(sb.ToString());" },
        { "concatenacao depois", "conn.Query(\"SELECT * FROM t WHERE nome = '\" + nome + \"'\");" },
        { "concatenacao antes", "var sql = filtro + \" ORDER BY id\";" },
        { "concatenacao +=", "var sql = \"SELECT * FROM t\"; sql += \" WHERE id = \" + id;" },
        { "concatenacao com raw", "var sql = \"\"\"\n    SELECT * FROM t\n    \"\"\" + filtro;" },
        { "concatenacao com verbatim", "var sql = @\"SELECT * FROM t WHERE x = \" + x;" }
    };

    [Theory]
    [MemberData(nameof(TrechosInseguros))]
    public void Detector_DeveAcusarTrechoInseguro(string caso, string trecho)
    {
        var violacoes = DetectorSqlDinamico.Analisar(trecho);

        Assert.True(violacoes.Count > 0, $"O detector não acusou o caso '{caso}': {trecho}");
    }

    [Theory]
    [InlineData("SELECT * FROM publicacao WHERE titulo ILIKE '%' || @Filtro || '%'")]
    [InlineData("WHERE nome LIKE @Nome")]
    [InlineData("WHERE nome NOT LIKE @Nome AND x ILIKE @Y ESCAPE '\\'")]
    public void Detector_DeveAcusarLikeSemEscape(string sql)
    {
        Assert.NotEmpty(DetectorSqlDinamico.LikesSemEscape(sql));
    }

    [Theory]
    [InlineData("WHERE titulo ILIKE '%' || @Filtro || '%' ESCAPE '\\'")]
    [InlineData("WHERE a LIKE @A ESCAPE '\\' AND b ILIKE @B ESCAPE '\\'")]
    [InlineData("SELECT likes, unlike_count FROM t")]
    public void Detector_DeveAceitarLikeComEscape(string sql)
    {
        Assert.Empty(DetectorSqlDinamico.LikesSemEscape(sql));
    }

    [Fact]
    public void Detector_NaoDeveAcusarCodigoSeguro()
    {
        const string seguro = """
            using Npgsql;
            // Comentário com $"interpolação" e "texto" + concatenação não conta.
            /* string.Format("SELECT {0}", x) dentro de comentário de bloco */
            public class Repo
            {
                public Task<int> Contar() => _db.ExecuteAsync(async (conn, tx) =>
                    await conn.ExecuteScalarAsync<int>(
                        \"\"\"
                        SELECT COUNT(*)
                        FROM consulta
                        WHERE data_hora + make_interval(days => prazo_guarda_dias) < now()
                          AND titulo ILIKE '%' || @Filtro || '%' ESCAPE '\'
                        \"\"\",
                        new { Filtro = SqlSeguro.EscaparLike(filtro), Total = a + b },
                        transaction: tx));

                public void Outro()
                {
                    var csb = new NpgsqlConnectionStringBuilder(raw);
                    var c = '"';
                    var d = '\'';
                    var s = "aspas \" escapadas";
                    var v = @"verbatim com "" aspas";
                    var total = x + 1;
                }
            }
            """;

        var violacoes = DetectorSqlDinamico.Analisar(seguro.Replace("\\\"\\\"\\\"", "\"\"\""));

        Assert.True(violacoes.Count == 0, string.Join(Environment.NewLine, violacoes));
    }

    [Fact]
    public void Tokenizar_DeveSepararLiteraisDeComentariosECodigo()
    {
        const string codigo = "var a = \"x + y\"; // \"comentario\"\nvar b = @\"v\"\"w\" + 1; /* \"bloco\" */ var c = '\"';";

        var literais = DetectorSqlDinamico.Tokenizar(codigo).Where(t => t.EhLiteral).Select(t => t.Texto).ToList();

        Assert.Equal(["x + y", "v\"\"w"], literais);
    }

    private static List<string> ArquivosPersistence()
    {
        var pasta = Path.Combine(RaizRepositorio(), "Observatorio.Persistence");
        Assert.True(Directory.Exists(pasta), $"Pasta não encontrada: {pasta}");

        return Directory.EnumerateFiles(pasta, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Any(p => p is "bin" or "obj"))
            .ToList();
    }

    private static string RaizRepositorio()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Observatorio.sln")))
        {
            dir = dir.Parent;
        }

        Assert.True(dir is not null, $"Observatorio.sln não encontrado subindo a partir de {AppContext.BaseDirectory}.");
        return dir!.FullName;
    }
}

internal static class DetectorSqlDinamico
{
    internal sealed record Token(bool EhLiteral, bool Interpolado, string Texto, int Linha, string Prefixo);

    internal static readonly Regex RegexLike = new(@"\b(I?LIKE)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex RegexSql = new(
        @"\b(SELECT|INSERT|UPDATE|DELETE|FROM|WHERE|CALL|VALUES|RETURNING|JOIN)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex RegexApiProibida = new(
        @"\b(string|String)\s*\.\s*(Format|Concat|Join)\b|\bStringBuilder\b|\bFormattableString\b|\bFormattableStringFactory\b",
        RegexOptions.Compiled);

    internal static bool PareceSql(string texto) => RegexSql.IsMatch(texto);

    public static List<string> Analisar(string codigo)
    {
        var violacoes = new List<string>();
        var tokens = Tokenizar(codigo);

        for (var i = 0; i < tokens.Count; i++)
        {
            var t = tokens[i];
            if (t.EhLiteral)
            {
                if (t.Interpolado)
                {
                    violacoes.Add($"{t.Linha}: string interpolada ({t.Prefixo}) — use parâmetro Dapper (@Nome).");
                }

                var anterior = i > 0 && !tokens[i - 1].EhLiteral ? tokens[i - 1].Texto.TrimEnd() : string.Empty;
                var posterior = i + 1 < tokens.Count && !tokens[i + 1].EhLiteral ? tokens[i + 1].Texto.TrimStart() : string.Empty;
                if (anterior.EndsWith('+') || anterior.EndsWith("+=", StringComparison.Ordinal) || posterior.StartsWith('+'))
                {
                    violacoes.Add($"{t.Linha}: concatenação (+) com string literal — use parâmetro Dapper (@Nome).");
                }
            }
            else
            {
                foreach (Match m in RegexApiProibida.Matches(t.Texto))
                {
                    violacoes.Add($"{t.Linha + ContarLinhas(t.Texto, m.Index)}: {m.Value} — SQL não pode ser montado em runtime.");
                }
            }
        }

        return violacoes;
    }

    // Todo LIKE/ILIKE precisa de ESCAPE na mesma linha, antes do próximo LIKE.
    public static List<string> LikesSemEscape(string sql)
    {
        var resultado = new List<string>();
        foreach (var linha in sql.Split('\n'))
        {
            var matches = RegexLike.Matches(linha);
            for (var i = 0; i < matches.Count; i++)
            {
                var inicio = matches[i].Index + matches[i].Length;
                var fim = i + 1 < matches.Count ? matches[i + 1].Index : linha.Length;
                if (!Regex.IsMatch(linha[inicio..fim], @"\bESCAPE\b", RegexOptions.IgnoreCase))
                {
                    resultado.Add(linha.Trim());
                }
            }
        }

        return resultado;
    }

    // Lexer mínimo de C#: separa código, comentários (descartados) e literais de string/char.
    public static List<Token> Tokenizar(string src)
    {
        var tokens = new List<Token>();
        var codigo = new StringBuilder();
        var linhaCodigo = 1;
        var linha = 1;
        var i = 0;

        void FecharCodigo()
        {
            if (codigo.Length > 0)
            {
                tokens.Add(new Token(false, false, codigo.ToString(), linhaCodigo, string.Empty));
                codigo.Clear();
            }
        }

        void Avancar(int n)
        {
            for (var k = 0; k < n && i < src.Length; k++, i++)
            {
                if (src[i] == '\n')
                {
                    linha++;
                }
            }
        }

        while (i < src.Length)
        {
            var c = src[i];

            if (c == '/' && i + 1 < src.Length && src[i + 1] == '/')
            {
                while (i < src.Length && src[i] != '\n')
                {
                    i++;
                }
                continue;
            }

            if (c == '/' && i + 1 < src.Length && src[i + 1] == '*')
            {
                var fim = src.IndexOf("*/", i + 2, StringComparison.Ordinal);
                Avancar((fim < 0 ? src.Length : fim + 2) - i);
                codigo.Append(' ');
                continue;
            }

            if (c == '\'')
            {
                // Literal de caractere: '"', '\'', '\\'.
                var j = i + 1;
                while (j < src.Length && src[j] != '\'' && src[j] != '\n')
                {
                    j += src[j] == '\\' ? 2 : 1;
                }
                codigo.Append("' '");
                Avancar(Math.Min(j + 1, src.Length) - i);
                continue;
            }

            // Prefixos de string: $, $$..., @, $@, @$.
            var p = i;
            var cifroes = 0;
            var verbatim = false;
            while (p < src.Length && (src[p] == '$' || src[p] == '@'))
            {
                if (src[p] == '$')
                {
                    cifroes++;
                }
                else
                {
                    verbatim = true;
                }
                p++;
            }

            if (p < src.Length && src[p] == '"' && (p == i || !EhParteDeIdentificador(src, i)))
            {
                var prefixo = src[i..p];
                FecharCodigo();
                var linhaLiteral = linha;
                Avancar(p - i);

                var aspas = 0;
                while (i + aspas < src.Length && src[i + aspas] == '"')
                {
                    aspas++;
                }

                string texto;
                if (aspas >= 3)
                {
                    // Raw string literal: termina com a mesma quantidade de aspas.
                    var delimitador = new string('"', aspas);
                    Avancar(aspas);
                    var fim = src.IndexOf(delimitador, i, StringComparison.Ordinal);
                    fim = fim < 0 ? src.Length : fim;
                    texto = src[i..fim];
                    Avancar(fim - i + aspas);
                    prefixo += delimitador;
                }
                else if (verbatim)
                {
                    Avancar(1);
                    var inicio = i;
                    while (i < src.Length)
                    {
                        if (src[i] == '"' && i + 1 < src.Length && src[i + 1] == '"')
                        {
                            Avancar(2);
                            continue;
                        }
                        if (src[i] == '"')
                        {
                            break;
                        }
                        Avancar(1);
                    }
                    texto = src[inicio..Math.Min(i, src.Length)];
                    Avancar(1);
                    prefixo += "\"";
                }
                else
                {
                    Avancar(1);
                    var inicio = i;
                    while (i < src.Length && src[i] != '"' && src[i] != '\n')
                    {
                        Avancar(src[i] == '\\' ? 2 : 1);
                    }
                    texto = src[inicio..Math.Min(i, src.Length)];
                    Avancar(1);
                    prefixo += "\"";
                }

                tokens.Add(new Token(true, cifroes > 0, texto, linhaLiteral, prefixo));
                linhaCodigo = linha;
                continue;
            }

            if (codigo.Length == 0)
            {
                linhaCodigo = linha;
            }
            codigo.Append(c);
            Avancar(1);
        }

        FecharCodigo();
        return tokens;
    }

    private static bool EhParteDeIdentificador(string src, int i)
        => i > 0 && (char.IsLetterOrDigit(src[i - 1]) || src[i - 1] == '_') && src[i] != '$' && src[i] != '@';

    private static int ContarLinhas(string texto, int ate)
        => texto.AsSpan(0, ate).Count('\n');
}
