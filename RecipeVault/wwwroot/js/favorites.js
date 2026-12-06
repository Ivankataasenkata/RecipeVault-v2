// Favourite heart on the recipe details page: submits the toggle form with fetch
// and updates the button in place, so the page is not reloaded. The form's own
// anti-forgery token is sent along, and X-Requested-With tells the controller
// to answer with JSON instead of a redirect.
(function () {
    "use strict";

    var form = document.querySelector("[data-favorite-form]");
    if (!form) {
        return;
    }

    var button = form.querySelector("button");
    var icon = form.querySelector("[data-favorite-icon]");
    var label = form.querySelector("[data-favorite-label]");
    var count = form.querySelector("[data-favorite-count]");

    function render(isFavorite, favoriteCount) {
        button.classList.toggle("is-active", isFavorite);
        button.setAttribute("aria-pressed", isFavorite ? "true" : "false");
        button.title = isFavorite ? "Remove from favourites" : "Save to favourites";
        icon.textContent = isFavorite ? "\u2665" : "\u2661";
        label.textContent = isFavorite ? "Saved" : "Save to favourites";
        count.textContent = favoriteCount;
    }

    function onSubmit(event) {
        event.preventDefault();
        button.disabled = true;

        fetch(form.action, {
            method: "POST",
            body: new FormData(form),
            headers: { "X-Requested-With": "XMLHttpRequest" },
            credentials: "same-origin"
        })
            .then(function (response) {
                if (!response.ok) {
                    throw new Error("Toggle failed with status " + response.status);
                }
                return response.json();
            })
            .then(function (data) {
                render(data.isFavorite, data.count);
            })
            .catch(function () {
                // Fall back to the full-page POST so the action still goes through.
                form.removeEventListener("submit", onSubmit);
                form.submit();
            })
            .finally(function () {
                button.disabled = false;
            });
    }

    form.addEventListener("submit", onSubmit);
})();
