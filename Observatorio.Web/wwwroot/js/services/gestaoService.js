function Gestao_ObterMetricas() {
    return Get('api/gestao/metricas');
}

function Gestao_Expurgar() {
    return Post('api/gestao/expurgar', {});
}

function Gestao_ListarAuditoria(filtroTabela) {
    return Get(`api/gestao/auditoria${filtroTabela ? `?filtroTabela=${encodeURIComponent(filtroTabela)}` : ''}`);
}
