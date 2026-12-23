// ==================== TEMA CLARO / ESCURO ====================
(function () {
    const STORAGE_KEY = 'observatorio-theme';
    const htmlEl = document.documentElement;

    function updateThemeButtons(theme) {
        const isDark = theme === 'dark';
        document.querySelectorAll('[data-theme-toggle]').forEach(btn => {
            const icon = btn.querySelector('i');
            const label = btn.querySelector('.theme-label');
            if (icon) {
                icon.className = isDark ? 'bi bi-sun-fill text-warning' : 'bi bi-moon-stars-fill text-primary';
            }
            if (label) {
                label.textContent = isDark ? 'Modo Claro' : 'Modo Escuro';
            }
            btn.setAttribute('title', isDark ? 'Alternar para modo claro' : 'Alternar para modo escuro');
        });
    }

    function setTheme(theme) {
        htmlEl.setAttribute('data-bs-theme', theme);
        try {
            localStorage.setItem(STORAGE_KEY, theme);
        } catch (e) { }
        updateThemeButtons(theme);
    }

    const current = htmlEl.getAttribute('data-bs-theme') || 'dark';
    updateThemeButtons(current);

    document.querySelectorAll('[data-theme-toggle]').forEach(btn => {
        btn.addEventListener('click', function () {
            const next = htmlEl.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
            setTheme(next);
        });
    });
})();

// ==================== SIDEBAR REDIMENSIONÁVEL & MINIMIZÁVEL ====================
(function () {
    const btnToggle = document.getElementById('btnToggleSidebar');
    const resizer = document.getElementById('sidebarResizer');
    const htmlEl = document.documentElement;

    function setCollapsed(collapsed) {
        if (collapsed) {
            htmlEl.classList.add('sidebar-collapsed');
            localStorage.setItem('observatorio-sidebar-collapsed', '1');
        } else {
            htmlEl.classList.remove('sidebar-collapsed');
            localStorage.setItem('observatorio-sidebar-collapsed', '0');
        }
    }

    if (btnToggle) {
        btnToggle.addEventListener('click', function () {
            setCollapsed(!htmlEl.classList.contains('sidebar-collapsed'));
        });
    }

    document.addEventListener('keydown', function (e) {
        if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'b') {
            e.preventDefault();
            setCollapsed(!htmlEl.classList.contains('sidebar-collapsed'));
        }
    });

    if (resizer) {
        let isResizing = false;

        resizer.addEventListener('mousedown', function (e) {
            e.preventDefault();
            isResizing = true;
            document.body.classList.add('sidebar-resizing');
        });

        document.addEventListener('mousemove', function (e) {
            if (!isResizing) return;
            const x = e.clientX;
            if (x < 110) {
                setCollapsed(true);
            } else {
                setCollapsed(false);
                const clamped = Math.min(Math.max(x, 160), 500);
                htmlEl.style.setProperty('--sidebar-width', clamped + 'px');
                localStorage.setItem('observatorio-sidebar-width', String(clamped));
            }
        });

        document.addEventListener('mouseup', function () {
            if (!isResizing) return;
            isResizing = false;
            document.body.classList.remove('sidebar-resizing');
        });
    }
})();

// ==================== USUÁRIO, MENU POR PERFIL E LOGOUT ====================
// Só no layout autenticado (<body data-layout="app">). O menu e os blocos com data-perfil-requerido
// ("curador", "gestor,curador" ou "admin") começam ocultos e aparecem conforme o perfil; a API valida as regras.
(function () {
    if (document.body.dataset.layout !== 'app') return;

    function nomePerfil(perfil) {
        switch (perfil) {
            case 'curador': return 'Curadoria';
            case 'gestor': return 'Gestão';
            case 'estudante': return 'Estudante';
            case 'profissional': return 'Psicologia';
            case 'admin': return 'Administração';
            default: return perfil || '';
        }
    }

    function iniciais(nome) {
        const partes = String(nome || '').split(' ').filter(p => p.length > 0);
        if (partes.length === 0) return 'U';
        if (partes.length === 1) return partes[0].substring(0, 1).toUpperCase();
        return `${partes[0][0].toUpperCase()}${partes[partes.length - 1][0].toUpperCase()}`;
    }

    function preencherUsuario(usuario) {
        if (!usuario) return;

        const nome = usuario.nome || '';
        const avatar = document.getElementById('layoutUsuarioIniciais');
        const nomeEl = document.getElementById('layoutUsuarioNome');
        const perfilEl = document.getElementById('layoutUsuarioPerfil');

        if (avatar) avatar.textContent = iniciais(nome);
        if (nomeEl) {
            nomeEl.textContent = nome;
            nomeEl.setAttribute('title', nome);
        }
        if (perfilEl) perfilEl.textContent = `${nomePerfil(usuario.perfil)} · ${usuario.municipio || ''}`;

        document.querySelectorAll('[data-perfil-requerido]').forEach(el => {
            if (usuarioTemPerfil(usuario, el.dataset.perfilRequerido)) {
                el.classList.remove('d-none');
            }
        });
    }

    const btnLogout = document.getElementById('btnLogout');
    if (btnLogout) {
        btnLogout.addEventListener('click', function () {
            limparSessao();
            window.location.href = '/Login';
        });
    }

    // Após o DOMContentLoaded os services (Auth_ObterUsuarioLogado) já foram carregados.
    function iniciar() {
        obterUsuarioLogado().then(preencherUsuario);
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', iniciar);
    } else {
        iniciar();
    }
})();
