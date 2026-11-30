(function () {
    // Curador: preenche os modais de cadastro (a API valida a permissão em cada operação).
    let podeEditar = false;

    async function carregarCatalogo() {
        const params = new URLSearchParams();
        const titulo = document.getElementById('filtroTitulo').value.trim();
        const catId = document.getElementById('filtroCategoriaId').value;
        const semCat = document.getElementById('filtroSemCategoria').checked;

        if (titulo) params.set('filtroTitulo', titulo);
        if (catId) params.set('categoriaId', catId);
        if (semCat) params.set('apenasSemCategoria', 'true');

        try {
            const data = extrairDadosRetorno(await Acervo_ListarPublicacoes(params.toString()));
            preencherFiltrosEModais(data);
            renderizarTabela(data.publicacoes);
        } catch (err) {
            mostrarErroApi(err);
        }
    }

    function preencherFiltrosEModais(data) {
        const selectFiltroCat = document.getElementById('filtroCategoriaId');
        const valorAtual = selectFiltroCat.value;
        selectFiltroCat.innerHTML = '<option value="">Todas as categorias</option>' +
            data.categorias.map(c => `<option value="${c.id}">${escapeHtml(c.nome)}</option>`).join('');
        selectFiltroCat.value = valorAtual;

        if (!podeEditar) return;

        const selFonte = document.getElementById('selectFontePub');
        if (selFonte) {
            selFonte.innerHTML = data.fontes.map(f => `<option value="${f.id}">${escapeHtml(f.nome)}</option>`).join('');
        }

        const selObra = document.getElementById('selectObraPub');
        if (selObra) {
            selObra.innerHTML = '<option value="">Nenhuma</option>' +
                data.obras.map(o => `<option value="${o.id}">${escapeHtml(o.titulo)}</option>`).join('');
        }

        const checksCat = document.getElementById('checksCategoriasPub');
        if (checksCat) {
            checksCat.innerHTML = data.categorias.map(c => `
                <div class="form-check">
                    <input class="form-check-input" type="checkbox" name="categoriaIds" value="${c.id}" id="cat_${c.id}" />
                    <label class="form-check-label small" for="cat_${c.id}">${escapeHtml(c.nome)}</label>
                </div>`).join('');
        }

        const optionsPubs = data.publicacoes.map(p => `<option value="${p.id}">${escapeHtml(p.titulo)}</option>`).join('');
        const selAntiga = document.getElementById('selectVinculoAntiga');
        const selRecente = document.getElementById('selectVinculoRecente');
        if (selAntiga) selAntiga.innerHTML = '<option value="">Edição anterior...</option>' + optionsPubs;
        if (selRecente) selRecente.innerHTML = '<option value="">Edição mais recente...</option>' + optionsPubs;
    }

    function renderizarTabela(publicacoes) {
        const tbody = document.getElementById('tbodyPublicacoes');
        if (!publicacoes || publicacoes.length === 0) {
            tbody.innerHTML = '<tr><td colspan="5" class="text-center text-muted py-4 small">Nenhuma publicação encontrada.</td></tr>';
            return;
        }

        tbody.innerHTML = publicacoes.map(p => {
            const cats = p.categorias
                ? `<div class="d-flex flex-wrap gap-1">${p.categorias.split(', ').map(c => `<span class="obs-tag">${escapeHtml(c)}</span>`).join('')}</div>`
                : '<span class="small text-muted">Não categorizada</span>';

            const versaoHtml = p.numeroVersaoVigente
                ? `<span class="obs-tag obs-tag-success">v${p.numeroVersaoVigente}</span><div class="text-muted mt-1">${p.qtdPaginasVigentes} pág.</div>`
                : '<span class="obs-tag obs-tag-warning">Sem arquivo</span>';

            return `
                <tr>
                    <td>
                        <a href="/PublicacaoDetalhe/${p.id}" class="fw-semibold text-decoration-none">${escapeHtml(p.titulo)}</a>
                        ${p.possuiEdicaoMaisRecente ? '<span class="obs-tag obs-tag-warning ms-1">Edição mais recente disponível</span>' : ''}
                        <div class="small text-muted mt-1">${escapeHtml(p.tipo)} · ${escapeHtml(p.fonteNome)}</div>
                    </td>
                    <td class="small text-nowrap">
                        <div>Site: <strong>${fmtData(p.dataSite)}</strong></div>
                        <div class="text-muted">Obra: ${fmtAno(p.dataObra)}</div>
                    </td>
                    <td>${cats}</td>
                    <td class="small text-nowrap">${versaoHtml}</td>
                    <td class="text-end text-nowrap">
                        <a href="/PublicacaoDetalhe/${p.id}" class="btn btn-sm btn-outline-primary">Abrir</a>
                        <a href="${escapeHtml(p.endereco)}" target="_blank" rel="noopener" class="btn btn-sm btn-outline-secondary" title="Abrir página oficial">
                            <i class="bi bi-box-arrow-up-right"></i>
                        </a>
                    </td>
                </tr>`;
        }).join('');
    }

    document.getElementById('formFiltrosAcervo').addEventListener('submit', function (e) {
        e.preventDefault();
        carregarCatalogo();
    });

    const formNovaPub = document.getElementById('formNovaPublicacao');
    if (formNovaPub) {
        formNovaPub.addEventListener('submit', async function (e) {
            e.preventDefault();
            try {
                const fd = new FormData(formNovaPub);
                if (!document.getElementById('chkExtrairNovo').checked) {
                    fd.set('extrairPaginas', 'false');
                }
                const res = extrairDadosRetorno(await Acervo_CriarPublicacao(fd));
                window.location.href = `/PublicacaoDetalhe/${res.publicacaoId}`;
            } catch (err) {
                mostrarErroApi(err);
            }
        });
    }

    const formNovaFonte = document.getElementById('formNovaFonte');
    if (formNovaFonte) {
        formNovaFonte.addEventListener('submit', async function (e) {
            e.preventDefault();
            try {
                const res = await Acervo_CriarFonte({
                    nome: formNovaFonte.nome.value,
                    tipo: formNovaFonte.tipo.value,
                    endereco: formNovaFonte.endereco.value
                });
                formNovaFonte.reset();
                mostrarAlerta('sucesso', mensagemRetorno(res));
                carregarCatalogo();
            } catch (err) {
                mostrarErroApi(err);
            }
        });
    }

    const formNovaCategoria = document.getElementById('formNovaCategoria');
    if (formNovaCategoria) {
        formNovaCategoria.addEventListener('submit', async function (e) {
            e.preventDefault();
            try {
                const res = await Acervo_CriarCategoria({
                    nome: formNovaCategoria.nome.value,
                    descricao: formNovaCategoria.descricao.value
                });
                formNovaCategoria.reset();
                mostrarAlerta('sucesso', mensagemRetorno(res));
                carregarCatalogo();
            } catch (err) {
                mostrarErroApi(err);
            }
        });
    }

    const formNovoVinculo = document.getElementById('formNovoVinculo');
    if (formNovoVinculo) {
        formNovoVinculo.addEventListener('submit', async function (e) {
            e.preventDefault();
            try {
                const res = await Acervo_CriarVinculo({
                    publicacaoAntigaId: parseInt(formNovoVinculo.publicacaoAntigaId.value, 10),
                    publicacaoRecenteId: parseInt(formNovoVinculo.publicacaoRecenteId.value, 10)
                });
                mostrarAlerta('sucesso', mensagemRetorno(res));
                carregarCatalogo();
            } catch (err) {
                mostrarErroApi(err);
            }
        });
    }

    obterUsuarioLogado().then(function (usuario) {
        podeEditar = !!(usuario && usuario.isCurador);
        carregarCatalogo();
    });
})();
