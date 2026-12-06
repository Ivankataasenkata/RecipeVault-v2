// Shopping list stored in HTML5 Local Storage under one key. Two pages use it:
//  - Recipe details: "Add ingredients to shopping list" saves the recipe's ingredients.
//  - /ShoppingList: renders the saved recipes with checkboxes, remembers what is ticked,
//    and can remove one recipe or clear everything.
// Shape: [{ recipeId, title, url, ingredients: [{ text, done }] }]
(function () {
    "use strict";

    var STORAGE_KEY = "rv-shopping-list";

    function load() {
        try {
            var raw = window.localStorage.getItem(STORAGE_KEY);
            var list = raw ? JSON.parse(raw) : [];
            return Array.isArray(list) ? list : [];
        } catch (e) {
            return [];
        }
    }

    function save(list) {
        window.localStorage.setItem(STORAGE_KEY, JSON.stringify(list));
    }

    // ---------- Recipe details page: the "add" button ----------
    var addButton = document.getElementById("addToShoppingList");
    if (addButton) {
        var ingredientNodes = document.querySelectorAll("[data-ingredient]");
        var feedback = document.getElementById("shoppingFeedback");

        addButton.addEventListener("click", function () {
            var list = load();
            var recipeId = Number(addButton.dataset.recipeId);
            var entry = {
                recipeId: recipeId,
                title: addButton.dataset.recipeTitle,
                url: addButton.dataset.recipeUrl,
                ingredients: Array.prototype.map.call(ingredientNodes, function (node) {
                    return { text: node.textContent.trim(), done: false };
                })
            };

            var existingIndex = list.findIndex(function (item) { return item.recipeId === recipeId; });
            if (existingIndex >= 0) {
                list[existingIndex] = entry;
            } else {
                list.push(entry);
            }
            save(list);

            addButton.classList.add("is-added");
            addButton.textContent = "✓ Added to shopping list";
            if (feedback) {
                feedback.hidden = false;
            }
        });
    }

    // ---------- Shopping list page ----------
    var container = document.getElementById("shoppingList");
    if (!container) {
        return;
    }

    var emptyState = document.getElementById("shoppingEmpty");
    var summary = document.getElementById("shoppingSummary");
    var clearButton = document.getElementById("shoppingClear");

    function escapeHtml(text) {
        var div = document.createElement("div");
        div.textContent = text;
        return div.innerHTML;
    }

    function render() {
        var list = load();
        container.innerHTML = "";

        var hasItems = list.length > 0;
        emptyState.hidden = hasItems;
        clearButton.hidden = !hasItems;
        summary.hidden = !hasItems;

        if (!hasItems) {
            return;
        }

        var total = 0;
        var done = 0;

        list.forEach(function (recipe, recipeIndex) {
            var card = document.createElement("div");
            card.className = "col-md-6";

            var rows = recipe.ingredients.map(function (ingredient, ingredientIndex) {
                total += 1;
                if (ingredient.done) { done += 1; }
                var id = "ing-" + recipeIndex + "-" + ingredientIndex;
                return '<li class="list-group-item d-flex align-items-center gap-2">' +
                    '<input class="form-check-input mt-0" type="checkbox" id="' + id + '"' +
                    ' data-recipe="' + recipeIndex + '" data-ingredient="' + ingredientIndex + '"' +
                    (ingredient.done ? " checked" : "") + ' />' +
                    '<label class="form-check-label flex-grow-1' + (ingredient.done ? " text-decoration-line-through text-muted" : "") + '" for="' + id + '">' +
                    escapeHtml(ingredient.text) + "</label></li>";
            }).join("");

            card.innerHTML =
                '<div class="card h-100 shopping-card">' +
                '<div class="card-header d-flex justify-content-between align-items-center">' +
                '<a href="' + escapeHtml(recipe.url) + '" class="fw-semibold text-decoration-none">🍲 ' + escapeHtml(recipe.title) + "</a>" +
                '<button type="button" class="btn btn-sm btn-outline-danger" data-remove="' + recipeIndex + '" title="Remove recipe from list">✕</button>' +
                "</div>" +
                '<ul class="list-group list-group-flush">' + rows + "</ul>" +
                "</div>";

            container.appendChild(card);
        });

        summary.textContent = done + " of " + total + " ingredient" + (total === 1 ? "" : "s") + " ticked off.";
    }

    container.addEventListener("change", function (event) {
        var checkbox = event.target;
        if (checkbox.type !== "checkbox") {
            return;
        }
        var list = load();
        list[Number(checkbox.dataset.recipe)].ingredients[Number(checkbox.dataset.ingredient)].done = checkbox.checked;
        save(list);
        render();
    });

    container.addEventListener("click", function (event) {
        var removeButton = event.target.closest("[data-remove]");
        if (!removeButton) {
            return;
        }
        var list = load();
        list.splice(Number(removeButton.dataset.remove), 1);
        save(list);
        render();
    });

    clearButton.addEventListener("click", function () {
        if (window.confirm("Remove everything from your shopping list?")) {
            window.localStorage.removeItem(STORAGE_KEY);
            render();
        }
    });

    render();
})();
