// Manutenção de usuários (só administrador).
function Usuarios_Listar() {
    return Get('api/usuarios');
}

function Usuarios_AlterarPerfil(id, perfil) {
    return Put(`api/usuarios/${encodeURIComponent(id)}/perfil`, { perfil: perfil });
}
