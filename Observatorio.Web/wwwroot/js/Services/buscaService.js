const buscaService = {
    pesquisar: (payload) => requester.post('/api/busca', payload),
    listarMinhasListas: () => requester.get('/api/estudo/listas'),
    salvarNaLista: (listaId, publicacaoId, paginaId) => requester.post('/api/estudo/listas/itens', { listaId, publicacaoId, paginaId }),
    salvarAnotacao: (paginaId, trecho) => requester.post('/api/estudo/anotacoes', { paginaId, trecho })
};
