const auditoriaService = {
    listarLogs: (filtroTabela) => requester.get(`/api/gestao/auditoria${filtroTabela ? `?filtroTabela=${encodeURIComponent(filtroTabela)}` : ''}`)
};
