document.addEventListener('DOMContentLoaded', () => {
    // Khởi tạo các phần tử cần thiết
    const searchInput = document.querySelector('.admin-search-input');
    const searchResultsBox = document.getElementById('searchResults');
    const searchResultsContent = document.getElementById('searchResultsContent');

    // Xử lý sự kiện khi người dùng nhập liệu
    searchInput.addEventListener('input', debounce(async () => {
        const query = searchInput.value.trim();
        if (query.length < 2) {
            hideResults();
            return;
        }

        try {
            const response = await fetch(`/api/search/plants?q=${encodeURIComponent(query)}`);
            if (!response.ok) throw new Error('Không thể tải kết quả.');

            const data = await response.json();
            if (data.length === 0) {
                hideResults();
                return;
            }

            // Tạo danh sách kết quả
            searchResultsContent.innerHTML = data.map(plant => `
                <li class="list-group-item list-group-item-action d-flex align-items-center p-2">
                    <img src="${plant.image ?? '/images/default-plant.jpg'}" alt="Ảnh ${plant.name}" class="rounded-circle me-2" style="width: 40px; height: 40px; object-fit: cover;">
                    <div class="flex-grow-1">
                        <a href="/Admin/Plants/Detail/${plant.id}" class="text-decoration-none text-dark">
                            <strong>${plant.name}</strong><br>
                            <small class="text-muted">${plant.scientific}</small>
                        </a>
                    </div>
                </li>
            `).join('');

            showResults();
        } catch (error) {
            searchResultsContent.innerHTML = '<div class="text-danger p-2">Không thể tải kết quả.</div>';
            showResults();
        }
    }, 300));

    // Xử lý khi nhấn Enter
    searchInput.addEventListener('keydown', (e) => {
        if (e.key === 'Enter') {
            hideResults();
            searchInput.form.submit();
        }
    });

    // Ẩn dropdown khi click ra ngoài
    document.addEventListener('click', (e) => {
        if (!searchResultsBox.contains(e.target) && e.target !== searchInput) {
            hideResults();
        }
    });

    // Hàm debounce để giảm tần suất gọi API
    function debounce(func, delay) {
        let timeoutId;
        return function (...args) {
            clearTimeout(timeoutId);
            timeoutId = setTimeout(() => func.apply(this, args), delay);
        };
    }

    // Hiển thị và ẩn kết quả
    function showResults() {
        searchResultsBox.style.display = 'block';
    }

    function hideResults() {
        searchResultsBox.style.display = 'none';
        searchResultsContent.innerHTML = '';
    }

    // Tự động focus khi tải trang
    searchInput.focus();
});

// Khởi tạo tooltip (nếu có)
document.addEventListener('DOMContentLoaded', () => {
    const tooltipTriggers = document.querySelectorAll('[data-bs-toggle="tooltip"]');
    tooltipTriggers.forEach(trigger => new bootstrap.Tooltip(trigger));
});

// Xử lý form lọc (nếu có)
document.addEventListener('DOMContentLoaded', () => {
    const filterForm = document.querySelector('.filter-form');
    if (filterForm) {
        const pageInput = filterForm.querySelector('input[name="CurrentPage"]');
        if (pageInput) {
            filterForm.addEventListener('submit', () => {
                pageInput.value = 1;
            });
        }
    }
});

// Xử lý checkbox trong dropdown
document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('.dropdown-item input[type="checkbox"]').forEach(checkbox => {
        checkbox.addEventListener('change', () => {
            checkbox.closest('.dropdown-item').classList.toggle('active', checkbox.checked);
        });
    });
});