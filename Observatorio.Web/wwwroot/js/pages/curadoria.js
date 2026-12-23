(function () {
    let filtroOrigem = '';

    async function carregarPainel() {
        try {
            const data = extrairDadosRetorno(await Curadoria_ObterPainel(filtroOrigem));
            renderizarClassificacoes(data.classificacoes);
            renderizarEixosEForm(data.eixos, data.publicacoes);
        } catch (err) {
            mostrarErroApi(err);
        }
    }

    function renderizarClassificacoes(lista) {
        const tbody = document.getElementById('tbodyClassificacoes');
        if (!lista || lista.length === 0) {
            tbody.innerHTML = '<tr><td colspan="4" class="text-center text-muted py-4 small">Nenhuma classificação encontrada.</td></tr>';
            return;
        }

        tbody.innerHTML = lista.map(c => {
            const situacao = c.origem === 'IA'
                ? '<span class="obs-tag obs-tag-warning">Pendente</span>'
                : `<span class="obs-tag obs-tag-success" title="${escapeHtml(c.curadorNome || '')}${c.dataRevisao ? ` em ${fmtData(c.dataRevisao)}` : ''}">Homologada</span>`;

            return `
                <tr>
                    <td class="small"><a href="/PublicacaoDetalhe/${c.publicacaoId}" class="fw-semibold text-decoration-none">${escapeHtml(c.publicacaoTitulo)}</a></td>
                    <td class="small">${escapeHtml(c.eixoNome)}</td>
                    <td class="small">${situacao}</td>
                    <td class="text-end text-nowrap">
                        ${c.origem === 'IA' ? `<button type="button" class="btn btn-sm btn-primary btn-homologar me-1" data-id="${c.id}">Aprovar</button>` : ''}
                        <button type="button" class="btn btn-sm btn-link text-danger btn-excluir-cls" data-id="${c.id}" title="Remover classificação" aria-label="Remover classificação"><i class="bi bi-trash"></i></button>
                    </td>
                </tr>`;
        }).join('');
    }

    function renderizarEixosEForm(eixos, publicacoes) {
        document.getElementById('selectPubCuradoria').innerHTML = publicacoes
            .map(p => `<option value="${p.id}">${escapeHtml(p.titulo)}</option>`).join('');
        document.getElementById('selectEixoCuradoria').innerHTML = eixos
            .map(e => `<option value="${e.id}">${escapeHtml(e.nome)}</option>`).join('');

        document.getElementById('listaEixos').innerHTML = eixos.map(e => `
            <li class="list-group-item bg-transparent px-0 d-flex justify-content-between align-items-center">
                <span>${escapeHtml(e.nome)}</span>
                <span class="obs-tag">${e.revisadasPorCurador} / ${e.totalClassificacoes}</span>
            </li>`).join('');
    }

    document.getElementById('filtroOrigemGroup').addEventListener('click', function (e) {
        const btn = e.target.closest('button[data-origem]');
        if (!btn) return;
        filtroOrigem = btn.dataset.origem;
        this.querySelectorAll('button').forEach(b => b.classList.toggle('active', b === btn));
        carregarPainel();
    });

    document.getElementById('tbodyClassificacoes').addEventListener('click', async function (e) {
        const btnHom = e.target.closest('.btn-homologar');
        if (btnHom) {
            try {
                const res = await Curadoria_Homologar(btnHom.dataset.id);
                mostrarAlerta('sucesso', mensagemRetorno(res));
                carregarPainel();
            } catch (err) {
                mostrarErroApi(err);
            }
            return;
        }

        const btnExc = e.target.closest('.btn-excluir-cls');
        if (btnExc) {
            if (!window.confirm('Remover esta classificação?')) {
                return;
            }
            try {
                const res = await Curadoria_ExcluirClassificacao(btnExc.dataset.id);
                mostrarAlerta('sucesso', mensagemRetorno(res));
                carregarPainel();
            } catch (err) {
                mostrarErroApi(err);
            }
        }
    });

    document.getElementById('formNovaClassificacao').addEventListener('submit', async function (e) {
        e.preventDefault();
        try {
            const res = await Curadoria_CriarClassificacao({
                publicacaoId: parseInt(this.publicacaoId.value, 10),
                eixoId: parseInt(this.eixoId.value, 10),
                origem: this.origem.value
            });
            bootstrap.Modal.getInstance(document.getElementById('modalNovaClassificacao'))?.hide();
            mostrarAlerta('sucesso', mensagemRetorno(res));
            carregarPainel();
        } catch (err) {
            mostrarErroApi(err);
        }
    });

    document.getElementById('formNovoEixo').addEventListener('submit', async function (e) {
        e.preventDefault();
        try {
            const res = await Curadoria_CriarEixo(this.nome.value);
            this.reset();
            mostrarAlerta('sucesso', mensagemRetorno(res));
            carregarPainel();
        } catch (err) {
            mostrarErroApi(err);
        }
    });

    carregarPainel();
})();
