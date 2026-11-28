const authService = {
    logout: () => requester.post('/api/auth/logout', {})
};

document.addEventListener('DOMContentLoaded', function () {
    const btnLogout = document.getElementById('btnLogout');
    if (btnLogout) {
        btnLogout.addEventListener('click', async function () {
            try {
                await authService.logout();
            } finally {
                window.location.href = '/Login';
            }
        });
    }
});
