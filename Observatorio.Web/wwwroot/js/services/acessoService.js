function Acesso_VerificarTela(url) {
    return Get(`api/acesso/verificar-tela?url=${encodeURIComponent(url)}`);
}
