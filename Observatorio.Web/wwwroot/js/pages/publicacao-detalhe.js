(function () {
    const root = document.getElementById('pubDetalheRoot');
    if (!root) return;

    const pubId = parseInt(root.dataset.pubId, 10);
    // Curador: edição de categorias, envio de PDF e remoção de versões (a API valida a permissão).
    let podeEditar = false;
    let versaoAtualId = null;

    async function carregarDetalhe(versaoId) {
        try {
            const data = extrairDadosRetorno(await Acervo_ObterDetalhe(pubId, versaoId));
            versaoAtualId = data.versaoVisualizadaId;
            renderizar(data);
        } catch (err) {
            mostrarErroApi(err);
        }
    }

    function renderizar(data) {
        const pub = data.publicacao;
        const versaoAtual = data.versoes.find(v => v.id === data.versaoVisualizadaId) || null;

        document.title = `${pub.titulo} · Observatório CREPOP`;
        document.getElementById('pubTitulo').textContent = pub.titulo;
        // A obra só aparece quando o título dela é diferente do da publicação (normalmente é o mesmo).
        const obraDiferente = pub.obraTitulo && pub.obraTitulo !== pub.titulo ? ` · Obra: ${pub.obraTitulo}` : '';
        document.getElementById('pubSubtitulo').textContent = `${pub.tipo} · ${pub.fonteNome}${obraDiferente}`;

        const botoesTopo = [];
        if (versaoAtual && versaoAtual.temPdfReal) {
            botoesTopo.push(`<a href="#" data-pdf-acao="visualizar" data-versao-id="${versaoAtual.id}" class="btn btn-primary btn-sm"><i class="bi bi-file-earmark-pdf me-1"></i>Ler PDF (v${versaoAtual.numeroVersao})</a>`);
            botoesTopo.push(`<a href="#" data-pdf-acao="download" data-versao-id="${versaoAtual.id}" data-nome-arquivo="${escapeHtml(nomeArquivoPdf(pub.titulo, versaoAtual.numeroVersao))}" class="btn btn-outline-secondary btn-sm"><i class="bi bi-download me-1"></i>Baixar PDF</a>`);
        }
        botoesTopo.push(`<a href="${escapeHtml(pub.endereco)}" target="_blank" rel="noopener" class="btn btn-outline-secondary btn-sm">Página oficial <i class="bi bi-box-arrow-up-right ms-1"></i></a>`);
        document.getElementById('pubAcoesTopo').innerHTML = botoesTopo.join('');

        const edicaoMaisRecente = data.vinculosEdicao.find(v => v.publicacaoAntigaId === pub.id && v.maisRecente);
        document.getElementById('bannerEdicaoMaisRecente').innerHTML = edicaoMaisRecente
            ? `<div class="alert alert-warning d-flex align-items-center justify-content-between flex-wrap gap-2 py-2 small mb-4">
                   <div><i class="bi bi-info-circle me-2"></i>Existe uma edição mais recente desta obra: <strong>${escapeHtml(edicaoMaisRecente.publicacaoRecenteTitulo)}</strong>.</div>
                   <a href="/PublicacaoDetalhe/${edicaoMaisRecente.publicacaoRecenteId}" class="btn btn-sm btn-warning">Abrir edição atual</a>
               </div>`
            : '';

        document.getElementById('pubDataSite').textContent = fmtData(pub.dataSite);
        document.getElementById('pubDataObra').textContent = fmtAno(pub.dataObra);
        document.getElementById('pubVersaoVigente').textContent = pub.numeroVersaoVigente ? `v${pub.numeroVersaoVigente}` : 'Sem arquivo';
        document.getElementById('pubDataConferencia').textContent = fmtData(pub.dataConferencia);

        const areaCat = document.getElementById('areaCategoriasPub');
        const tags = pub.categorias
            ? `<div class="d-flex flex-wrap gap-1">${pub.categorias.split(', ').map(c => `<span class="obs-tag">${escapeHtml(c)}</span>`).join('')}</div>`
            : '<span class="text-muted">Nenhuma categoria</span>';

        if (podeEditar) {
            const checks = data.todasCategorias.map(c => `
                <div class="form-check mb-0">
                    <input class="form-check-input" type="checkbox" name="categoriaIds" value="${c.id}" id="det_cat_${c.id}" ${data.categoriasSelecionadas.includes(c.id) ? 'checked' : ''} />
                    <label class="form-check-label small" for="det_cat_${c.id}">${escapeHtml(c.nome)}</label>
                </div>`).join('');
            areaCat.innerHTML = `
                <div class="d-flex flex-wrap align-items-center gap-2" id="categoriasLeitura">
                    ${tags}
                    <button type="button" class="btn btn-link btn-sm p-0 text-decoration-none" id="btnEditarCategorias">Editar</button>
                </div>
                <form id="formAtualizarCategorias" class="d-none">
                    <div class="d-flex flex-wrap gap-3 mb-2">${checks}</div>
                    <button type="submit" class="btn btn-sm btn-primary">Salvar</button>
                    <button type="button" class="btn btn-sm btn-link text-decoration-none" id="btnCancelarCategorias">Cancelar</button>
                </form>`;
        } else {
            areaCat.innerHTML = tags;
        }

        const listaVersoes = document.getElementById('listaVersoes');
        if (data.versoes.length === 0) {
            listaVersoes.innerHTML = '<div class="p-3 small text-muted">Nenhuma versão registrada para esta publicação.</div>';
        } else {
            // Ações como texto (Ver páginas, Ler, Baixar); as da curadoria ficam no menu "⋯".
            listaVersoes.innerHTML = data.versoes.map(v => {
                const selecionada = v.id === data.versaoVisualizadaId;
                const nomePdf = escapeHtml(nomeArquivoPdf(pub.titulo, v.numeroVersao));
                const menuCuradoria = podeEditar ? `
                    <div class="dropdown">
                        <button type="button" class="btn btn-sm btn-link text-secondary p-0" data-bs-toggle="dropdown" aria-expanded="false" aria-label="Mais ações da versão ${v.numeroVersao}">
                            <i class="bi bi-three-dots"></i>
                        </button>
                        <ul class="dropdown-menu dropdown-menu-end">
                            <li><button type="button" class="dropdown-item" data-bs-toggle="modal" data-bs-target="#modalAnexarPdf" data-versao-id="${v.id}" data-versao-num="${v.numeroVersao}"><i class="bi bi-upload me-2"></i>Enviar PDF</button></li>
                            <li><button type="button" class="dropdown-item text-danger btn-excluir-versao" data-versao-id="${v.id}" data-versao-num="${v.numeroVersao}"><i class="bi bi-trash me-2"></i>Remover versão</button></li>
                        </ul>
                    </div>` : '';

                return `
                <div class="list-group-item bg-transparent versao-item ${selecionada ? 'versao-item--selecionada' : ''}">
                    <div class="d-flex justify-content-between align-items-start gap-2">
                        <div class="min-w-0">
                            <div class="d-flex flex-wrap align-items-center gap-2">
                                <strong class="small">Versão ${v.numeroVersao}</strong>
                                ${v.vigente ? '<span class="obs-tag obs-tag-success">Vigente</span>' : '<span class="obs-tag">Arquivada</span>'}
                            </div>
                            <div class="meta-line mt-1">${fmtData(v.dataPublicacao)} · ${v.qtdPaginas} pág.${v.temPdfReal ? ` · PDF ${escapeHtml(v.tamanhoFormatado)}` : ' · sem PDF'}</div>
                        </div>
                        ${menuCuradoria}
                    </div>
                    <div class="versao-acoes">
                        ${selecionada
                            ? '<span class="text-muted">Páginas exibidas ao lado</span>'
                            : `<button type="button" class="btn btn-link p-0 btn-ver-versao" data-versao-id="${v.id}">Ver páginas</button>`}
                        ${v.temPdfReal ? `<a href="#" data-pdf-acao="visualizar" data-versao-id="${v.id}">Ler PDF</a>
                                          <a href="#" data-pdf-acao="download" data-versao-id="${v.id}" data-nome-arquivo="${nomePdf}">Baixar</a>` : ''}
                    </div>
                </div>`;
            }).join('');
        }

        document.getElementById('lblResumoPaginas').textContent = versaoAtual
            ? `(Versão ${versaoAtual.numeroVersao} · ${data.paginas.length} pág.)`
            : '';

        const areaPaginas = document.getElementById('areaTabelaPaginas');
        if (data.paginas.length === 0) {
            areaPaginas.innerHTML = '<div class="text-muted small py-4 text-center">Nenhuma página indexada nesta versão.</div>';
        } else {
            const rows = data.paginas.map(pg => `
                <tr>
                    <td class="small fw-semibold">${pg.numeroImpresso ?? 's/n'}</td>
                    <td class="small">
                        ${versaoAtual && versaoAtual.temPdfReal
                            ? `<a href="#" data-pdf-acao="visualizar" data-versao-id="${versaoAtual.id}" data-pagina="${pg.numeroArquivo}" class="text-decoration-none">${pg.numeroArquivo} <i class="bi bi-box-arrow-up-right" style="font-size:0.7rem"></i></a>`
                            : `<span class="text-muted">${pg.numeroArquivo}</span>`}
                    </td>
                    <td class="small">${escapeHtml(pg.texto)}</td>
                </tr>`).join('');

            areaPaginas.innerHTML = `
                <div class="table-responsive tabela-paginas">
                    <table class="table table-sm">
                        <thead><tr><th style="width:90px">Página</th><th style="width:85px">PDF</th><th>Trecho</th></tr></thead>
                        <tbody>${rows}</tbody>
                    </table>
                </div>`;
        }
    }

    document.addEventListener('click', async function (e) {
        const btnVer = e.target.closest('.btn-ver-versao');
        if (btnVer) {
            carregarDetalhe(parseInt(btnVer.dataset.versaoId, 10));
            return;
        }

        const btnEditarCat = e.target.closest('#btnEditarCategorias, #btnCancelarCategorias');
        if (btnEditarCat) {
            const editando = btnEditarCat.id === 'btnEditarCategorias';
            document.getElementById('categoriasLeitura').classList.toggle('d-none', editando);
            document.getElementById('formAtualizarCategorias').classList.toggle('d-none', !editando);
            return;
        }

        const btnExc = e.target.closest('.btn-excluir-versao');
        if (btnExc) {
            if (!window.confirm(`Remover a versão ${btnExc.dataset.versaoNum}? Se o banco não permitir, nada é alterado.`)) {
                return;
            }
            try {
                const res = await Acervo_ExcluirVersao(pubId, btnExc.dataset.versaoId);
                mostrarAlerta('aviso', mensagemRetorno(res));
                carregarDetalhe();
            } catch (err) {
                mostrarErroApi(err);
            }
        }
    });

    document.addEventListener('submit', async function (e) {
        if (e.target.id === 'formAtualizarCategorias') {
            e.preventDefault();
            const ids = Array.from(e.target.querySelectorAll('input[name="categoriaIds"]:checked')).map(i => parseInt(i.value, 10));
            try {
                const res = await Acervo_AtualizarCategorias(pubId, ids);
                mostrarAlerta('sucesso', mensagemRetorno(res));
                carregarDetalhe(versaoAtualId);
            } catch (err) {
                mostrarErroApi(err);
            }
        }
    });

    const formNovaPagina = document.getElementById('formNovaPagina');
    if (formNovaPagina) {
        formNovaPagina.addEventListener('submit', async function (e) {
            e.preventDefault();
            if (!versaoAtualId) return;
            try {
                const res = await Acervo_AdicionarPagina(pubId, {
                    versaoId: versaoAtualId,
                    numeroArquivo: parseInt(formNovaPagina.numeroArquivo.value, 10),
                    numeroImpresso: formNovaPagina.numeroImpresso.value ? parseInt(formNovaPagina.numeroImpresso.value, 10) : null,
                    texto: formNovaPagina.texto.value
                });
                formNovaPagina.reset();
                mostrarAlerta('sucesso', mensagemRetorno(res));
                carregarDetalhe(versaoAtualId);
            } catch (err) {
                mostrarErroApi(err);
            }
        });
    }

    const formNovaVersao = document.getElementById('formNovaVersao');
    if (formNovaVersao) {
        formNovaVersao.addEventListener('submit', async function (e) {
            e.preventDefault();
            try {
                const fd = new FormData(formNovaVersao);
                if (!document.getElementById('chkExtrairNovaVersao').checked) fd.set('extrairPaginas', 'false');
                const res = await Acervo_RegistrarNovaVersao(pubId, fd);
                bootstrap.Modal.getInstance(document.getElementById('modalNovaVersao'))?.hide();
                formNovaVersao.reset();
                mostrarAlerta('sucesso', mensagemRetorno(res));
                carregarDetalhe(extrairDadosRetorno(res).versaoId);
            } catch (err) {
                mostrarErroApi(err);
            }
        });
    }

    const modalAnexar = document.getElementById('modalAnexarPdf');
    if (modalAnexar) {
        modalAnexar.addEventListener('show.bs.modal', function (event) {
            const btn = event.relatedTarget;
            if (!btn) return;
            document.getElementById('inputAnexarVersaoId').value = btn.getAttribute('data-versao-id') || '';
            document.getElementById('lblAnexarVersaoNum').textContent = 'Versão ' + (btn.getAttribute('data-versao-num') || '');
        });
    }

    const formAnexarPdf = document.getElementById('formAnexarPdf');
    if (formAnexarPdf) {
        formAnexarPdf.addEventListener('submit', async function (e) {
            e.preventDefault();
            const vId = document.getElementById('inputAnexarVersaoId').value;
            try {
                const fd = new FormData(formAnexarPdf);
                if (!document.getElementById('chkExtrairExistente').checked) fd.set('extrairPaginas', 'false');
                const res = await Acervo_AnexarPdf(pubId, vId, fd);
                bootstrap.Modal.getInstance(modalAnexar)?.hide();
                formAnexarPdf.reset();
                mostrarAlerta('sucesso', mensagemRetorno(res));
                carregarDetalhe(parseInt(vId, 10));
            } catch (err) {
                mostrarErroApi(err);
            }
        });
    }

    const params = new URLSearchParams(window.location.search);
    const versaoQuery = params.get('versaoId');
    obterUsuarioLogado().then(function (usuario) {
        podeEditar = !!(usuario && usuario.isCurador);
        carregarDetalhe(versaoQuery ? parseInt(versaoQuery, 10) : null);
    });
})();
