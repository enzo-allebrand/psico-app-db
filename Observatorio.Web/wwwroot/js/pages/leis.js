(function () {
    // Curador: preenche o modal de catalogação (a API valida a permissão).
    let podeEditar = false;
    // Citações já carregadas por lei (abrir/fechar de novo não consulta a API outra vez).
    const citacoesPorLei = new Map();

    async function carregarPainel() {
        try {
            const data = extrairDadosRetorno(await Leis_ObterPainel(null));
            citacoesPorLei.clear();
            renderizarLeis(data.leis);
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

    function classeVigencia(situacao) {
        switch (situacao) {
            case 'Em vigor': return 'obs-tag-success';
            case 'Revogada': return 'obs-tag-danger';
            case 'Alterada': return 'obs-tag-warning';
            default: return '';
        }
    }

    function renderizarLeis(leis) {
        const lista = document.getElementById('listaLeis');
        if (!leis || leis.length === 0) {
            lista.innerHTML = '<li class="list-group-item bg-transparent text-center text-muted py-4 small">Nenhuma lei cadastrada.</li>';
            return;
        }

        lista.innerHTML = leis.map(l => `
            <li class="list-group-item bg-transparent lei-item">
                <div class="lei-linha">
                    <div class="min-w-0">
                        <div class="fw-semibold">Lei nº ${escapeHtml(l.numero)} <span class="text-muted fw-normal small">· ${fmtData(l.dataLei)}</span></div>
                        <div class="small text-muted mt-1">${escapeHtml(l.ementa)}</div>
                        <div class="d-flex flex-wrap align-items-center gap-2 mt-2">
                            <span class="obs-tag ${classeVigencia(l.situacaoVigencia)}" title="Verificada em ${fmtData(l.dataConferencia)}">${escapeHtml(l.situacaoVigencia)}</span>
                            ${l.noAcervo ? '' : '<span class="obs-tag obs-tag-warning">Fora do acervo</span>'}
                        </div>
                    </div>
                    <button type="button" class="btn btn-sm btn-outline-secondary btn-citacoes text-nowrap" data-id="${l.id}"
                            aria-expanded="false" aria-controls="citacoes_${l.id}" ${l.totalCitacoesFuncao > 0 ? '' : 'disabled'}>
                        ${l.totalCitacoesFuncao} citação(ões) em ${l.publicacoesQueCitam} obra(s)
                        <i class="bi bi-chevron-down ms-1"></i>
                    </button>
                </div>
                <div class="lei-citacoes d-none" id="citacoes_${l.id}"></div>
            </li>`).join('');
    }

    function htmlCitacoes(citacoes) {
        if (!citacoes || citacoes.length === 0) {
            return '<div class="small text-muted">Nenhuma citação registrada.</div>';
        }

        return citacoes.map(c => `
            <div class="lei-citacao">
                <a href="/PublicacaoDetalhe/${c.publicacaoId}" class="text-decoration-none">${escapeHtml(c.publicacaoTitulo)}</a>
                <div class="meta-line">v${c.numeroVersao}${c.versaoVigente ? ' (vigente)' : ''} · p. ${c.numeroImpresso ?? 's/n'} (PDF ${c.numeroArquivo})</div>
            </div>`).join('');
    }

    async function alternarCitacoes(botao) {
        const leiId = parseInt(botao.dataset.id, 10);
        const area = document.getElementById(`citacoes_${leiId}`);
        const abrir = area.classList.contains('d-none');

        area.classList.toggle('d-none', !abrir);
        botao.setAttribute('aria-expanded', String(abrir));
        botao.querySelector('.bi')?.classList.toggle('bi-chevron-up', abrir);
        botao.querySelector('.bi')?.classList.toggle('bi-chevron-down', !abrir);
        if (!abrir || citacoesPorLei.has(leiId)) {
            if (abrir) area.innerHTML = htmlCitacoes(citacoesPorLei.get(leiId));
            return;
        }

        area.innerHTML = '<div class="small text-muted">Carregando...</div>';
        try {
            const data = extrairDadosRetorno(await Leis_ObterPainel(leiId));
            citacoesPorLei.set(leiId, data.citacoes);
            area.innerHTML = htmlCitacoes(data.citacoes);
        } catch (err) {
            area.innerHTML = '';
            mostrarErroApi(err);
        }
    }

    document.getElementById('listaLeis').addEventListener('click', function (e) {
        const btn = e.target.closest('.btn-citacoes');
        if (btn) {
            alternarCitacoes(btn);
        }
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
