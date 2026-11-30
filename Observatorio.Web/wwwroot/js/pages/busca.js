(function () {
    const form = document.getElementById('formBusca');
    const areaResultados = document.getElementById('areaResultados');
    let minhasListas = [];

    async function carregarListas() {
        try {
            minhasListas = extrairDadosRetorno(await Estudo_ListarListas()) || [];
        } catch {
            minhasListas = [];
        }
    }

    async function executarBusca() {
        const btn = document.getElementById('btnPesquisar');
        btn.disabled = true;
        mostrarAlerta(null, null);

        try {
            const resp = extrairDadosRetorno(await Busca_Pesquisar({
                termo: document.getElementById('buscaTermo').value,
                finalidade: document.getElementById('buscaFinalidade').value,
                prazoGuardaDias: parseInt(document.getElementById('buscaPrazo').value, 10),
                incluirNaoVigentes: document.getElementById('buscaIncluirNaoVigentes').checked
            }));

            renderizarResultados(resp);
        } catch (err) {
            mostrarErroApi(err);
        } finally {
            btn.disabled = false;
        }
    }

    function renderizarResultados(resp) {
        const tempoSeg = (resp.tempoMs / 1000).toFixed(3).replace('.', ',');
        const header = `
            <div class="d-flex flex-wrap align-items-center justify-content-between gap-2 mb-3 small text-muted">
                <div><strong class="text-body">${resp.resultados.length}</strong> ocorrência(s) encontrada(s) para <strong class="text-body">"${escapeHtml(resp.termo)}"</strong></div>
                <div>Tempo de resposta: ${tempoSeg} s</div>
            </div>`;

        if (resp.resultados.length === 0) {
            areaResultados.innerHTML = header + `
                <div class="obs-card p-5 text-center text-muted">
                    <i class="bi bi-search fs-3 d-block mb-2 opacity-50"></i>
                    <div class="fw-semibold text-body mb-1">Nenhum trecho encontrado</div>
                    <div class="small">Tente termos mais amplos ou verifique se deseja incluir versões arquivadas.</div>
                </div>`;
            return;
        }

        const optionsListas = minhasListas
            .map(l => `<option value="${l.id}">${escapeHtml(l.nomeLista)}</option>`)
            .join('');

        const cards = resp.resultados.map(item => {
            const collapseId = `acoes_pg_${item.paginaId}`;
            const pdfBtn = item.temPdfReal
                ? `<a href="#" data-pdf-acao="visualizar" data-versao-id="${item.versaoId}" data-pagina="${item.numeroArquivo}" class="btn btn-sm btn-outline-primary">
                       <i class="bi bi-file-earmark-pdf me-1"></i>Abrir PDF (p. ${item.numeroArquivo})
                   </a>`
                : '';

            const blocoLista = minhasListas.length > 0
                ? `<div class="col-md-5">
                       <form class="d-flex gap-2 form-salvar-lista" data-pub-id="${item.publicacaoId}" data-pg-id="${item.paginaId}">
                           <select name="listaId" class="form-select form-select-sm" required>${optionsListas}</select>
                           <button type="submit" class="btn btn-sm btn-outline-primary text-nowrap">Salvar na lista</button>
                       </form>
                   </div>`
                : '';

            return `
                <article class="obs-card p-4">
                    <div class="d-flex flex-wrap justify-content-between align-items-start gap-2 mb-2">
                        <div>
                            <h2 class="h6 fw-bold mb-1">
                                <a href="/PublicacaoDetalhe/${item.publicacaoId}?versaoId=${item.versaoId}" class="text-decoration-none">
                                    ${escapeHtml(item.titulo)}
                                </a>
                            </h2>
                            <div class="d-flex flex-wrap align-items-center gap-2 small">
                                <span class="obs-tag ${item.vigente ? 'obs-tag-success' : 'obs-tag-warning'}">
                                    Edição v${item.numeroVersao} · ${item.vigente ? 'Vigente' : 'Arquivada'}
                                </span>
                                <span class="obs-tag">Pág. impressa: <strong>${item.numeroImpresso ?? 's/n'}</strong></span>
                                <span class="obs-tag">Pág. do PDF: <strong>${item.numeroArquivo}</strong></span>
                                <span class="text-muted">Conferida em ${fmtData(item.dataConferencia)}</span>
                            </div>
                        </div>
                        <div class="d-flex gap-2">
                            ${pdfBtn}
                            <a href="${escapeHtml(item.enderecoOficial)}" target="_blank" rel="noopener" class="btn btn-sm btn-outline-secondary">
                                Fonte oficial <i class="bi bi-box-arrow-up-right ms-1"></i>
                            </a>
                        </div>
                    </div>

                    <blockquote class="fts-snippet my-3">${htmlTrechoDestacado(item.trechoDestacado)}</blockquote>

                    <div class="d-flex flex-wrap align-items-center justify-content-between gap-2">
                        <a href="/PublicacaoDetalhe/${item.publicacaoId}?versaoId=${item.versaoId}" class="small text-decoration-none">
                            Ver página no documento
                        </a>
                        <button class="btn btn-sm btn-link text-decoration-none p-0" type="button" data-bs-toggle="collapse" data-bs-target="#${collapseId}">
                            <i class="bi bi-bookmark-plus me-1"></i>Guardar em lista ou anotar
                        </button>
                    </div>

                    <div class="collapse mt-3 pt-3 border-top" id="${collapseId}">
                        <div class="row g-3">
                            ${blocoLista}
                            <div class="${minhasListas.length > 0 ? 'col-md-7' : 'col-12'}">
                                <form class="d-flex gap-2 form-salvar-anotacao" data-pg-id="${item.paginaId}">
                                    <input type="text" name="trecho" class="form-control form-control-sm" placeholder="Adicionar nota pessoal de estudo sobre este trecho..." required />
                                    <button type="submit" class="btn btn-sm btn-primary text-nowrap">Salvar nota</button>
                                </form>
                            </div>
                        </div>
                    </div>
                </article>`;
        }).join('');

        areaResultados.innerHTML = header + `<div class="d-flex flex-column gap-3">${cards}</div>`;
    }

    areaResultados.addEventListener('submit', async function (e) {
        if (e.target.classList.contains('form-salvar-lista')) {
            e.preventDefault();
            const f = e.target;
            try {
                const res = await Estudo_AdicionarItemLista(parseInt(f.listaId.value, 10), parseInt(f.dataset.pubId, 10), parseInt(f.dataset.pgId, 10));
                mostrarAlerta('sucesso', mensagemRetorno(res));
            } catch (err) {
                mostrarErroApi(err);
            }
        } else if (e.target.classList.contains('form-salvar-anotacao')) {
            e.preventDefault();
            const f = e.target;
            try {
                const res = await Estudo_CriarAnotacao(parseInt(f.dataset.pgId, 10), f.trecho.value);
                f.reset();
                mostrarAlerta('sucesso', mensagemRetorno(res));
            } catch (err) {
                mostrarErroApi(err);
            }
        }
    });

    form.addEventListener('submit', function (e) {
        e.preventDefault();
        executarBusca();
    });

    carregarListas().then(function () {
        const params = new URLSearchParams(window.location.search);
        const termoInicial = params.get('termo') || params.get('Termo');
        if (termoInicial) {
            document.getElementById('buscaTermo').value = termoInicial;
            executarBusca();
        }
    });
})();
