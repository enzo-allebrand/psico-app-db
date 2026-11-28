const gestaoService = {
    obterMetricas: () => requester.get('/api/gestao/metricas'),
    expurgar: () => requester.post('/api/gestao/expurgar', {})
};
