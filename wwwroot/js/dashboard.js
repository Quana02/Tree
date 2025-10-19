const createGradient = (ctx, color) => {
    const gradient = ctx.createLinearGradient(0, 0, 0, 300);
    gradient.addColorStop(0, color + 'CC');  // Tăng độ mờ cho gradient mượt mà hơn
    gradient.addColorStop(1, color + '33');  // Làm mờ dần hơn
    return gradient;
};

// Cây theo loại
const categoryCtx = document.getElementById('categoryChart').getContext('2d');
new Chart(categoryCtx, {
    type: 'bar',
    data: {
        labels: window.categoryLabels,
        datasets: [{
            label: 'Số lượng cây',
            data: window.categoryCounts,
            backgroundColor: createGradient(categoryCtx, '#4caf50'),  // Màu xanh lá chuyên nghiệp hơn
            borderRadius: 8,  // Bo góc mượt hơn
            barThickness: 32,  // Tăng độ dày thanh cho nổi bật
            borderWidth: 1,
            borderColor: '#388e3c'  // Viền tối hơn
        }]
    },
    options: {
        responsive: true,
        plugins: { 
            legend: { display: false },
            tooltip: { backgroundColor: '#2e7d32', bodyFont: { size: 14 } }  // Tooltip chuyên nghiệp
        },
        scales: { 
            y: { beginAtZero: true, ticks: { stepSize: 1, font: { size: 12 } } },
            x: { ticks: { font: { size: 12 } } }
        },
        animation: { duration: 1500, easing: 'easeOutQuart' }  // Animation mượt
    }
});

// Cây thêm 6 tháng
const recentCtx = document.getElementById('recentPlantsChart').getContext('2d');
new Chart(recentCtx, {
    type: 'line',
    data: {
        labels: window.recentMonthsLabels,
        datasets: [{
            label: 'Cây thêm',
            data: window.recentMonthsCounts,
            borderColor: '#2196f3',  // Màu xanh dương
            backgroundColor: createGradient(recentCtx, '#2196f3'),
            fill: true,
            tension: 0.4,  // Tăng độ cong đường line
            pointBackgroundColor: '#1565c0',
            pointBorderColor: '#fff',
            pointRadius: 5
        }]
    },
    options: { 
        responsive: true,
        plugins: { tooltip: { backgroundColor: '#1976d2' } },
        scales: { 
            y: { ticks: { font: { size: 12 } } },
            x: { ticks: { font: { size: 12 } } }
        },
        animation: { duration: 1500, easing: 'easeOutQuart' }
    }
});

// Người dùng mới
const newUsersCtx = document.getElementById('newUsersChart').getContext('2d');
new Chart(newUsersCtx, {
    type: 'line',
    data: {
        labels: window.newUsersLabels,
        datasets: [{
            label: 'Người dùng mới',
            data: window.newUsersCounts,
            borderColor: '#ff9800',
            backgroundColor: createGradient(newUsersCtx, '#ff9800'),
            fill: true,
            tension: 0.4,
            pointBackgroundColor: '#ef6c00',
            pointBorderColor: '#fff',
            pointRadius: 5
        }]
    },
    options: { 
        responsive: true,
        plugins: { tooltip: { backgroundColor: '#f57c00' } },
        scales: { 
            y: { ticks: { font: { size: 12 } } },
            x: { ticks: { font: { size: 12 } } }
        },
        animation: { duration: 1500, easing: 'easeOutQuart' }
    }
});

// Đánh giá trung bình
const ratingCtx = document.getElementById('ratingChart').getContext('2d');
new Chart(ratingCtx, {
    type: 'bar',
    data: {
        labels: window.avgRatingsLabels,
        datasets: [{
            label: 'Đánh giá trung bình',
            data: window.avgRatings,
            backgroundColor: createGradient(ratingCtx, '#ffeb3b'),  // Màu vàng
            borderRadius: 8,
            barThickness: 32,
            borderWidth: 1,
            borderColor: '#fbc02d'
        }]
    },
    options: {
        responsive: true,
        plugins: { tooltip: { backgroundColor: '#fbc02d' } },
        scales: { 
            y: { beginAtZero: true, max: 5, ticks: { stepSize: 1, font: { size: 12 } } },
            x: { ticks: { font: { size: 12 } } }
        },
        animation: { duration: 1500, easing: 'easeOutQuart' }
    }
});