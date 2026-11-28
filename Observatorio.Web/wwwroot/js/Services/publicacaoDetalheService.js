const publicacaoDetalheService = {
    obterDetalhe: (pubId, versaoId) => requester.get(`/api/acervo/publicacoes/${pubId}${versaoId ? `?versaoId=${versaoId}` : ''}`),
    atualizarCategorias: (pubId, categoriaIds) => requester.put(`/api/acervo/publicacoes/${pubId}/categorias`, { categoriaIds }),
    registrarNovaVersao: (pubId, formData) => requester.postForm(`/api/acervo/publicacoes/${pubId}/versoes`, formData),
    anexarPdf: (pubId, versaoId, formData) => requester.postForm(`/api/acervo/publicacoes/${pubId}/versoes/${versaoId}/pdf`, formData),
    excluirVersao: (pubId, versaoId) => requester.delete(`/api/acervo/publicacoes/${pubId}/versoes/${versaoId}`),
    adicionarPagina: (pubId, payload) => requester.post(`/api/acervo/publicacoes/${pubId}/paginas`, payload)
};
