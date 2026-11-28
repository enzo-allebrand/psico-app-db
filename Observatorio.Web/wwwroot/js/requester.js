const requester = (function () {
    async function request(url, options) {
        const opts = Object.assign({ credentials: 'same-origin' }, options || {});
        if (opts.body && !(opts.body instanceof FormData)) {
            opts.headers = Object.assign({ 'Content-Type': 'application/json' }, opts.headers || {});
            if (typeof opts.body !== 'string') {
                opts.body = JSON.stringify(opts.body);
            }
        }

        const resp = await fetch(url, opts);
        if (resp.status === 401) {
            if (!window.location.pathname.toLowerCase().startsWith('/login')) {
                window.location.href = '/Login';
            }
            const errJson = await resp.json().catch(() => ({}));
            throw new Error(errJson.erro || 'Sessão expirada ou credenciais inválidas.');
        }

        const contentType = resp.headers.get('content-type') || '';
        const data = contentType.includes('application/json') ? await resp.json() : null;

        if (!resp.ok) {
            throw new Error((data && data.erro) || `Erro ao processar requisição (${resp.status}).`);
        }

        return data;
    }

    return {
        get: (url) => request(url, { method: 'GET' }),
        post: (url, body) => request(url, { method: 'POST', body }),
        put: (url, body) => request(url, { method: 'PUT', body }),
        delete: (url) => request(url, { method: 'DELETE' }),
        postForm: (url, formData) => request(url, { method: 'POST', body: formData })
    };
})();
