(function () {
    const form = document.getElementById('formCadastro');
    if (!form) return;

    form.addEventListener('submit', async function (e) {
        e.preventDefault();
        const btn = document.getElementById('btnCadastrar');
        btn.disabled = true;
        mostrarAlerta(null, null, 'alertaCadastro');

        try {
            await Auth_Cadastrar({
                nome: form.nome.value,
                email: form.email.value,
                senha: form.senha.value,
                confirmarSenha: form.confirmarSenha.value,
                perfil: form.perfil.value,
                municipio: form.municipio.value
            });

            window.location.href = '/Login?criado=1';
        } catch (err) {
            mostrarErroApi(err, 'alertaCadastro');
        } finally {
            btn.disabled = false;
        }
    });
})();
