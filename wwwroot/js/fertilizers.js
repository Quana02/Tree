function toggleEdit(id) {
    const row = document.getElementById("editRow-" + id);
    row.style.display = row.style.display === "none" ? "table-row" : "none";
}

function confirmAction() {
    const form = document.getElementById("fertilizerForm");
    const nameInput = form.querySelector('input[name="NewFertilizer.Name"]');
    const typeInput = form.querySelector('input[name="NewFertilizer.Type"]');
    const descInput = form.querySelector('input[name="NewFertilizer.Description"]');
    let valid = true;

    [nameInput, typeInput, descInput].forEach(i => i.classList.remove("is-invalid"));

    if (!nameInput.value.trim()) { nameInput.classList.add("is-invalid"); valid = false; }
    if (!valid) return;

    const isEdit = form.querySelector('input[name="NewFertilizer.Fertilizerid"]').value !== "0";
    document.getElementById("confirmMessage").innerHTML = isEdit
        ? "Bạn có chắc chắn muốn cập nhật phân bón này?"
        : "Bạn có chắc chắn muốn thêm phân bón mới?";

    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();

    document.getElementById("confirmYesBtn").onclick = () => form.submit();
}

function confirmUpdate(id) {
    const form = document.querySelector("#editRow-" + id + " form");
    const nameInput = form.querySelector('input[name="Name"]');
    let valid = true;

    nameInput.classList.remove("is-invalid");
    if (!nameInput.value.trim()) { nameInput.classList.add("is-invalid"); valid = false; }
    if (!valid) return;

    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn sửa phân bón này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();

    document.getElementById("confirmYesBtn").onclick = () => form.submit();
}

function confirmDelete(id) {
    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn xóa phân bón này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();

    document.getElementById("confirmYesBtn").onclick = () =>
        document.getElementById("deleteForm-" + id).submit();
}

document.addEventListener("DOMContentLoaded", function () {
    var successEl = document.getElementById('successToast');
    if (successEl) new bootstrap.Toast(successEl, { delay: 3000 }).show();

    var errorEl = document.getElementById('errorToast');
    if (errorEl) new bootstrap.Toast(errorEl, { delay: 4000 }).show();
});
