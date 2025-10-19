function toggleDropdown(id) {
    const el = document.getElementById(id);
    if (!el) return;

    // Đóng tất cả dropdown khác trước
    document.querySelectorAll(".dropdown-multi.show").forEach(dropdown => {
        if (dropdown.id !== id) {
            dropdown.classList.remove("show");
        }
    });

    // Toggle dropdown hiện tại
    el.classList.toggle("show");
}

function updateTags(group, id, name, checkbox) {
    const container = document.getElementById(`${group}-tags`);
    const existing = document.getElementById(`${group}-tag-${id}`);

    if (checkbox.checked && !existing) {
        const tag = document.createElement("span");
        tag.className = "badge bg-success text-white me-2 mb-2";
        tag.id = `${group}-tag-${id}`;
        tag.innerHTML = `${name} <button type="button" class="btn-close btn-close-white btn-sm ms-1" onclick="removeTag('${group}', '${id}')"></button>`;
        container.appendChild(tag);
    } else if (!checkbox.checked && existing) {
        existing.remove();
    }

    // Gọi cập nhật hiển thị cách chữa nếu là sâu hại hoặc bệnh hại
    if (group === "pest" || group === "disease") {
        updateTreatmentVisibility();
    }
}

function removeTag(group, id) {
    const tag = document.getElementById(`${group}-tag-${id}`);
    if (tag) tag.remove();

    const checkbox = document.querySelector(`input[name='${capitalizeInputName(group)}'][value='${id}']`);
    if (checkbox) {
        checkbox.checked = false;
    } else {
        console.warn("Không tìm thấy checkbox để bỏ chọn:", group, id);
    }

    if (group === "pest" || group === "disease") {
        updateTreatmentVisibility();
    }
}

function capitalizeInputName(group) {
    // Ví dụ: "pest" → "SelectedPestIds"
    return `Selected${group.charAt(0).toUpperCase()}${group.slice(1)}Ids`;
}

function capitalize(str) {
    return str.charAt(0).toUpperCase() + str.slice(1);
}

function previewImage(event) {
    const files = event.target.files;
    const gallery = document.getElementById("image-gallery");
    const uploadBox = gallery.querySelector(".upload-trigger");

    for (let i = 0; i < files.length; i++) {
        const file = files[i];
        const reader = new FileReader();

        reader.onload = function (e) {
            const box = document.createElement("div");
            box.className = "image-box position-relative";
            box.innerHTML = `
                <img src="${e.target.result}" class="thumbnail" onclick="openPreview('${e.target.result}')" />
                <button type="button" class="remove-btn" onclick="removeTempImage(this)">×</button>
            `;
            gallery.insertBefore(box, uploadBox);
        };

        reader.readAsDataURL(file);
    }

    updateImageOrder();
}

function removeTempImage(button) {
    const box = button.parentElement;
    box.remove();
    updateImageOrder();
}

function removeImage(url) {
    const gallery = document.getElementById("image-gallery");
    const box = [...gallery.children].find(div => {
        const img = div.querySelector("img");
        return img && img.getAttribute("src") === url;
    });

    if (box) box.remove();

    const container = document.getElementById("deleted-images-container");
    const input = document.createElement("input");
    input.type = "hidden";
    input.name = "DeletedImageUrls";
    input.value = url;
    container.appendChild(input);

    updateImageOrderById();
}

function openPreview(url) {
    const popup = document.createElement("div");
    popup.className = "image-popup";
    popup.innerHTML = `
        <div class="popup-content">
            <img src="${url}" />
            <span class="close" onclick="this.parentElement.parentElement.remove()">×</span>
        </div>`;
    document.body.appendChild(popup);
}

function updateImageOrderById() {
    const gallery = document.getElementById("image-gallery");
    const ids = [...gallery.querySelectorAll("img[data-id]")]
        .map(img => img.getAttribute("data-id"));
    const input = document.getElementById("ImageIdOrderInput");
    if (input) input.value = JSON.stringify(ids);
}

document.addEventListener("DOMContentLoaded", () => {
    const gallery = document.getElementById("image-gallery");
    if (gallery) {
        new Sortable(gallery, {
            animation: 150,
            ghostClass: 'sortable-ghost',
            onEnd: updateImageOrderById
        });
    }

    updateTreatmentVisibility();

    document.querySelectorAll("input[name='SelectedPestIds'], input[name='SelectedDiseaseIds']").forEach(cb => {
        cb.addEventListener('change', updateTreatmentVisibility);
    });
});

function handleDrop(event) {
    event.preventDefault();
    const files = event.dataTransfer.files;
    if (files.length > 0) {
        const input = document.getElementById("ImageUpload");
        input.files = files;
        previewImage({ target: input });
    }
}

function updateTreatmentVisibility() {
    // Xử lý sâu hại
    document.querySelectorAll('.treatment-wrapper[data-pest-id]').forEach(wrapper => {
        const pestId = wrapper.getAttribute('data-pest-id');
        const checkbox = document.querySelector(`input[name='SelectedPestIds'][value='${pestId}']`);
        const isChecked = checkbox?.checked;

        // Hiển thị hoặc ẩn khối cách chữa
        wrapper.style.display = isChecked ? "block" : "none";

        // Nếu chưa mở, giữ trạng thái đóng
        const group = wrapper.querySelector('.treatment-group-pest');
        if (group && !group.classList.contains("open")) {
            group.classList.remove("open");
        }
    });

    // Xử lý bệnh hại
    document.querySelectorAll('.treatment-wrapper[data-disease-id]').forEach(wrapper => {
        const diseaseId = wrapper.getAttribute('data-disease-id');
        const checkbox = document.querySelector(`input[name='SelectedDiseaseIds'][value='${diseaseId}']`);
        const isChecked = checkbox?.checked;

        wrapper.style.display = isChecked ? "block" : "none";

        const group = wrapper.querySelector('.treatment-group-disease');
        if (group && !group.classList.contains("open")) {
            group.classList.remove("open");
        }
    });
}

document.addEventListener("DOMContentLoaded", () => {
    updateTreatmentVisibility();

    document.querySelectorAll("input[name='SelectedPestIds'], input[name='SelectedDiseaseIds']").forEach(cb => {
        cb.addEventListener('change', updateTreatmentVisibility);
    });

    document.querySelectorAll(".treatment-toggle").forEach(btn => {
        btn.addEventListener("click", () => {
            const wrapper = btn.closest(".treatment-wrapper");
            const group = wrapper.querySelector(".treatment-group");
            const isOpen = group.classList.contains("open");

            if (isOpen) {
                group.classList.remove("open");
            } else {
                group.classList.add("open");
            }
        });
    });
});

function updateTreatmentTags(group, id, name, checkbox) {
    const container = document.getElementById(`${group}-treatment-tags-${id}`);
    const tagId = `${group}-treatment-tag-${id}-${checkbox.value}`;
    const existing = document.getElementById(tagId);

    if (checkbox.checked && !existing) {
        const tag = document.createElement("span");
        tag.className = "badge bg-success text-white me-2 mb-2";
        tag.id = tagId;
        tag.innerHTML = `${name} <button type="button" class="btn-close btn-close-white btn-sm ms-1"
            onclick="removeTreatmentTag('${group}', ${id}, '${checkbox.value}')"></button>`;
        container.appendChild(tag);
    } else if (!checkbox.checked && existing) {
        existing.remove();
    }
}

function removeTreatmentTag(group, id, value) {
    const tagId = `${group}-treatment-tag-${id}-${value}`;
    const tag = document.getElementById(tagId);
    if (tag) tag.remove();

    const checkbox = document.querySelector(`input[name='SelectedTreatmentsBy${capitalize(group)}Id[${id}]'][value='${value}']`);
    if (checkbox) {
        checkbox.checked = false;
    }
}

document.addEventListener("click", function (e) {
    const isToggle = e.target.closest(".btn-outline-success");
    const isInsideDropdown = e.target.closest(".dropdown-multi");
    const isCheckbox = e.target.matches("input[type='checkbox']");
    if (!isToggle && !isInsideDropdown && !isCheckbox) {
        document.querySelectorAll(".dropdown-multi.show").forEach(dropdown => {
            dropdown.classList.remove("show");
        });
        // Đóng dropdown treatment sâu/bệnh
        document.querySelectorAll(".treatment-group-pest.open, .treatment-group-disease.open").forEach(group => {
            group.classList.remove("open");
        });
    }
});

function toggleTreatmentDropdown(id) {
  const group = document.getElementById(id);
  if (!group) return;

  // Đóng các dropdown khác nếu cần
  document.querySelectorAll(".treatment-group-pest.open, .treatment-group-disease.open").forEach(g => {
    if (g !== group) g.classList.remove("open");
  });

  group.classList.toggle("open");
}
