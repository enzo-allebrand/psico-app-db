(function () {
    // Curador: preenche o modal de catalogação (a API valida a permissão).
    let podeEditar = false;
    let leiSelecionadaId = null;

    async function carregarPainel() {
        try {
            const data = extrairDadosRetorno(await Leis_ObterPainel(leiSelecionadaId));
            renderizarLeis(data.leis);
            renderizarCitacoes(data.citacoes);
            if (podeEditar) {
                preencherModal(data.fontes, data.publicacoes);
            }
        } catch (err) {
            mostrarErroApi(err);
        }
    }

    function preencherModal(fontes, publicacoes) {
        const selFonte = document.getElementById('selectFonteLei');
        if (selFonte) {
            selFonte.innerHTML = fontes.map(f => `<option value="${f.id}">${escapeHtml(f.nome)}</option>`).join('');
        }
        const selPub = document.getElementById('selectPubLei');
        if (selPub) {
            selPub.innerHTML = '<option value="">Ainda não incorporada</option>' +
                publicacoes.map(p => `<option value="${p.id}">${escapeHtml(p.titulo)}</option>`).join('');
        }
    }

    function renderizarLeis(leis) {
        const tbody = document.getElementById('tbodyLeis');
        if (!leis || leis.length === 0) {
            tbody.innerHTML = '<tr><td colspan="5" class="text-center text-muted py-4 small">Nenhuma lei cadastrada.</td></tr>';
            return;
        }

        tbody.innerHTML = leis.map(l => {
            const vigTag = l.situacaoVigencia === 'Em vigor' ? 'obs-tag-success'
                : l.situacaoVigencia === 'Revogada' ? 'obs-tag-danger'
                : l.situacaoVigencia === 'Alterada' ? 'obs-tag-warning' : '';

            return `
                <tr class="${leiSelecionadaId === l.id ? 'table-active' : ''}">
                    <td>
                        <div class="fw-semibold small">Lei nº ${escapeHtml(l.numero)} <span class="text-muted fw-normal">· ${fmtData(l.dataLei)}</span></div>
                        <div class="small text-muted mt-1">${escapeHtml(l.ementa)}</div>
                    </td>
                    <td class="small text-nowrap">
                        <span class="obs-tag ${vigTag}">${escapeHtml(l.situacaoVigencia)}</span>
                        <div class="text-muted mt-1" style="font-size:0.74rem">Verif. ${fmtData(l.dataConferencia)}</div>
                    </td>
                    <td class="small text-nowrap">
                        ${l.noAcervo ? '<span class="obs-tag obs-tag-success">Incorporada</span>' : '<span class="obs-tag obs-tag-warning">Pendente</span>'}
                    </td>
                    <td class="text-center">
                        <div class="fw-bold">${l.totalCitacoesFuncao}</div>
                        <div class="text-muted" style="font-size:0.74rem">${l.publicacoesQueCitam} obra(s)</div>
                    </td>
                    <td class="text-end">
                        <button type="button" class="btn btn-sm btn-outline-secondary btn-filtrar-lei" data-id="${l.id}">Ver citações</button>
                    </td>
                </tr>`;
        }).join('');
    }

    function renderizarCitacoes(citacoes) {
        const btnLimpar = document.getElementById('btnLimparFiltroLei');
        btnLimpar.classList.toggle('d-none', !leiSelecionadaId);

        const lista = document.getElementById('listaCitacoes');
        if (!citacoes || citacoes.length === 0) {
            lista.innerHTML = '<div class="p-4 small text-muted text-center">Nenhuma citação registrada para o filtro selecionado.</div>';
            return;
        }

        lista.innerHTML = citacoes.map(c => `
            <div class="list-group-item bg-transparent small py-3">
                <div class="d-flex justify-content-between align-items-center mb-1">
                    <strong>Lei nº ${escapeHtml(c.leiNumero)}</strong>
                    <span class="obs-tag ${c.versaoVigente ? 'obs-tag-success' : ''}">v${c.numeroVersao}</span>
                </div>
                <a href="/PublicacaoDetalhe/${c.publicacaoId}" class="text-decoration-none d-block mb-1">${escapeHtml(c.publicacaoTitulo)}</a>
                <div class="text-muted" style="font-size:0.78rem">Página impressa ${c.numeroImpresso ?? 's/n'} · PDF ${c.numeroArquivo}</div>
            </div>`).join('');
    }

    document.getElementById('tbodyLeis').addEventListener('click', function (e) {
        const btn = e.target.closest('.btn-filtrar-lei');
        if (!btn) return;
        leiSelecionadaId = parseInt(btn.dataset.id, 10);
        carregarPainel();
    });

    document.getElementById('btnLimparFiltroLei').addEventListener('click', function () {
        leiSelecionadaId = null;
        carregarPainel();
    });

    const formNovaLei = document.getElementById('formNovaLei');
    if (formNovaLei) {
        formNovaLei.addEventListener('submit', async function (e) {
            e.preventDefault();
            try {
                const res = await Leis_CriarLei({
                    numero: formNovaLei.numero.value,
                    dataLei: formNovaLei.dataLei.value,
                    ementa: formNovaLei.ementa.value,
                    situacaoVigencia: formNovaLei.situacaoVigencia.value,
                    dataConferencia: formNovaLei.dataConferencia.value,
                    fonteId: parseInt(formNovaLei.fonteId.value, 10),
                    publicacaoId: formNovaLei.publicacaoId.value ? parseInt(formNovaLei.publicacaoId.value, 10) : null
                });
                bootstrap.Modal.getInstance(document.getElementById('modalNovaLei'))?.hide();
                formNovaLei.reset();
                mostrarAlerta('sucesso', mensagemRetorno(res));
                carregarPainel();
            } catch (err) {
                mostrarErroApi(err);
            }
        });
    }

    obterUsuarioLogado().then(function (usuario) {
        podeEditar = !!(usuario && usuario.isCurador);
        carregarPainel();
    });
})();
