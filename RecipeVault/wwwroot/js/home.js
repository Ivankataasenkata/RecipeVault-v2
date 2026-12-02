// Home page "menu board": client-side filtering of the recipe cards already
// rendered by the server, plus a "Surprise me" chef's pick. No extra requests.
(function () {
    "use strict";

    var board = document.getElementById("menuBoard");
    if (!board) {
        return;
    }

    var items = Array.prototype.slice.call(document.querySelectorAll(".menu-item"));
    var chips = Array.prototype.slice.call(board.querySelectorAll(".menu-chip"));
    var countLabel = document.getElementById("menuCount");
    var emptyState = document.getElementById("menuEmpty");
    var surpriseButton = document.getElementById("surpriseMe");
    var resetButton = document.getElementById("menuReset");

    var state = { difficulty: "all", cuisine: "all" };

    function matches(item) {
        var difficultyOk = state.difficulty === "all" || item.dataset.difficulty === state.difficulty;
        var cuisineOk = state.cuisine === "all" || item.dataset.cuisine === state.cuisine;
        return difficultyOk && cuisineOk;
    }

    function applyFilter() {
        var visible = 0;
        items.forEach(function (item) {
            var show = matches(item);
            item.classList.toggle("is-hidden", !show);
            if (show) {
                visible++;
            }
        });

        if (countLabel) {
            countLabel.textContent = visible === 1 ? "1 dish" : visible + " dishes";
        }
        if (emptyState) {
            emptyState.classList.toggle("d-none", visible !== 0);
        }

        chips.forEach(function (chip) {
            var group = chip.dataset.group;
            chip.classList.toggle("active", state[group] === chip.dataset.value);
        });
    }

    chips.forEach(function (chip) {
        chip.addEventListener("click", function () {
            state[chip.dataset.group] = chip.dataset.value;
            applyFilter();
        });
    });

    if (resetButton) {
        resetButton.addEventListener("click", function () {
            state.difficulty = "all";
            state.cuisine = "all";
            applyFilter();
        });
    }

    if (surpriseButton) {
        surpriseButton.addEventListener("click", function () {
            var candidates = items.filter(matches);
            items.forEach(function (item) {
                var card = item.querySelector(".recipe-card");
                if (card) {
                    card.classList.remove("is-pick");
                }
            });

            if (candidates.length === 0) {
                return;
            }

            var pick = candidates[Math.floor(Math.random() * candidates.length)];
            var pickCard = pick.querySelector(".recipe-card");
            if (pickCard) {
                pickCard.classList.add("is-pick");
                pick.scrollIntoView({ behavior: "smooth", block: "center" });
                window.setTimeout(function () {
                    pickCard.classList.remove("is-pick");
                }, 3000);
            }
        });
    }

    applyFilter();
})();
