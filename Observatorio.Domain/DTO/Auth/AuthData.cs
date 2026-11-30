using Observatorio.Domain.Enums;
using Observatorio.Domain.Exceptions;

namespace Observatorio.Domain.DTO.Auth;

// Usuário autenticado, lido do JWT validado. Services recebem o AuthData: o id do usuário vem do
// token, nunca do corpo da requisição (anti-IDOR). Nome, e-mail e município não trafegam no token.
public class AuthData
{
    public int IdUsuario { get; set; }
    public TipoUsuario Permissao { get; set; }

    public bool EhCurador => Permissao == TipoUsuario.Curador;
    public bool EhGestor => Permissao == TipoUsuario.Gestor;

    public AuthData(int idUsuario, TipoUsuario permissao)
    {
        IdUsuario = idUsuario;
        Permissao = permissao;
    }

    // Formato do claim "sub": "{IdUsuario}.{Permissao}".
    public string ToTokenSubject()
        => $"{IdUsuario}.{(int)Permissao}";

    public static AuthData Parse(string? sub)
    {
        var partes = (sub ?? string.Empty).Split('.');
        if (partes.Length != 2
            || !int.TryParse(partes[0], out var idUsuario) || idUsuario <= 0
            || !int.TryParse(partes[1], out var permissao) || !Enum.IsDefined(typeof(TipoUsuario), permissao))
        {
            throw new NaoAutenticadoException("Sessão inválida ou expirada.");
        }

        return new AuthData(idUsuario, (TipoUsuario)permissao);
    }

    public override string ToString()
        => ToTokenSubject();
}
