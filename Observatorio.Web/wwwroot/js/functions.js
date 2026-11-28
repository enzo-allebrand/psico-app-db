function escapeHtml(str) {
    if (str === null || str === undefined) return '';
    return String(str)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
}

function fmtData(iso) {
    if (!iso) return '—';
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) return '—';
    return d.toLocaleDateString('pt-BR', { timeZone: 'UTC' });
}

function fmtAno(iso) {
    if (!iso) return '—';
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) return '—';
    return String(d.getUTCFullYear());
}

function fmtDataHora(iso) {
    if (!iso) return '—';
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) return '—';
    return d.toLocaleString('pt-BR');
}

function mostrarAlerta(tipo, mensagem, containerId) {
    const el = document.getElementById(containerId || 'alertaGlobal');
    if (!el) return;
    if (!mensagem) {
        el.innerHTML = '';
        return;
    }

    const map = {
        sucesso: { cls: 'alert-success', icon: 'bi-check-circle' },
        erro: { cls: 'alert-danger', icon: 'bi-exclamation-circle' },
        aviso: { cls: 'alert-warning', icon: 'bi-exclamation-triangle' }
    };
    const cfg = map[tipo] || map.erro;

    el.innerHTML = `
        <div class="alert ${cfg.cls} alert-dismissible fade show py-2 small" role="alert">
            <i class="bi ${cfg.icon} me-2"></i>${escapeHtml(mensagem)}
            <button type="button" class="btn-close btn-close-sm" data-bs-dismiss="alert"></button>
        </div>`;
    window.scrollTo({ top: 0, behavior: 'smooth' });
}
