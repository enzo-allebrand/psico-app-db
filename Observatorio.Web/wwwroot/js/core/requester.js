// Cliente HTTP do Observatorio.Api. Toda resposta da API é um RetornoApi:
// { status: "success" | "aviso" | "error" | "acesso_negado", data, message, token, codigoErro }.
// - Envia "Authorization: Bearer <token>" (token no cookie CP-Token) e grava o token renovado de cada resposta.
// - 401 (fora do login): limpa a sessão e volta para /Login?ReturnUrl=<página atual>.
// - 403 "acesso_negado": vai para /AcessoNegado.
// - Demais falhas: lança ApiError (message + apiStatus + codigoErro), exibida pela página com mostrarErroApi.
const TOKEN_COOKIE = 'CP-Token';
const DURACAO_PADRAO_TOKEN_MS = 8 * 60 * 60 * 1000;
let redirecionandoSessao = false;

class ApiError extends Error {
    constructor(message, opcoes) {
        super(message);
        const o = opcoes || {};
        this.name = 'ApiError';
        this.status = o.status || 0;
        this.apiStatus = o.apiStatus || 'error';
        this.codigoErro = o.codigoErro || null;
        this.retorno = o.retorno || null;
        this.redirecionando = o.redirecionando === true;
    }
}

function ObterApiBase() {
    const base = (window.APP_CONFIG && window.APP_CONFIG.apiBase) || '/';
    return base.endsWith('/') ? base : `${base}/`;
}

function ResolveUrl(caminho) {
    const valor = String(caminho || '');
    if (/^https?:\/\//i.test(valor)) return valor;
    return ObterApiBase() + valor.replace(/^\/+/, '');
}

// ==================== TOKEN ====================
function ObterToken() {
    return GetCookie(TOKEN_COOKIE);
}

// Lê só o "exp" do payload para expirar o cookie junto com o JWT (a validação é feita pela API).
function LerExpiracaoToken(token) {
    try {
        const payload = String(token).split('.')[1];
        if (!payload) return null;
        let base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
        base64 += '='.repeat((4 - (base64.length % 4)) % 4);
        const json = JSON.parse(atob(base64));
        return typeof json.exp === 'number' ? new Date(json.exp * 1000) : null;
    } catch (e) {
        return null;
    }
}

function SalvarToken(token) {
    if (!token) return;
    const expira = LerExpiracaoToken(token) || new Date(Date.now() + DURACAO_PADRAO_TOKEN_MS);
    if (expira.getTime() <= Date.now()) return;
    SetCookie(TOKEN_COOKIE, token, expira);
}

function RemoverToken() {
    DeleteCookie(TOKEN_COOKIE);
}

// ==================== REDIRECIONAMENTOS ====================
function RedirecionarLogin() {
    if (typeof limparSessao === 'function') {
        limparSessao();
    } else {
        RemoverToken();
    }

    if (window.location.pathname.toLowerCase().startsWith('/login')) return;
    if (redirecionandoSessao) return;
    redirecionandoSessao = true;

    const atual = window.location.pathname + window.location.search;
    window.location.href = `/Login?ReturnUrl=${encodeURIComponent(atual)}`;
}

function RedirecionarAcessoNegado() {
    if (redirecionandoSessao) return;
    redirecionandoSessao = true;
    window.location.href = '/AcessoNegado';
}

// ==================== RETORNO ====================
function extrairDadosRetorno(resp) {
    return resp && resp.data !== undefined ? resp.data : null;
}

// Mensagem de sucesso: "message" do RetornoApi ou, nos resultados de upload, "data.mensagem".
function mensagemRetorno(resp) {
    if (!resp) return '';
    if (resp.message) return resp.message;
    return resp.data && resp.data.mensagem ? resp.data.mensagem : '';
}

// Mensagem de erro para o usuário: "mensagem (Código: X)" quando a API registrou o erro no log.
function mensagemErroApi(err) {
    const msg = (err && err.message) || 'Erro ao processar requisição.';
    return err && err.codigoErro ? `${msg} (Código: ${err.codigoErro})` : msg;
}

function ExtrairNomeArquivo(contentDisposition) {
    if (!contentDisposition) return null;
    const utf8 = /filename\*\s*=\s*UTF-8''([^;]+)/i.exec(contentDisposition);
    if (utf8) {
        try {
            return decodeURIComponent(utf8[1].trim().replace(/^"|"$/g, ''));
        } catch (e) { /* segue para o filename simples */ }
    }
    const simples = /filename\s*=\s*"?([^";]+)"?/i.exec(contentDisposition);
    return simples ? simples[1].trim() : null;
}

// ==================== REQUISIÇÃO ====================
// opcoes.anonimo: chamada sem login (login/cadastro); opcoes.semRedirecionar401: 401 vira erro exibido (login);
// opcoes.blob: devolve { blob, nomeArquivo } quando a resposta não é JSON.
async function Requisitar(metodo, url, corpo, opcoes) {
    const o = opcoes || {};
    const token = ObterToken();

    if (!token && !o.anonimo) {
        RedirecionarLogin();
        throw new ApiError('Sessão expirada ou credenciais inválidas.', { status: 401, apiStatus: 'error', redirecionando: true });
    }

    const headers = { Accept: o.blob ? 'application/pdf, application/json' : 'application/json' };
    if (token) {
        headers.Authorization = `Bearer ${token}`;
    }

    const init = { method: metodo, headers: headers, credentials: 'omit' };
    if (corpo !== undefined && corpo !== null) {
        if (corpo instanceof FormData) {
            init.body = corpo;
        } else {
            headers['Content-Type'] = 'application/json';
            init.body = typeof corpo === 'string' ? corpo : JSON.stringify(corpo);
        }
    }

    let resp;
    try {
        resp = await fetch(ResolveUrl(url), init);
    } catch (e) {
        throw new ApiError('Não foi possível conectar ao servidor. Verifique sua conexão e tente novamente.', { status: 0, apiStatus: 'error' });
    }

    const contentType = resp.headers.get('content-type') || '';
    const ehJson = contentType.includes('application/json');

    if (o.blob && resp.ok && !ehJson) {
        const blob = await resp.blob();
        return { blob: blob, nomeArquivo: ExtrairNomeArquivo(resp.headers.get('content-disposition')) };
    }

    const retorno = ehJson ? await resp.json().catch(() => null) : null;
    if (retorno && retorno.token) {
        SalvarToken(retorno.token);
    }

    if (resp.status === 401 && !o.semRedirecionar401) {
        RedirecionarLogin();
        throw new ApiError((retorno && retorno.message) || 'Sessão expirada ou credenciais inválidas.', {
            status: 401, apiStatus: 'error', retorno: retorno, redirecionando: true
        });
    }

    if (resp.status === 403 && (!retorno || retorno.status === 'acesso_negado')) {
        RedirecionarAcessoNegado();
        throw new ApiError((retorno && retorno.message) || 'Seu perfil não tem permissão para esta funcionalidade.', {
            status: 403, apiStatus: 'acesso_negado', retorno: retorno, redirecionando: true
        });
    }

    if (!resp.ok || (retorno && retorno.status && retorno.status !== 'success')) {
        throw new ApiError((retorno && retorno.message) || `Erro ao processar requisição (${resp.status}).`, {
            status: resp.status,
            apiStatus: (retorno && retorno.status) || 'error',
            codigoErro: retorno && retorno.codigoErro,
            retorno: retorno
        });
    }

    return retorno || { status: 'success' };
}

function Get(url, opcoes) {
    return Requisitar('GET', url, null, opcoes);
}

function Post(url, corpo, opcoes) {
    return Requisitar('POST', url, corpo === undefined ? {} : corpo, opcoes);
}

function Put(url, corpo, opcoes) {
    return Requisitar('PUT', url, corpo === undefined ? {} : corpo, opcoes);
}

function Delete(url, opcoes) {
    return Requisitar('DELETE', url, null, opcoes);
}

function PostFile(url, formData, opcoes) {
    return Requisitar('POST', url, formData, opcoes);
}

function GetBlob(url, opcoes) {
    return Requisitar('GET', url, null, Object.assign({}, opcoes, { blob: true }));
}
