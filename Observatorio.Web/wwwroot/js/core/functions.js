// ==================== FORMATAÇÃO E ALERTAS ====================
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

// Exibe o erro de uma chamada à API: "aviso" (validação/regra) em amarelo, demais em vermelho com o código
// do erro quando houver. Quando o requester já está redirecionando (sessão expirada/acesso negado), não exibe nada.
function mostrarErroApi(err, containerId) {
    if (err && err.redirecionando) return;
    const tipo = err && err.apiStatus === 'aviso' ? 'aviso' : 'erro';
    mostrarAlerta(tipo, mensagemErroApi(err), containerId);
}

// Trecho destacado pela busca (ts_headline com <mark>): escapa todo o texto e mantém só as marcações <mark>.
function htmlTrechoDestacado(trecho) {
    return escapeHtml(trecho)
        .replace(/&lt;mark&gt;/g, '<mark>')
        .replace(/&lt;\/mark&gt;/g, '</mark>');
}

// ==================== SESSÃO DO USUÁRIO ====================
// O usuário logado (retorno do login / api/auth/me) fica no localStorage e só vale enquanto o cookie do token existir.
const CHAVE_USUARIO_LOGADO = 'usuario-logado';
let promessaUsuarioLogado = null;

function getUsuarioLogado() {
    if (!ObterToken()) {
        try { localStorage.removeItem(CHAVE_USUARIO_LOGADO); } catch (e) { }
        return null;
    }
    try {
        const json = localStorage.getItem(CHAVE_USUARIO_LOGADO);
        return json ? JSON.parse(json) : null;
    } catch (e) {
        return null;
    }
}

function salvarSessaoUsuario(usuario, token) {
    if (token) {
        SalvarToken(token);
    }
    try {
        localStorage.setItem(CHAVE_USUARIO_LOGADO, JSON.stringify(usuario || null));
    } catch (e) { }
    promessaUsuarioLogado = null;
}

function limparSessao() {
    RemoverToken();
    try { localStorage.removeItem(CHAVE_USUARIO_LOGADO); } catch (e) { }
    promessaUsuarioLogado = null;
}

// Usuário logado; se houver token mas o usuário não estiver salvo, busca em api/auth/me (uma única vez por página).
function obterUsuarioLogado() {
    const salvo = getUsuarioLogado();
    if (salvo) return Promise.resolve(salvo);
    if (!ObterToken()) return Promise.resolve(null);

    if (!promessaUsuarioLogado) {
        promessaUsuarioLogado = Promise.resolve()
            .then(function () {
                return Auth_ObterUsuarioLogado();
            })
            .then(function (resp) {
                const usuario = extrairDadosRetorno(resp);
                if (usuario) {
                    try { localStorage.setItem(CHAVE_USUARIO_LOGADO, JSON.stringify(usuario)); } catch (e) { }
                }
                return usuario;
            })
            .catch(function () {
                return null;
            });
    }
    return promessaUsuarioLogado;
}

function usuarioTemPerfil(usuario, perfisRequeridos) {
    if (!usuario) return false;
    return String(perfisRequeridos || '')
        .split(',')
        .map(p => p.trim().toLowerCase())
        .some(p => (p === 'curador' && usuario.isCurador === true)
            || (p === 'gestor' && usuario.isGestor === true)
            || (p === 'admin' && usuario.isAdmin === true));
}

// ==================== PDF DAS VERSÕES ====================
// Os PDFs exigem o header Authorization, então são baixados como blob e abertos por URL local (blob:).
function nomeArquivoPdf(titulo, numeroVersao) {
    let seguro = Array.from(String(titulo || '')).filter(c => /[\p{L}\p{N}_-]/u.test(c)).join('');
    if (!seguro.trim()) {
        seguro = `publicacao-v${numeroVersao}`;
    }
    return `${seguro}-v${numeroVersao}.pdf`;
}

// Abre a janela de forma síncrona (no clique) para não ser bloqueada como pop-up e depois navega para o PDF.
async function abrirPdfVersao(versaoId, pagina) {
    const janela = window.open('', '_blank');
    if (janela) {
        try {
            janela.opener = null;
            janela.document.title = 'Carregando PDF...';
            janela.document.body.textContent = 'Carregando PDF...';
        } catch (e) { }
    }

    try {
        const resultado = await Versoes_Visualizar(versaoId);
        if (!resultado || !resultado.blob) {
            throw new ApiError('Não foi possível abrir o PDF.', { apiStatus: 'error' });
        }
        const blob = resultado.blob.type === 'application/pdf'
            ? resultado.blob
            : new Blob([resultado.blob], { type: 'application/pdf' });
        const url = URL.createObjectURL(blob);
        const destino = pagina ? `${url}#page=${pagina}` : url;

        if (janela && !janela.closed) {
            janela.location.href = destino;
        } else {
            const novaJanela = window.open(destino, '_blank');
            if (novaJanela) {
                novaJanela.opener = null;
            } else {
                mostrarAlerta('aviso', 'Permita a abertura de pop-ups neste site para visualizar o PDF.');
            }
        }
    } catch (err) {
        if (janela && !janela.closed) {
            janela.close();
        }
        mostrarErroApi(err);
    }
}

async function baixarPdfVersao(versaoId, nomePadrao) {
    try {
        const resultado = await Versoes_Download(versaoId);
        if (!resultado || !resultado.blob) {
            throw new ApiError('Não foi possível baixar o PDF.', { apiStatus: 'error' });
        }
        const url = URL.createObjectURL(resultado.blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = resultado.nomeArquivo || nomePadrao || `versao-${versaoId}.pdf`;
        document.body.appendChild(link);
        link.click();
        link.remove();
        setTimeout(() => URL.revokeObjectURL(url), 60000);
    } catch (err) {
        mostrarErroApi(err);
    }
}

// Links de PDF: <a href="#" data-pdf-acao="visualizar|download" data-versao-id="1" data-pagina="3" data-nome-arquivo="...">
document.addEventListener('click', function (e) {
    const el = e.target.closest('[data-pdf-acao]');
    if (!el) return;
    e.preventDefault();

    const versaoId = parseInt(el.dataset.versaoId, 10);
    if (!versaoId) return;

    if (el.dataset.pdfAcao === 'download') {
        baixarPdfVersao(versaoId, el.dataset.nomeArquivo);
    } else {
        abrirPdfVersao(versaoId, el.dataset.pagina ? parseInt(el.dataset.pagina, 10) : null);
    }
});
