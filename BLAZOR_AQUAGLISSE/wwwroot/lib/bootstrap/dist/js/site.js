window.navbarInit = () => {
    const navbar = document.querySelector('.navbar-container');

    window.addEventListener('scroll', () => {
        if (!navbar) return;

        if (window.scrollY > 50) {
            navbar.classList.add('scrolled');
        } else {
            navbar.classList.remove('scrolled');
        }
    });

    document.querySelectorAll('.nav-link, .nav-btn').forEach(link => {
        link.addEventListener('click', () => {
            const toggle = document.getElementById('nav-toggle');
            if (toggle && window.innerWidth <= 768) {
                toggle.checked = false;
            }
        });
    });
};

