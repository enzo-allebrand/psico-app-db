(function () {
    async function carregarResumo() {
        try {
            const data = await estudoService.obterResumo();
            document.getElementById('cntListas').textContent = data.minhasListas.length;
            document.getElementById('cntAnotacoes').textContent = data.minhasAnotacoes.length;
            document.getElementById('cntHistorico').textContent = data.minhasConsultas.length;

            renderizarListas(data.minhasListas, data.itensListas);
            renderizarAnotacoes(data.minhasAnotacoes, data.paginasDisponiveis);
            renderizarHistorico(data.minhasConsultas);
        } catch (err) {
            mostrarAlerta('erro', err.message);
        }
    }

    function renderizarListas(listas, itens) {
        const container = document.getElementById('areaMinhasListas');
        if (!listas || listas.length === 0) {
            container.innerHTML = '<div class="obs-card p-4 text-center text-muted small">Nenhuma lista criada ainda. Crie sua primeira lista ao lado para organizar referências e páginas importantes.</div>';
            return;
        }

        container.innerHTML = `<div class="d-flex flex-column gap-3">${listas.map(lista => {
            const daLista = itens.filter(i => i.listaId === lista.id);
            const corpo = daLista.length === 0
                ? '<div class="p-3 small text-muted">Nenhum item salvo nesta lista ainda.</div>'
                : daLista.map(it => `
                    <div class="list-group-item bg-transparent d-flex justify-content-between align-items-center gap-2 small">
                        <div>
                            <a href="/PublicacaoDetalhe/${it.publicacaoId}" class="fw-medium text-decoration-none">${escapeHtml(it.publicacaoTitulo)}</a>
                            ${it.paginaId ? `<span class="text-muted ms-1">· p. ${it.numeroImpresso ?? it.numeroArquivo} (v${it.numeroVersao})</span>` : ''}
                            ${it.versaoVigente === false ? '<span class="obs-tag obs-tag-warning ms-1">Versão arquivada</span>' : ''}
                        </div>
                        <button type="button" class="btn btn-sm btn-link text-muted text-decoration-none p-0 btn-rem-item" data-id="${it.id}">Remover</button>
                    </div>`).join('');

            return `
                <div class="card">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <span>${escapeHtml(lista.nomeLista)} <span class="text-muted fw-normal small ms-1">(${daLista.length})</span></span>
                        <button type="button" class="btn btn-sm btn-link text-danger text-decoration-none p-0 btn-exc-lista" data-id="${lista.id}">Excluir</button>
                    </div>
                    <div class="list-group list-group-flush">${corpo}</div>
                </div>`;
        }).join('')}</div>`;
    }

    function renderizarAnotacoes(anotacoes, paginas) {
        const sel = document.getElementById('selectPaginaAnotacao');
        sel.innerHTML = paginas.map(pg => `
            <option value="${pg.paginaId}">
                ${escapeHtml(pg.publicacaoTitulo)} — p. ${pg.numeroImpresso ?? pg.numeroArquivo} (v${pg.numeroVersao})
            </option>`).join('');

        const container = document.getElementById('areaMinhasAnotacoes');
        if (!anotacoes || anotacoes.length === 0) {
            container.innerHTML = '<div class="obs-card p-4 text-center text-muted small">Você ainda não registrou anotações de estudo.</div>';
            return;
        }

        container.innerHTML = `<div class="d-flex flex-column gap-3">${anotacoes.map(a => `
            <div class="obs-card p-3">
                <div class="d-flex justify-content-between align-items-start gap-2 mb-2">
                    <div>
                        <a href="/PublicacaoDetalhe/${a.publicacaoId}" class="fw-semibold small text-decoration-none">${escapeHtml(a.publicacaoTitulo)}</a>
                        <div class="text-muted" style="font-size:0.78rem">
                            Pág. impressa ${a.numeroImpresso ?? 's/n'} · PDF ${a.numeroArquivo} · v${a.numeroVersao} · ${fmtData(a.dataCriacao)}
                            ${!a.versaoVigente ? '<span class="obs-tag obs-tag-warning ms-1">Versão arquivada</span>' : ''}
                        </div>
                    </div>
                    <button type="button" class="btn btn-sm btn-link text-danger text-decoration-none p-0 btn-exc-anot" data-id="${a.id}">Excluir</button>
                </div>
                <div class="small p-2 rounded" style="background-color: var(--obs-surface-subtle);">${escapeHtml(a.trecho)}</div>
            </div>`).join('')}</div>`;
    }

    function renderizarHistorico(consultas) {
        const tbody = document.getElementById('tbodyHistorico');
        if (!consultas || consultas.length === 0) {
            tbody.innerHTML = '<tr><td colspan="5" class="text-center text-muted py-4 small">Nenhuma pesquisa registrada até o momento.</td></tr>';
            return;
        }

        tbody.innerHTML = consultas.map(c => `
            <tr>
                <td class="small mono text-nowrap">${fmtDataHora(c.dataHora)}</td>
                <td class="small fw-semibold">${escapeHtml(c.termo)}</td>
                <td class="small text-muted">${escapeHtml(c.finalidade)}</td>
                <td class="small text-nowrap">${c.prazoGuardaDias} dias</td>
                <td>${c.prazoExpirado ? '<span class="obs-tag obs-tag-warning">Prazo encerrado</span>' : '<span class="obs-tag obs-tag-success">Ativo</span>'}</td>
            </tr>`).join('');
    }

    document.getElementById('formCriarLista').addEventListener('submit', async function (e) {
        e.preventDefault();
        try {
            const res = await estudoService.criarLista(this.nomeLista.value);
            this.reset();
            mostrarAlerta('sucesso', res.mensagem);
            carregarResumo();
        } catch (err) {
            mostrarAlerta('erro', err.message);
        }
    });

    document.getElementById('formCriarAnotacao').addEventListener('submit', async function (e) {
        e.preventDefault();
        try {
            const res = await estudoService.criarAnotacao(parseInt(this.paginaId.value, 10), this.trecho.value);
            this.trecho.value = '';
            mostrarAlerta('sucesso', res.mensagem);
            carregarResumo();
        } catch (err) {
            mostrarAlerta('erro', err.message);
        }
    });

    document.addEventListener('click', async function (e) {
        const btnExcLista = e.target.closest('.btn-exc-lista');
        if (btnExcLista) {
            try {
                const res = await estudoService.excluirLista(btnExcLista.dataset.id);
                mostrarAlerta('sucesso', res.mensagem);
                carregarResumo();
            } catch (err) {
                mostrarAlerta('erro', err.message);
            }
            return;
        }

        const btnRemItem = e.target.closest('.btn-rem-item');
        if (btnRemItem) {
            try {
                const res = await estudoService.removerItem(btnRemItem.dataset.id);
                mostrarAlerta('sucesso', res.mensagem);
                carregarResumo();
            } catch (err) {
                mostrarAlerta('erro', err.message);
            }
            return;
        }

        const btnExcAnot = e.target.closest('.btn-exc-anot');
        if (btnExcAnot) {
            try {
                const res = await estudoService.excluirAnotacao(btnExcAnot.dataset.id);
                mostrarAlerta('sucesso', res.mensagem);
                carregarResumo();
            } catch (err) {
                mostrarAlerta('erro', err.message);
            }
        }
    });

    carregarResumo();
})();
