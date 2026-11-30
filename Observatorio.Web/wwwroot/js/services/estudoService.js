function Estudo_ObterResumo() {
    return Get('api/estudo');
}

function Estudo_ListarListas() {
    return Get('api/estudo/listas');
}

function Estudo_CriarLista(nomeLista) {
    return Post('api/estudo/listas', { nomeLista: nomeLista });
}

function Estudo_ExcluirLista(id) {
    return Delete(`api/estudo/listas/${id}`);
}

function Estudo_AdicionarItemLista(listaId, publicacaoId, paginaId) {
    return Post('api/estudo/listas/itens', { listaId: listaId, publicacaoId: publicacaoId, paginaId: paginaId });
}

function Estudo_RemoverItemLista(id) {
    return Delete(`api/estudo/listas/itens/${id}`);
}

function Estudo_CriarAnotacao(paginaId, trecho) {
    return Post('api/estudo/anotacoes', { paginaId: paginaId, trecho: trecho });
}

function Estudo_ExcluirAnotacao(id) {
    return Delete(`api/estudo/anotacoes/${id}`);
}
