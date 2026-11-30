(function () {
    let filtroTabela = '';

    async function carregarLogs() {
        try {
            const logs = extrairDadosRetorno(await Gestao_ListarAuditoria(filtroTabela));
            const tbody = document.getElementById('tbodyAuditoria');
            if (!logs || logs.length === 0) {
                tbody.innerHTML = '<tr><td colspan="5" class="text-center text-muted py-4 small">Nenhum evento registrado até o momento.</td></tr>';
                return;
            }

            tbody.innerHTML = logs.map(log => {
                const opTag = log.operacao === 'INSERT' ? 'obs-tag-success'
                    : log.operacao === 'UPDATE' ? 'obs-tag-warning'
                    : log.operacao === 'DELETE' ? 'obs-tag-danger' : '';
                const opNome = log.operacao === 'INSERT' ? 'Inclusão'
                    : log.operacao === 'UPDATE' ? 'Alteração'
                    : log.operacao === 'DELETE' ? 'Exclusão' : log.operacao;
                const entNome = log.tabela === 'classificacao' ? 'Classificação'
                    : log.tabela === 'publicacao' ? 'Publicação' : log.tabela;

                return `
                    <tr>
                        <td class="small mono text-nowrap">${fmtDataHora(log.quando)}</td>
                        <td class="small fw-semibold text-nowrap">${escapeHtml(entNome)} <span class="text-muted fw-normal">#${log.idRegistro ?? ''}</span></td>
                        <td><span class="obs-tag ${opTag}">${escapeHtml(opNome)}</span></td>
                        <td class="small text-muted text-nowrap">${escapeHtml(log.aplicacao)}</td>
                        <td class="small">
                            <details>
                                <summary class="text-primary" style="cursor:pointer">Visualizar registro</summary>
                                <div class="mt-2 d-flex flex-column gap-2">
                                    ${log.dadosAntigos ? `<div><div class="text-muted mb-1" style="font-size:0.74rem">Antes</div><pre class="json-box">${escapeHtml(log.dadosAntigos)}</pre></div>` : ''}
                                    ${log.dadosNovos ? `<div><div class="text-muted mb-1" style="font-size:0.74rem">Depois</div><pre class="json-box">${escapeHtml(log.dadosNovos)}</pre></div>` : ''}
                                </div>
                            </details>
                        </td>
                    </tr>`;
            }).join('');
        } catch (err) {
            mostrarErroApi(err);
        }
    }

    document.getElementById('filtroTabelaGroup').addEventListener('click', function (e) {
        const btn = e.target.closest('button[data-tabela]');
        if (!btn) return;
        filtroTabela = btn.dataset.tabela;
        this.querySelectorAll('button').forEach(b => {
            b.className = b === btn ? 'btn btn-primary' : 'btn btn-outline-secondary';
        });
        carregarLogs();
    });

    carregarLogs();
})();
