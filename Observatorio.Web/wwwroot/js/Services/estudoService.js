const estudoService = {
    obterResumo: () => requester.get('/api/estudo'),
    criarLista: (nomeLista) => requester.post('/api/estudo/listas', { nomeLista }),
    excluirLista: (id) => requester.delete(`/api/estudo/listas/${id}`),
    removerItem: (id) => requester.delete(`/api/estudo/listas/itens/${id}`),
    criarAnotacao: (paginaId, trecho) => requester.post('/api/estudo/anotacoes', { paginaId, trecho }),
    excluirAnotacao: (id) => requester.delete(`/api/estudo/anotacoes/${id}`)
};
