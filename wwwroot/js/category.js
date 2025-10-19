
function toggleEdit(id) {
    const row = document.getElementById("editRow-" + id);
    row.style.display = row.style.display === "none" ? "table-row" : "none";
}

// Xác nhận thêm/cập nhật từ form chính
function confirmAction() {
    const form = document.getElementById("categoryForm");
    const nameInput = form.querySelector('input[name="NewCategory.Name"]');
    const descInput = form.querySelector('input[name="NewCategory.Description"]');

    let valid = true;
    [nameInput, descInput].forEach(input => input.classList.remove("is-invalid"));

    if (!nameInput.value.trim()) { nameInput.classList.add("is-invalid"); valid = false; }
    if (!descInput.value.trim()) { descInput.classList.add("is-invalid"); valid = false; }

    if (!valid) return;

    const isEdit = form.querySelector('input[name="NewCategory.Categoryid"]').value !== "0";
    const message = isEdit ? "Bạn có chắc chắn muốn cập nhật loại cây này?" : "Bạn có chắc chắn muốn thêm loại cây mới?";
    document.getElementById("confirmMessage").innerHTML = message;

    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();

    document.getElementById("confirmYesBtn").onclick = function () {
        form.submit();
    };
}

// Xác nhận lưu từ form sửa inline
function confirmUpdate(id) {
    const editRow = document.getElementById("editRow-" + id);
    const form = editRow.querySelector("form");

    const nameInput = form.querySelector('input[name="Name"]');
    const descInput = form.querySelector('input[name="Description"]');

    let valid = true;
    [nameInput, descInput].forEach(input => input.classList.remove("is-invalid"));

    if (!nameInput.value.trim()) { nameInput.classList.add("is-invalid"); valid = false; }
    if (!descInput.value.trim()) { descInput.classList.add("is-invalid"); valid = false; }

    if (!valid) return;

    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn <strong>sửa</strong> loại cây này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();

    document.getElementById("confirmYesBtn").onclick = function () {
        form.submit();
    };
}

document.addEventListener("DOMContentLoaded", function () {
    var toastEl = document.getElementById('successToast');
    if (toastEl) {
        var toast = new bootstrap.Toast(toastEl, { delay: 3000 });
        toast.show();
    }
});

function confirmDelete(id) {
    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn <strong>xóa</strong> loại cây này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();

    document.getElementById("confirmYesBtn").onclick = function () {
        document.getElementById("deleteForm-" + id).submit();
    };
}
