// PDFs das versões: devolvem { blob, nomeArquivo } (ver abrirPdfVersao/baixarPdfVersao em core/functions.js).
function Versoes_Visualizar(versaoId) {
    return GetBlob(`versoes/${versaoId}/visualizar`);
}

function Versoes_Download(versaoId) {
    return GetBlob(`versoes/${versaoId}/download`);
}
