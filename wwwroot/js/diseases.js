document.addEventListener("DOMContentLoaded", function () {
    // Hiển thị toast nếu có
    var successEl = document.getElementById('successToast');
    if (successEl) new bootstrap.Toast(successEl, { delay: 3000 }).show();

    var errorEl = document.getElementById('errorToast');
    if (errorEl) new bootstrap.Toast(errorEl, { delay: 4000 }).show();
});

// Toggle hàng edit
function toggleEdit(id) {
    const row = document.getElementById("editRow-" + id);
    if (row) {
        row.style.display = row.style.display === "none" ? "table-row" : "none";
    }
}

// Xác nhận thêm mới
function confirmAction() {
    const form = document.getElementById("diseaseForm");
    const nameInput = form.querySelector('input[name="NewDisease.Name"]');
    let valid = true;

    nameInput.classList.remove("is-invalid");
    if (!nameInput.value.trim()) {
        nameInput.classList.add("is-invalid");
        valid = false;
    }
    if (!valid) return;

    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn lưu bệnh hại này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();
    document.getElementById("confirmYesBtn").onclick = () => form.submit();
}

// Xác nhận cập nhật
function confirmUpdate(id) {
    const form = document.querySelector("#editRow-" + id + " form");
    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn cập nhật bệnh hại này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();
    document.getElementById("confirmYesBtn").onclick = () => form.submit();
}

// Xác nhận xóa
function confirmDelete(id) {
    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn xóa bệnh hại này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();
    document.getElementById("confirmYesBtn").onclick = () =>
        document.getElementById("deleteForm-" + id).submit();
}
