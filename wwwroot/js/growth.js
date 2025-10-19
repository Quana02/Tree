function toggleEdit(id) {
    const row = document.getElementById("editRow-" + id);
    row.style.display = row.style.display === "none" ? "table-row" : "none";
}

function confirmAction() {
    const form = document.getElementById("growthForm");
    const nameInput = form.querySelector('input[name="NewGrowth.Name"]');
    const descInput = form.querySelector('input[name="NewGrowth.Description"]');
    let valid = true;
    [nameInput, descInput].forEach(i => i.classList.remove("is-invalid"));
    if (!nameInput.value.trim()) { nameInput.classList.add("is-invalid"); valid = false; }
    if (!descInput.value.trim()) { descInput.classList.add("is-invalid"); valid = false; }
    if (!valid) return;

    const isEdit = form.querySelector('input[name="NewGrowth.Growthcharacteristicid"]').value !== "0";
    document.getElementById("confirmMessage").innerHTML = isEdit
        ? "Bạn có chắc chắn muốn cập nhật đặc tính này?"
        : "Bạn có chắc chắn muốn thêm đặc tính mới?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();
    document.getElementById("confirmYesBtn").onclick = () => form.submit();
}

function confirmUpdate(id) {
    const form = document.querySelector("#editRow-" + id + " form");
    const nameInput = form.querySelector('input[name="Name"]');
    const descInput = form.querySelector('input[name="Description"]');
    let valid = true;
    [nameInput, descInput].forEach(i => i.classList.remove("is-invalid"));
    if (!nameInput.value.trim()) { nameInput.classList.add("is-invalid"); valid = false; }
    if (!descInput.value.trim()) { descInput.classList.add("is-invalid"); valid = false; }
    if (!valid) return;

    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn sửa đặc tính này?";
    const modal = new bootstrap.Modal(document.getElementById("confirmModal"));
    modal.show();
    document.getElementById("confirmYesBtn").onclick = () => form.submit();
}

function confirmDelete(id) {
    document.getElementById("confirmMessage").innerHTML = "Bạn có chắc chắn muốn xóa đặc tính này?";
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
