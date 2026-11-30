function Leis_ObterPainel(leiId) {
    return Get(`api/leis${leiId ? `?leiId=${leiId}` : ''}`);
}

function Leis_CriarLei(payload) {
    return Post('api/leis', payload);
}

function Leis_AtualizarVigencia(id, payload) {
    return Put(`api/leis/${id}/vigencia`, payload);
}
