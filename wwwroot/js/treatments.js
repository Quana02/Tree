document.addEventListener("DOMContentLoaded", function () {
    var successEl = document.getElementById('successToast');
    if (successEl) new bootstrap.Toast(successEl, { delay: 3000 }).show();

    var errorEl = document.getElementById('errorToast');
    if (errorEl) new bootstrap.Toast(errorEl, { delay: 4000 }).show();
});

function toggleEdit(id) {
    const row = document.getElementById("editRow-" + id);
    if (row) {
        row.style.display = row.style.display === "none" ? "table-row" : "none";
    }
}

function confirmAction() {
    const form = document.getElementById("treatmentForm");
    const descInput = form.querySelector('input[name="NewTreatment.Description"]');
    let valid = true;

    descInput.classList.remove("is-invalid");
    if (!descInput.value.trim()) {
        descInput.classList.add("is-invalid");
        valid = false;
    }
    if (!valid) return;

    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn lưu giải pháp này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();
    document.getElementById("confirmYesBtn").onclick = () => form.submit();
}

function confirmUpdate(id) {
    const form = document.querySelector("#editRow-" + id + " form");
    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn cập nhật giải pháp này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();
    document.getElementById("confirmYesBtn").onclick = () => form.submit();
}

function confirmDelete(id) {
    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn xóa giải pháp này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();
    document.getElementById("confirmYesBtn").onclick = () =>
        document.getElementById("deleteForm-" + id).submit();
}
