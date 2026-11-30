function Curadoria_ObterPainel(filtroOrigem) {
    return Get(`api/curadoria${filtroOrigem ? `?filtroOrigem=${encodeURIComponent(filtroOrigem)}` : ''}`);
}

function Curadoria_CriarClassificacao(payload) {
    return Post('api/curadoria/classificacoes', payload);
}

function Curadoria_Homologar(id) {
    return Post(`api/curadoria/classificacoes/${id}/homologar`, {});
}

function Curadoria_ExcluirClassificacao(id) {
    return Delete(`api/curadoria/classificacoes/${id}`);
}

function Curadoria_CriarEixo(nome) {
    return Post('api/curadoria/eixos', { nome: nome });
}
