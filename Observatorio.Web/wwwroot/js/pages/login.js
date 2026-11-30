(function () {
    const form = document.getElementById('formLogin');
    if (!form) return;

    // Já autenticado (token válido no cookie): vai direto para o início.
    if (getUsuarioLogado()) {
        window.location.replace('/');
        return;
    }

    const params = new URLSearchParams(window.location.search);
    if (params.get('criado') === '1') {
        mostrarAlerta('sucesso', 'Conta criada com sucesso. Faça login para acessar o portal.', 'alertaLogin');
    }

    form.addEventListener('submit', async function (e) {
        e.preventDefault();
        const btn = document.getElementById('btnEntrar');
        btn.disabled = true;
        mostrarAlerta(null, null, 'alertaLogin');

        try {
            const resp = await Auth_Login(form.email.value, form.senha.value);
            salvarSessaoUsuario(extrairDadosRetorno(resp), resp.token);

            const returnUrl = params.get('ReturnUrl');
            if (returnUrl && returnUrl.startsWith('/') && !returnUrl.startsWith('//') && !returnUrl.startsWith('/\\')) {
                window.location.href = returnUrl;
            } else {
                window.location.href = '/';
            }
        } catch (err) {
            mostrarErroApi(err, 'alertaLogin');
        } finally {
            btn.disabled = false;
        }
    });
})();
