// Tela Usuários: o administrador troca o perfil de cada pessoa direto na lista (a API valida e grava).
(function () {
    const PERFIS = [
        { valor: 'profissional', nome: 'Psicologia' },
        { valor: 'estudante', nome: 'Estudante' },
        { valor: 'curador', nome: 'Curadoria' },
        { valor: 'gestor', nome: 'Gestão' },
        { valor: 'admin', nome: 'Administração' }
    ];

    let usuarios = [];
    let meuId = null;

    async function carregar() {
        try {
            usuarios = extrairDadosRetorno(await Usuarios_Listar()) || [];
            renderizar();
        } catch (err) {
            mostrarErroApi(err);
        }
    }

    function filtrados() {
        const termo = document.getElementById('filtroUsuario').value.trim().toLowerCase();
        const perfil = document.getElementById('filtroPerfilUsuario').value;

        return usuarios.filter(u =>
            (!perfil || u.perfil === perfil)
            && (!termo || `${u.nome} ${u.email} ${u.municipio}`.toLowerCase().includes(termo)));
    }

    function renderizar() {
        const tbody = document.getElementById('tbodyUsuarios');
        const lista = filtrados();
        if (lista.length === 0) {
            tbody.innerHTML = '<tr><td colspan="3" class="text-center text-muted py-4 small">Nenhum usuário encontrado.</td></tr>';
            return;
        }

        tbody.innerHTML = lista.map(u => {
            const ehVoce = u.id === meuId;
            const opcoes = PERFIS.map(p => `<option value="${p.valor}" ${p.valor === u.perfil ? 'selected' : ''}>${p.nome}</option>`).join('');

            return `
                <tr>
                    <td>
                        <div class="fw-semibold">${escapeHtml(u.nome)}${ehVoce ? ' <span class="obs-tag ms-1">Você</span>' : ''}</div>
                        <div class="meta-line">${escapeHtml(u.email)}</div>
                    </td>
                    <td class="small">${escapeHtml(u.municipio)}</td>
                    <td>
                        <select class="form-select form-select-sm select-perfil" data-id="${u.id}" data-atual="${escapeHtml(u.perfil)}"
                                aria-label="Perfil de ${escapeHtml(u.nome)}" ${ehVoce ? 'disabled title="O próprio perfil não pode ser alterado aqui."' : ''}>
                            ${opcoes}
                        </select>
                    </td>
                </tr>`;
        }).join('');
    }

    document.getElementById('tbodyUsuarios').addEventListener('change', async function (e) {
        const select = e.target.closest('.select-perfil');
        if (!select) return;

        const id = parseInt(select.dataset.id, 10);
        const anterior = select.dataset.atual;
        const novo = select.value;
        const usuario = usuarios.find(u => u.id === id);
        const nomeNovo = PERFIS.find(p => p.valor === novo)?.nome || novo;

        if (!window.confirm(`Alterar o perfil de ${usuario?.nome || 'este usuário'} para ${nomeNovo}?`)) {
            select.value = anterior;
            return;
        }

        select.disabled = true;
        try {
            const res = await Usuarios_AlterarPerfil(id, novo);
            if (usuario) usuario.perfil = novo;
            select.dataset.atual = novo;
            mostrarAlerta('sucesso', mensagemRetorno(res));
        } catch (err) {
            select.value = anterior;
            mostrarErroApi(err);
        } finally {
            select.disabled = false;
        }
    });

    let espera = null;
    document.getElementById('formFiltroUsuarios').addEventListener('submit', e => e.preventDefault());
    document.getElementById('filtroUsuario').addEventListener('input', function () {
        clearTimeout(espera);
        espera = setTimeout(renderizar, 200);
    });
    document.getElementById('filtroPerfilUsuario').addEventListener('change', renderizar);

    obterUsuarioLogado().then(function (usuario) {
        meuId = usuario ? usuario.id : null;
        carregar();
    });
})();
