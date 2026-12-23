namespace Observatorio.Domain.DTO.Auth;

// Dados do usuário devolvidos no login e em "me" (sem senha). O front guarda para montar menu e saudação;
// a autorização é sempre feita pela API a partir do token.
public class UsuarioLogadoDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public bool IsCurador { get; set; }
    public bool IsGestor { get; set; }
    public bool IsAdmin { get; set; }
}

// Resultado do LoginService: a controller emite o token a partir do Auth.
public class LoginResultadoDTO
{
    public AuthData Auth { get; set; } = null!;
    public UsuarioLogadoDTO Usuario { get; set; } = null!;
}
