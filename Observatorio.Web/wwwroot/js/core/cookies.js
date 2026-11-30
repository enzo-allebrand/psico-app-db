// Cookies do front (token de sessão "CP-Token"). Path "/", SameSite=Lax e Secure quando a página está em HTTPS.
// Com "expira" (Date) o cookie é persistente (sobrevive ao fechar o navegador); sem ele, dura a sessão do navegador.
function SetCookie(nome, valor, expira) {
    let cookie = `${encodeURIComponent(nome)}=${encodeURIComponent(valor)}; path=/; SameSite=Lax`;
    if (expira instanceof Date && !Number.isNaN(expira.getTime())) {
        cookie += `; expires=${expira.toUTCString()}`;
    }
    if (window.location.protocol === 'https:') {
        cookie += '; Secure';
    }
    document.cookie = cookie;
}

function GetCookie(nome) {
    const prefixo = `${encodeURIComponent(nome)}=`;
    const partes = document.cookie ? document.cookie.split(';') : [];
    for (const parte of partes) {
        const item = parte.trim();
        if (item.startsWith(prefixo)) {
            try {
                return decodeURIComponent(item.substring(prefixo.length));
            } catch (e) {
                return null;
            }
        }
    }
    return null;
}

function DeleteCookie(nome) {
    let cookie = `${encodeURIComponent(nome)}=; path=/; SameSite=Lax; expires=Thu, 01 Jan 1970 00:00:00 GMT`;
    if (window.location.protocol === 'https:') {
        cookie += '; Secure';
    }
    document.cookie = cookie;
}
