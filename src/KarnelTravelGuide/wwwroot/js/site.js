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

// Detail page gallery: a click on a small photo shows it in the big frame (#ktMainPhoto).
document.addEventListener("click", function (e) {
    var thumb = e.target.closest ? e.target.closest(".kt-thumb") : null;
    var main = document.getElementById("ktMainPhoto");
    if (!thumb || !main) return;
    delete main.dataset.fallback;                // allow the placeholder swap again for the new photo
    main.src = thumb.dataset.photo;
    document.querySelectorAll(".kt-thumb").forEach(function (t) {
        t.classList.toggle("active", t === thumb);
        t.setAttribute("aria-pressed", t === thumb ? "true" : "false");
    });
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
