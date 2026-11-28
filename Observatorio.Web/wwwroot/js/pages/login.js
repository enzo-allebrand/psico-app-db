(function () {
    const form = document.getElementById('formLogin');
    if (!form) return;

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
            await loginService.entrar(form.email.value, form.senha.value);

            const returnUrl = params.get('ReturnUrl');
            if (returnUrl && returnUrl.startsWith('/') && !returnUrl.startsWith('//')) {
                window.location.href = returnUrl;
            } else {
                window.location.href = '/';
            }
        } catch (err) {
            mostrarAlerta('erro', err.message, 'alertaLogin');
        } finally {
            btn.disabled = false;
        }
    });
})();
