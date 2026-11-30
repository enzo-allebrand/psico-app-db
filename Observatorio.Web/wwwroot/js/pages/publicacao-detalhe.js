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
        document.getElementById('pubSubtitulo').textContent = `${pub.tipo} · ${pub.fonteNome}${pub.obraTitulo ? ` · Obra: ${pub.obraTitulo}` : ''}`;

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
        document.getElementById('pubDataObra').textContent = `Ano da obra: ${fmtAno(pub.dataObra)}`;
        document.getElementById('pubVersaoVigente').textContent = pub.numeroVersaoVigente ? `Versão ${pub.numeroVersaoVigente}` : 'Sem arquivo';
        document.getElementById('pubDataConferencia').textContent = `Conferida em ${fmtData(pub.dataConferencia)}`;

        const areaCat = document.getElementById('areaCategoriasPub');
        if (podeEditar) {
            const checks = data.todasCategorias.map(c => `
                <div class="form-check mb-0">
                    <input class="form-check-input" type="checkbox" name="categoriaIds" value="${c.id}" id="det_cat_${c.id}" ${data.categoriasSelecionadas.includes(c.id) ? 'checked' : ''} />
                    <label class="form-check-label small" for="det_cat_${c.id}">${escapeHtml(c.nome)}</label>
                </div>`).join('');
            areaCat.innerHTML = `
                <form id="formAtualizarCategorias">
                    <div class="d-flex flex-wrap gap-3 mb-2">${checks}</div>
                    <button type="submit" class="btn btn-sm btn-outline-primary">Salvar categorias</button>
                </form>`;
        } else if (pub.categorias) {
            areaCat.innerHTML = `<div class="d-flex flex-wrap gap-1">${pub.categorias.split(', ').map(c => `<span class="obs-tag">${escapeHtml(c)}</span>`).join('')}</div>`;
        } else {
            areaCat.innerHTML = '<div class="small text-muted">Nenhuma categoria atribuída.</div>';
        }

        const listaVersoes = document.getElementById('listaVersoes');
        if (data.versoes.length === 0) {
            listaVersoes.innerHTML = '<div class="p-3 small text-muted">Nenhuma versão registrada para esta publicação.</div>';
        } else {
            listaVersoes.innerHTML = data.versoes.map(v => `
                <div class="list-group-item bg-transparent ${v.id === data.versaoVisualizadaId ? 'border-start border-3 border-primary' : ''}">
                    <div class="d-flex justify-content-between align-items-start gap-2">
                        <div class="min-w-0">
                            <div class="d-flex flex-wrap align-items-center gap-2">
                                <strong class="small">Versão ${v.numeroVersao}</strong>
                                <span class="obs-tag ${v.vigente ? 'obs-tag-success' : ''}">${v.vigente ? 'Vigente' : 'Arquivada'}</span>
                            </div>
                            <div class="text-muted mt-1" style="font-size:0.76rem">Pub.: ${fmtData(v.dataPublicacao)} · ${v.qtdPaginas} pág.</div>
                            <div class="mt-1" style="font-size:0.75rem">
                                ${v.temPdfReal
                                    ? `<span class="text-success"><i class="bi bi-file-earmark-pdf-fill me-1"></i>PDF armazenado (${escapeHtml(v.tamanhoFormatado)})</span>`
                                    : '<span class="text-muted"><i class="bi bi-file-earmark-x me-1"></i>Sem PDF completo anexado</span>'}
                            </div>
                        </div>
                        <div class="d-flex flex-wrap gap-1 flex-shrink-0">
                            <button type="button" class="btn btn-sm btn-outline-secondary btn-ver-versao" data-versao-id="${v.id}" title="Ver páginas indexadas"><i class="bi bi-list-ul"></i></button>
                            ${v.temPdfReal ? `<a href="#" data-pdf-acao="visualizar" data-versao-id="${v.id}" class="btn btn-sm btn-outline-primary" title="Abrir PDF"><i class="bi bi-file-earmark-pdf"></i></a>
                                              <a href="#" data-pdf-acao="download" data-versao-id="${v.id}" data-nome-arquivo="${escapeHtml(nomeArquivoPdf(pub.titulo, v.numeroVersao))}" class="btn btn-sm btn-outline-secondary" title="Baixar PDF"><i class="bi bi-download"></i></a>` : ''}
                            ${podeEditar ? `<button type="button" class="btn btn-sm btn-outline-primary" title="Enviar PDF" data-bs-toggle="modal" data-bs-target="#modalAnexarPdf" data-versao-id="${v.id}" data-versao-num="${v.numeroVersao}"><i class="bi bi-upload"></i></button>
                                            <button type="button" class="btn btn-sm btn-outline-danger btn-excluir-versao" data-versao-id="${v.id}" title="Remover versão"><i class="bi bi-trash"></i></button>` : ''}
                        </div>
                    </div>
                </div>`).join('');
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
                    <td class="mono small fw-semibold">${pg.numeroImpresso ?? 's/n'}</td>
                    <td class="mono small">
                        ${versaoAtual && versaoAtual.temPdfReal
                            ? `<a href="#" data-pdf-acao="visualizar" data-versao-id="${versaoAtual.id}" data-pagina="${pg.numeroArquivo}" class="text-decoration-none">${pg.numeroArquivo} <i class="bi bi-box-arrow-up-right" style="font-size:0.7rem"></i></a>`
                            : `<span class="text-muted">${pg.numeroArquivo}</span>`}
                    </td>
                    <td class="small">${escapeHtml(pg.texto)}</td>
                </tr>`).join('');

            areaPaginas.innerHTML = `
                <div class="table-responsive" style="max-height: 560px; overflow-y: auto;">
                    <table class="table table-sm">
                        <thead><tr><th style="width:90px">Impressa</th><th style="width:85px">PDF</th><th>Trecho</th></tr></thead>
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

        const btnExc = e.target.closest('.btn-excluir-versao');
        if (btnExc) {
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
