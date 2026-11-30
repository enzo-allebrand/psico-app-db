// Aplica tema e estado do menu lateral salvos antes de a página pintar (carregado de forma síncrona no
// <head>, sem piscar). Fica em arquivo próprio (não inline) por causa da Content-Security-Policy.
(function () {
    try {
        var savedTheme = localStorage.getItem('observatorio-theme');
        if (savedTheme === 'light' || savedTheme === 'dark') {
            document.documentElement.setAttribute('data-bs-theme', savedTheme);
        } else if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
            document.documentElement.setAttribute('data-bs-theme', 'dark');
        }
        if (localStorage.getItem('observatorio-sidebar-collapsed') === '1') {
            document.documentElement.classList.add('sidebar-collapsed');
        }
        var savedW = parseInt(localStorage.getItem('observatorio-sidebar-width'), 10);
        if (savedW >= 180 && savedW <= 440) {
            document.documentElement.style.setProperty('--sidebar-width', savedW + 'px');
        }
    } catch (e) { }
})();
