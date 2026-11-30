function Acervo_ObterDashboard() {
    return Get('api/acervo/dashboard');
}

function Acervo_ListarPublicacoes(queryString) {
    return Get(`api/acervo/publicacoes${queryString ? `?${queryString}` : ''}`);
}

function Acervo_ObterDetalhe(pubId, versaoId) {
    return Get(`api/acervo/publicacoes/${pubId}${versaoId ? `?versaoId=${versaoId}` : ''}`);
}

function Acervo_CriarPublicacao(formData) {
    return PostFile('api/acervo/publicacoes', formData);
}

function Acervo_AtualizarCategorias(pubId, categoriaIds) {
    return Put(`api/acervo/publicacoes/${pubId}/categorias`, { categoriaIds: categoriaIds });
}

function Acervo_RegistrarNovaVersao(pubId, formData) {
    return PostFile(`api/acervo/publicacoes/${pubId}/versoes`, formData);
}

function Acervo_AnexarPdf(pubId, versaoId, formData) {
    return PostFile(`api/acervo/publicacoes/${pubId}/versoes/${versaoId}/pdf`, formData);
}

function Acervo_ExcluirVersao(pubId, versaoId) {
    return Delete(`api/acervo/publicacoes/${pubId}/versoes/${versaoId}`);
}

function Acervo_AdicionarPagina(pubId, payload) {
    return Post(`api/acervo/publicacoes/${pubId}/paginas`, payload);
}

function Acervo_CriarFonte(payload) {
    return Post('api/acervo/fontes', payload);
}

function Acervo_CriarCategoria(payload) {
    return Post('api/acervo/categorias', payload);
}

function Acervo_CriarVinculo(payload) {
    return Post('api/acervo/vinculos', payload);
}
