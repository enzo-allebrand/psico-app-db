const curadoriaService = {
    obterPainel: (filtroOrigem) => requester.get(`/api/curadoria${filtroOrigem ? `?filtroOrigem=${encodeURIComponent(filtroOrigem)}` : ''}`),
    homologar: (id) => requester.post(`/api/curadoria/classificacoes/${id}/homologar`, {}),
    criarClassificacao: (payload) => requester.post('/api/curadoria/classificacoes', payload),
    excluirClassificacao: (id) => requester.delete(`/api/curadoria/classificacoes/${id}`),
    criarEixo: (nome) => requester.post('/api/curadoria/eixos', { nome })
};
