document.addEventListener("DOMContentLoaded", () => {
    const createGradient = (ctx, color) => {
        const gradient = ctx.createLinearGradient(0, 0, 0, 300);
        gradient.addColorStop(0, color + 'CC');
        gradient.addColorStop(1, color + '33');
        return gradient;
    };

    // Biểu đồ cột: cây theo tháng
    const barCtx = document.getElementById("barChart").getContext('2d');
    new Chart(barCtx, {
        type: "bar",
        data: {
            labels: window.monthLabels,
            datasets: [{
                label: "Số lượng cây theo tháng",
                data: window.monthValues,
                backgroundColor: createGradient(barCtx, '#0d6efd'),
                borderRadius: 8,
                borderWidth: 1,
                borderColor: '#0d6efd'
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { display: false },
                tooltip: { 
                    backgroundColor: 'rgba(0,0,0,0.8)',
                    cornerRadius: 8,
                    padding: 12
                }
            },
            scales: {
                x: {
                    grid: { display: false },
                    ticks: { font: { size: 12, weight: 'bold' } }
                },
                y: {
                    beginAtZero: true,
                    ticks: { stepSize: 1 },
                    grid: { color: 'rgba(0,0,0,0.05)' }
                }
            }
        }
    });

    // Biểu đồ tròn: tỷ lệ loại cây (chuyển sang doughnut cho hiện đại hơn)
    const pieCtx = document.getElementById("pieChart").getContext('2d');
    new Chart(pieCtx, {
        type: "doughnut",
        data: {
            labels: window.categoryLabels,
            datasets: [{
                data: window.categoryValues,
                backgroundColor: [
                    "#198754", "#dc3545", "#6f42c1", "#0d6efd", "#ffc107", "#20c997",
                    "#fd7e14", "#6610f2", "#0dcaf0", "#adb5bd"
                ],
                borderWidth: 0
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            cutout: '60%',
            plugins: {
                legend: { 
                    position: "bottom",
                    labels: { 
                        boxWidth: 12,
                        padding: 20,
                        font: { size: 12 }
                    }
                },
                tooltip: { 
                    backgroundColor: 'rgba(0,0,0,0.8)',
                    cornerRadius: 8,
                    padding: 12
                }
            }
        }
    });

    // Giao diện chọn loại cây
    document.querySelectorAll(".category-item").forEach(item => {
        item.addEventListener("click", () => {
            item.classList.toggle("selected");
            const checkbox = item.nextElementSibling;
            checkbox.checked = !checkbox.checked;
        });
    });

    const toggleBtn = document.querySelector(".category-toggle");
    const dropdownMenu = document.querySelector(".category-dropdown");

    // Toggle dropdown khi click nút
    toggleBtn.addEventListener("click", e => {
        e.stopPropagation();
        dropdownMenu.classList.toggle("show");
    });

    // Đóng dropdown khi click ra ngoài
    document.addEventListener("click", e => {
        if (!dropdownMenu.contains(e.target) && !toggleBtn.contains(e.target)) {
            dropdownMenu.classList.remove("show");
        }
    });
});