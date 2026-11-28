const leisService = {
    obterPainel: (leiId) => requester.get(`/api/leis${leiId ? `?leiId=${leiId}` : ''}`),
    criarLei: (payload) => requester.post('/api/leis', payload)
};
