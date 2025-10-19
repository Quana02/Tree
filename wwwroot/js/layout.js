document.addEventListener('DOMContentLoaded', function () {
    // Toggle search on mobile
    if (window.innerWidth < 768) {
        const searchInput = document.querySelector('.search-input');
        searchInput.style.display = 'none';
        document.querySelector('.search-btn').addEventListener('click', function (e) {
            e.preventDefault();
            searchInput.style.display = searchInput.style.display === 'none' ? 'block' : 'none';
        });
    }

    // Smooth scroll for nav links
    document.querySelectorAll('.nav-link').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            if (this.getAttribute('href').startsWith('#')) {
                e.preventDefault();
                document.querySelector(this.getAttribute('href')).scrollIntoView({ behavior: 'smooth' });
            }
        });
    });

    // Auto-close dropdown on outside click
    document.addEventListener('click', function (event) {
        const dropdowns = document.querySelectorAll('.user-dropdown');
        dropdowns.forEach(dropdown => {
            if (!dropdown.contains(event.target)) {
                const menu = dropdown.querySelector('.dropdown-menu');
                if (menu.classList.contains('show')) {
                    menu.classList.remove('show');
                }
            }
        });
    });
});