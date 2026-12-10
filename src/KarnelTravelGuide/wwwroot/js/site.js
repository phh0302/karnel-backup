// =====================================================================
// Karnel Travel Guide - small helpers used on several pages
// =====================================================================

// Replace a missing photo with the placeholder image (GUI Standards, section 6).
// Images opt in with the class "kt-img".
document.addEventListener("error", function (e) {
    var img = e.target;
    if (img && img.tagName === "IMG" && img.classList.contains("kt-img") && !img.dataset.fallback) {
        img.dataset.fallback = "1";              // only swap once, to avoid a loop
        img.src = "/images/placeholder.svg";
    }
}, true); // capture phase: image error events do not bubble

// Detail page gallery: small photos (.kt-thumb) and the arrows over the big photo (#ktMainPhoto)
// choose which photo is shown; the left / right arrow keys work too. The arrows wrap around.
function ktShowPhoto(index) {
    var thumbs = document.querySelectorAll(".kt-thumb");
    var main = document.getElementById("ktMainPhoto");
    if (!main || thumbs.length === 0) return;
    index = (index + thumbs.length) % thumbs.length;
    delete main.dataset.fallback;                // allow the placeholder swap again for the new photo
    main.src = thumbs[index].dataset.photo;
    thumbs.forEach(function (t, i) {
        t.classList.toggle("active", i === index);
        t.setAttribute("aria-pressed", i === index ? "true" : "false");
    });
    var count = document.querySelector(".kt-photo-count");
    if (count) count.textContent = (index + 1) + " / " + thumbs.length;
}

function ktCurrentPhoto() {
    var thumbs = Array.prototype.slice.call(document.querySelectorAll(".kt-thumb"));
    return Math.max(0, thumbs.findIndex(function (t) { return t.classList.contains("active"); }));
}

document.addEventListener("click", function (e) {
    if (!e.target.closest) return;
    var thumb = e.target.closest(".kt-thumb");
    if (thumb) {
        ktShowPhoto(Array.prototype.indexOf.call(document.querySelectorAll(".kt-thumb"), thumb));
        return;
    }
    var arrow = e.target.closest(".kt-photo-nav");
    if (arrow) ktShowPhoto(ktCurrentPhoto() + Number(arrow.dataset.step));
});

document.addEventListener("keydown", function (e) {
    if (!document.querySelector(".kt-photo-nav")) return;
    var tag = (e.target.tagName || "").toLowerCase();
    if (tag === "input" || tag === "textarea" || tag === "select" || e.target.isContentEditable) return;
    if (e.key === "ArrowLeft") ktShowPhoto(ktCurrentPhoto() - 1);
    else if (e.key === "ArrowRight") ktShowPhoto(ktCurrentPhoto() + 1);
});


// Admin photo pickers (input[data-photo-preview]): show small previews of the chosen photos.
document.addEventListener("change", function (e) {
    var input = e.target;
    if (!input.matches || !input.matches("input[type=file][data-photo-preview]")) return;
    var box = input.parentElement.querySelector(".kt-photo-preview");
    if (!box) return;
    box.innerHTML = "";
    Array.prototype.forEach.call(input.files, function (file) {
        if (!file.type || file.type.indexOf("image/") !== 0) return;
        var img = document.createElement("img");
        img.src = URL.createObjectURL(file);
        img.alt = "";
        img.title = file.name;
        box.appendChild(img);
    });
});

// "List your business" form: show only the fields of the chosen type (elements with
// data-for-types="Hotel Resort") and switch the price / capacity labels (data-label-hotel ...).
// Hidden fields are skipped by jQuery validation, so they never block the form.
function ktApplyListingType(select) {
    var type = select.value;
    var form = select.form;
    form.querySelectorAll("[data-for-types]").forEach(function (el) {
        el.hidden = !type || el.dataset.forTypes.split(" ").indexOf(type) < 0;
    });
    form.querySelectorAll("label[data-label-hotel]").forEach(function (label) {
        if (!label.dataset.defaultLabel) label.dataset.defaultLabel = label.textContent;
        label.textContent = (type && label.getAttribute("data-label-" + type.toLowerCase())) || label.dataset.defaultLabel;
    });
}

document.addEventListener("change", function (e) {
    if (e.target.matches && e.target.matches("select[data-listing-type]")) ktApplyListingType(e.target);
});

document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll("select[data-listing-type]").forEach(ktApplyListingType);
});
