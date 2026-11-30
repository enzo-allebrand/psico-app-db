// Controle de acesso das telas autenticadas (carregado só no _Layout).
// Sem token: vai para o login (com ReturnUrl). Com token: pergunta à API se o perfil pode abrir a tela;
// se não puder, vai para /AcessoNegado. O conteúdo fica oculto (classe "acesso-pendente" no <html>) até a resposta.
(function () {
    const htmlEl = document.documentElement;

    function liberarTela() {
        htmlEl.classList.remove('acesso-pendente');
    }

    if (!ObterToken()) {
        RedirecionarLogin();
        return;
    }

    async function verificar() {
        try {
            const resp = await Acesso_VerificarTela(window.location.pathname);
            const dados = extrairDadosRetorno(resp);
            if (dados && dados.permitido === true) {
                liberarTela();
            } else {
                RedirecionarAcessoNegado();
            }
        } catch (err) {
            if (err && err.redirecionando) return;
            // Falha na verificação (API indisponível, erro inesperado): mostra a tela com o erro; a API segue validando cada chamada.
            liberarTela();
            mostrarErroApi(err);
        }
    }

    // Após o DOMContentLoaded os services (Acesso_VerificarTela) já foram carregados.
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', verificar);
    } else {
        verificar();
    }
})();
