(async function () {
    obterUsuarioLogado().then(function (usuario) {
        if (!usuario) return;
        document.getElementById('saudacaoNome').textContent = String(usuario.nome || '').split(' ')[0];
        document.getElementById('saudacaoMunicipio').textContent = usuario.municipio || '';
    });

    try {
        const data = extrairDadosRetorno(await Acervo_ObterDashboard());
        const r = data.resumo;

        document.getElementById('kpiPublicacoes').textContent = r.totalPublicacoes;
        document.getElementById('kpiPaginas').textContent = r.totalPaginas;
        document.getElementById('kpiClassificacoes').textContent = r.classificacoesCurador;
        document.getElementById('kpiLeis').textContent = r.totalLeisCitadas;

        // Curadoria: só aparece quando há algo para revisar (o bloco é exibido apenas para curador).
        const aviso = document.getElementById('avisoCuradoria');
        if (aviso && r.classificacoesIaPendentes > 0) {
            aviso.innerHTML = `
                <a href="/Curadoria" class="aviso-acao">
                    <i class="bi bi-check2-square"></i>
                    <span><strong>${r.classificacoesIaPendentes}</strong> classificação(ões) aguardando revisão da curadoria</span>
                    <i class="bi bi-chevron-right ms-auto"></i>
                </a>`;
        } else if (aviso) {
            aviso.remove();
        }

        renderizarEdicoes(data.vinculosEdicao || []);
    } catch (err) {
        mostrarErroApi(err);
    }

    // Uma linha por obra: a edição atual em destaque e, embaixo, a que ela substitui.
    function renderizarEdicoes(vinculos) {
        const lista = document.getElementById('listaEdicoes');
        if (vinculos.length === 0) {
            lista.innerHTML = '<li class="list-group-item bg-transparent text-muted small py-4 text-center">Nenhuma edição atualizada registrada.</li>';
            return;
        }

        lista.innerHTML = vinculos.map(v => `
            <li class="list-group-item bg-transparent py-3">
                <a href="/PublicacaoDetalhe/${v.publicacaoRecenteId}" class="fw-semibold text-decoration-none">${escapeHtml(v.publicacaoRecenteTitulo)}</a>
                ${v.maisRecente ? '<span class="obs-tag obs-tag-success ms-1">Atual</span>' : ''}
                <div class="meta-line mt-1">
                    Substitui <a href="/PublicacaoDetalhe/${v.publicacaoAntigaId}" class="text-reset">${escapeHtml(v.publicacaoAntigaTitulo)}</a>
                </div>
            </li>`).join('');
    }
})();
