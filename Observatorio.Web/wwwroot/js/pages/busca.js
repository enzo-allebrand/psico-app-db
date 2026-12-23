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
        // Finalidade fica recolhida em "Opções": sem ela, abre as opções para o usuário preencher.
        if (!document.getElementById('buscaFinalidade').value.trim()) {
            bootstrap.Collapse.getOrCreateInstance(document.getElementById('opcoesBusca')).show();
            document.getElementById('buscaFinalidade').focus();
            mostrarAlerta('aviso', 'Informe a finalidade da consulta.');
            return;
        }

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
                <div><strong class="text-body">${resp.resultados.length}</strong> resultado(s) para <strong class="text-body">"${escapeHtml(resp.termo)}"</strong></div>
                <div>${tempoSeg} s</div>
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
            const urlDocumento = `/PublicacaoDetalhe/${item.publicacaoId}?versaoId=${item.versaoId}`;
            const versao = item.vigente
                ? `Edição v${item.numeroVersao}`
                : `<span class="obs-tag obs-tag-warning">Edição v${item.numeroVersao} arquivada</span>`;
            const pagina = `p. ${item.numeroImpresso ?? 's/n'} <span class="text-muted">(PDF ${item.numeroArquivo})</span>`;

            const blocoLista = minhasListas.length > 0
                ? `<div class="col-md-5">
                       <form class="d-flex gap-2 form-salvar-lista" data-pub-id="${item.publicacaoId}" data-pg-id="${item.paginaId}">
                           <select name="listaId" class="form-select form-select-sm" required aria-label="Lista de leitura">${optionsListas}</select>
                           <button type="submit" class="btn btn-sm btn-outline-primary text-nowrap">Salvar na lista</button>
                       </form>
                   </div>`
                : '';

            return `
                <article class="obs-card resultado-busca">
                    <h2 class="h6 fw-bold mb-1">
                        <a href="${urlDocumento}" class="text-decoration-none">${escapeHtml(item.titulo)}</a>
                    </h2>
                    <div class="meta-line">${versao} · ${pagina} · conferida em ${fmtData(item.dataConferencia)}</div>

                    <blockquote class="fts-snippet my-3">${htmlTrechoDestacado(item.trechoDestacado)}</blockquote>

                    <div class="resultado-acoes">
                        ${item.temPdfReal
                            ? `<a href="#" data-pdf-acao="visualizar" data-versao-id="${item.versaoId}" data-pagina="${item.numeroArquivo}"><i class="bi bi-file-earmark-pdf"></i>Abrir PDF na página</a>`
                            : ''}
                        <a href="${escapeHtml(item.enderecoOficial)}" target="_blank" rel="noopener"><i class="bi bi-box-arrow-up-right"></i>Fonte oficial</a>
                        <button class="btn btn-link p-0" type="button" data-bs-toggle="collapse" data-bs-target="#${collapseId}" aria-expanded="false">
                            <i class="bi bi-bookmark-plus"></i>Guardar ou anotar
                        </button>
                    </div>

                    <div class="collapse mt-3 pt-3 border-top" id="${collapseId}">
                        <div class="row g-3">
                            ${blocoLista}
                            <div class="${minhasListas.length > 0 ? 'col-md-7' : 'col-12'}">
                                <form class="d-flex gap-2 form-salvar-anotacao" data-pg-id="${item.paginaId}">
                                    <input type="text" name="trecho" class="form-control form-control-sm" placeholder="Nota pessoal sobre este trecho..." aria-label="Nota pessoal" required />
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

    // Resumo do que será gravado no histórico (LGPD), sempre visível; os campos ficam em "Opções".
    function atualizarResumoOpcoes() {
        const finalidade = document.getElementById('buscaFinalidade').value.trim() || 'sem finalidade';
        const prazo = document.getElementById('buscaPrazo').value;
        const arquivadas = document.getElementById('buscaIncluirNaoVigentes').checked ? ' · inclui versões arquivadas' : '';
        document.getElementById('resumoOpcoesBusca').textContent =
            `Fica no seu histórico por ${prazo} dias · ${finalidade}${arquivadas}. Não informe dados pessoais de atendidos.`;
    }

    ['buscaFinalidade', 'buscaPrazo', 'buscaIncluirNaoVigentes'].forEach(id => {
        document.getElementById(id).addEventListener('input', atualizarResumoOpcoes);
        document.getElementById(id).addEventListener('change', atualizarResumoOpcoes);
    });
    atualizarResumoOpcoes();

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
