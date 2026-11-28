(function () {
    async function carregarMetricas() {
        try {
            const data = await gestaoService.obterMetricas();
            document.getElementById('kpiConsultasAtivas').textContent = data.consultasAtivas;
            document.getElementById('kpiConsultasExpiradas').textContent = data.consultasExpiradas;
            document.getElementById('kpiGrupos').textContent = data.metricas.length;
            document.getElementById('lblExpurgarQtd').textContent = data.consultasExpiradas;
            document.getElementById('btnExpurgar').disabled = data.consultasExpiradas === 0;

            const tbody = document.getElementById('tbodyMetricas');
            if (!data.metricas || data.metricas.length === 0) {
                tbody.innerHTML = '<tr><td colspan="5" class="text-center text-muted py-4 small">Nenhum dado de uso registrado no momento.</td></tr>';
                return;
            }

            tbody.innerHTML = data.metricas.map(m => {
                const oculto = m.termoAgregado && m.termoAgregado.startsWith('[');
                return `
                    <tr>
                        <td class="small fw-semibold">${escapeHtml(m.municipio)}</td>
                        <td class="small"><span class="obs-tag">${escapeHtml(m.perfil)}</span></td>
                        <td class="small">
                            ${oculto
                                ? '<span class="text-muted fst-italic"><i class="bi bi-eye-slash me-1"></i>Oculto por sigilo</span>'
                                : `<span class="fw-medium">${escapeHtml(m.termoAgregado)}</span>`}
                        </td>
                        <td class="text-end fw-semibold">${m.totalConsultas}</td>
                        <td class="text-end text-muted">${m.usuariosDistintos}</td>
                    </tr>`;
            }).join('');
        } catch (err) {
            mostrarAlerta('erro', err.message);
        }
    }

    document.getElementById('btnExpurgar').addEventListener('click', async function () {
        this.disabled = true;
        try {
            const res = await gestaoService.expurgar();
            mostrarAlerta('sucesso', res.mensagem);
            carregarMetricas();
        } catch (err) {
            mostrarAlerta('erro', err.message);
        }
    });

    carregarMetricas();
})();
