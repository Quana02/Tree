// Open modal when clicking image
function openModal(url) {
    document.getElementById('modalImage').src = url;
    const modal = new bootstrap.Modal(document.getElementById('imageModal'));
    modal.show();
}

// Initialize Bootstrap tooltips and popovers after DOM loaded
document.addEventListener("DOMContentLoaded", function () {
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.forEach(function (tooltipTriggerEl) {
        new bootstrap.Tooltip(tooltipTriggerEl);
    });

    const popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    popoverTriggerList.forEach(function (popoverTriggerEl) {
        new bootstrap.Popover(popoverTriggerEl);
    });

    // Additional JS for rating hover effect if needed
    const starLabels = document.querySelectorAll('.star-rating label');
    starLabels.forEach(label => {
        label.addEventListener('mouseover', () => {
            // Optional: Add dynamic effects if desired
        });
    });
});

// Fix star rating: Force update on click để tránh glitch sáng hết
document.addEventListener("DOMContentLoaded", function () {
    const ratingContainer = document.querySelector('[data-rating]');
    if (ratingContainer) {
        const labels = ratingContainer.querySelectorAll('label');
        const inputs = ratingContainer.querySelectorAll('input');

        labels.forEach((label, index) => {
            label.addEventListener('click', () => {
                // Force check input tương ứng
                inputs[index].checked = true;

                // Manual update color (nếu CSS fail)
                labels.forEach((l, i) => {
                    if (i <= index) {
                        l.style.color = '#ffc107';
                    } else {
                        l.style.color = '#e0e0e0';
                    }
                });
            });
        });

        // Remove hover khi mouse out
        ratingContainer.addEventListener('mouseleave', () => {
            const checkedInput = ratingContainer.querySelector('input:checked');
            if (checkedInput) {
                const checkedIndex = Array.from(inputs).indexOf(checkedInput);
                labels.forEach((l, i) => {
                    if (i <= checkedIndex) {
                        l.style.color = '#ffc107';
                    } else {
                        l.style.color = '#e0e0e0';
                    }
                });
            } else {
                labels.forEach(l => l.style.color = '#e0e0e0');
            }
        });

        // Add hover effect
        labels.forEach((label, index) => {
            label.addEventListener('mouseover', () => {
                labels.forEach((l, i) => {
                    if (i <= index) {
                        l.style.color = '#ffc107';
                    } else {
                        l.style.color = '#e0e0e0';
                    }
                });
            });
        });
    }
});

// Comment Edit/Delete functionality
document.addEventListener("DOMContentLoaded", function () {

    // Lấy plantId từ URL
    const plantId = window.location.pathname.split('/').pop();

    // 🟢 Sửa bình luận
    document.querySelectorAll(".edit-comment").forEach(btn => {
        btn.addEventListener("click", e => {
            e.preventDefault();
            const id = btn.dataset.id;
            const commentItem = document.querySelector(`#comment-${id}`);
            const content = commentItem.querySelector(".comment-content");
            const form = commentItem.querySelector(".edit-comment-form");

            // Ẩn nội dung và hiện form
            content.classList.add("d-none");
            form.classList.remove("d-none");
        });
    });

    // 🟡 Hủy chỉnh sửa
    document.querySelectorAll(".cancel-edit").forEach(btn => {
        btn.addEventListener("click", e => {
            const form = btn.closest(".edit-comment-form");
            const commentItem = form.closest(".comment-item");
            form.classList.add("d-none");
            commentItem.querySelector(".comment-content").classList.remove("d-none");
        });
    });

    // 🟣 Lưu chỉnh sửa
    document.querySelectorAll(".edit-comment-form").forEach(form => {
        form.addEventListener("submit", async e => {
            e.preventDefault();
            const id = form.dataset.id;
            const content = form.querySelector("textarea").value;

            const res = await fetch(`/Admin/Plants/Detail/${plantId}?handler=EditComment`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": document.querySelector("input[name='__RequestVerificationToken']")?.value
                },
                body: JSON.stringify({ id: Number(id), content })
            });

            if (res.ok) {
                Swal.fire({
                    icon: "success",
                    title: "Đã cập nhật bình luận!",
                    timer: 1500,
                    showConfirmButton: false
                }).then(() => location.reload());
            } else {
                Swal.fire("Lỗi", "Không thể cập nhật bình luận", "error");
            }
        });
    });

    // 🔴 Xóa bình luận
    document.querySelectorAll(".delete-comment").forEach(btn => {
        btn.addEventListener("click", async e => {
            e.preventDefault();
            const id = btn.dataset.id;

            const confirm = await Swal.fire({
                title: "Xóa bình luận này?",
                text: "Hành động này không thể hoàn tác!",
                icon: "warning",
                showCancelButton: true,
                confirmButtonText: "Xóa",
                cancelButtonText: "Hủy",
                confirmButtonColor: "#d33"
            });

            if (confirm.isConfirmed) {
                try {
                    const res = await fetch(`/Admin/Plants/Detail/${plantId}?handler=DeleteComment`, {
                        method: "POST",
                        headers: {
                            "Content-Type": "application/json",
                            "RequestVerificationToken": document.querySelector("input[name='__RequestVerificationToken']")?.value
                        },
                        body: JSON.stringify({ id: Number(id) })
                    });

                    if (res.ok) {
                        Swal.fire({
                            icon: "success",
                            title: "Đã xóa bình luận!",
                            timer: 1500,
                            showConfirmButton: false
                        }).then(() => location.reload());
                    } else {
                        Swal.fire("Lỗi", "Không thể xóa bình luận", "error");
                    }
                } catch (err) {
                    console.error(err);
                    Swal.fire("Lỗi", "Có lỗi xảy ra khi xóa bình luận", "error");
                }
            }
        });
    });
});
