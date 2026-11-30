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
        document.getElementById('kpiVersoes').textContent = `${r.totalVersoes} versões arquivadas`;
        document.getElementById('kpiPaginas').textContent = r.totalPaginas;
        document.getElementById('kpiClassificacoes').textContent = r.classificacoesCurador;
        document.getElementById('kpiPendentesIa').textContent = r.classificacoesIaPendentes > 0
            ? `${r.classificacoesIaPendentes} aguardando revisão editorial`
            : 'Todas revisadas pela curadoria';
        document.getElementById('kpiLeis').textContent = r.totalLeisCitadas;
        document.getElementById('kpiLeisPendentes').textContent = `${r.leisForaDoAcervo} pendentes de incorporação`;

        const atalhoCur = document.getElementById('atalhoCuradoriaSub');
        if (atalhoCur) {
            atalhoCur.textContent = `${r.classificacoesIaPendentes} classificação(ões) pendente(s)`;
        }

        const tbody = document.getElementById('tbodyVinculosEdicao');
        if (!data.vinculosEdicao || data.vinculosEdicao.length === 0) {
            tbody.innerHTML = '<tr><td colspan="3" class="text-center text-muted py-4 small">Nenhuma relação de edições registrada até o momento.</td></tr>';
            return;
        }

        tbody.innerHTML = data.vinculosEdicao.map(v => `
            <tr>
                <td class="small text-muted">${escapeHtml(v.obraTitulo || '—')}</td>
                <td class="small">
                    <a href="/PublicacaoDetalhe/${v.publicacaoAntigaId}" class="text-decoration-none text-body">
                        ${escapeHtml(v.publicacaoAntigaTitulo)}
                    </a>
                </td>
                <td class="small">
                    <a href="/PublicacaoDetalhe/${v.publicacaoRecenteId}" class="fw-semibold text-decoration-none">
                        ${escapeHtml(v.publicacaoRecenteTitulo)}
                    </a>
                    ${v.maisRecente ? '<span class="obs-tag obs-tag-success ms-1">Atual</span>' : ''}
                </td>
            </tr>`).join('');
    } catch (err) {
        mostrarErroApi(err);
    }
})();
