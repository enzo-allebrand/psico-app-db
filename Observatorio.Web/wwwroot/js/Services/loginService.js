const loginService = {
    entrar: (email, senha) => requester.post('/api/auth/login', { email, senha })
};
