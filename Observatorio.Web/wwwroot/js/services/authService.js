function Auth_Login(email, senha) {
    return Post('api/auth/login', { email: email, senha: senha }, { anonimo: true, semRedirecionar401: true });
}

function Auth_Cadastrar(payload) {
    return Post('api/auth/cadastro', payload, { anonimo: true, semRedirecionar401: true });
}

function Auth_ObterUsuarioLogado() {
    return Get('api/auth/me');
}
