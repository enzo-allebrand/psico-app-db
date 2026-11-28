const acervoService = {
    listarPublicacoes: (queryString) => requester.get(`/api/acervo/publicacoes?${queryString}`),
    criarPublicacao: (formData) => requester.postForm('/api/acervo/publicacoes', formData),
    criarFonte: (payload) => requester.post('/api/acervo/fontes', payload),
    criarCategoria: (payload) => requester.post('/api/acervo/categorias', payload),
    criarVinculo: (payload) => requester.post('/api/acervo/vinculos', payload)
};
