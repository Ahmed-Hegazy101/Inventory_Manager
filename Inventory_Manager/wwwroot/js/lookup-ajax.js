(() => {
    const app = document.getElementById("lookupApp");
    if (!app) return;

    const controller = app.dataset.controller;
    const singular = app.dataset.singular;
    const listContainer = document.getElementById("lookupListContainer");
    const searchForm = document.getElementById("lookupSearchForm");
    const searchInput = document.getElementById("lookupSearchInput");
    const resetBtn = document.getElementById("btnResetSearch");
    const openCreateBtn = document.getElementById("btnOpenCreate");
    const feedbackBox = document.getElementById("ajaxFeedback");
    const feedbackText = document.getElementById("ajaxFeedbackText");
    const modalEl = document.getElementById("lookupModal");
    const modalTitle = document.getElementById("lookupModalTitle");
    const modalBody = document.getElementById("lookupModalBody");
    const modal = new bootstrap.Modal(modalEl);

    function getAntiForgeryToken() {
        const tokenInput = modalBody.querySelector('input[name="__RequestVerificationToken"]')
            || document.querySelector('#antiForgeryHolder input[name="__RequestVerificationToken"]');
        return tokenInput ? tokenInput.value : "";
    }

    function showFeedback(message, isSuccess) {
        feedbackBox.classList.remove("d-none", "alert-success", "alert-danger");
        feedbackBox.classList.add(isSuccess ? "alert-success" : "alert-danger");
        feedbackText.textContent = message;
    }

    function getCurrentPage() {
        const wrapper = document.getElementById("lookupListWrapper");
        return wrapper ? parseInt(wrapper.dataset.currentPage || "1", 10) : 1;
    }

    async function loadList(page = 1) {
        const term = searchInput ? searchInput.value.trim() : "";
        const params = new URLSearchParams({ page: String(page) });
        if (term) params.set("searchTerm", term);

        listContainer.style.opacity = "0.6";
        try {
            const response = await fetch(`/${controller}/ListPartial?${params.toString()}`, {
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });
            if (!response.ok) throw new Error("Failed to load list.");
            listContainer.innerHTML = await response.text();
        } catch (err) {
            showFeedback(err.message || "Error loading list.", false);
        } finally {
            listContainer.style.opacity = "1";
        }
    }

    searchForm?.addEventListener("submit", (e) => {
        e.preventDefault();
        loadList(1);
    });

    resetBtn?.addEventListener("click", () => {
        if (searchInput) searchInput.value = "";
        loadList(1);
    });

    listContainer?.addEventListener("click", async (e) => {
        const pageLink = e.target.closest(".ajax-page-link");
        if (pageLink) {
            e.preventDefault();
            const page = parseInt(pageLink.dataset.page || "1", 10);
            if (!pageLink.parentElement?.classList.contains("disabled")) {
                await loadList(page);
            }
            return;
        }

        const detailsBtn = e.target.closest(".btn-ajax-details");
        if (detailsBtn) {
            const id = detailsBtn.dataset.id;
            modalTitle.textContent = `${singular} Details`;
            modalBody.innerHTML = `<div class="text-center py-3 text-secondary">Loading...</div>`;
            modal.show();

            const res = await fetch(`/${controller}/Details/${id}`);
            modalBody.innerHTML = res.ok ? await res.text() : `<div class="text-danger">Unable to load details.</div>`;
            return;
        }

        const editBtn = e.target.closest(".btn-ajax-edit");
        if (editBtn) {
            const id = editBtn.dataset.id;
            modalTitle.textContent = `Edit ${singular}`;
            modalBody.innerHTML = `<div class="text-center py-3 text-secondary">Loading...</div>`;
            modal.show();

            const res = await fetch(`/${controller}/EditForm/${id}`);
            modalBody.innerHTML = res.ok ? await res.text() : `<div class="text-danger">Unable to load form.</div>`;
            return;
        }

        const deleteBtn = e.target.closest(".btn-ajax-delete");
        if (deleteBtn) {
            const id = deleteBtn.dataset.id;
            const name = deleteBtn.dataset.name || singular;
            if (!confirm(`Are you sure you want to delete ${singular.toLowerCase()} "${name}"?`)) {
                return;
            }

            deleteBtn.disabled = true;
            try {
                const body = new URLSearchParams();
                body.append("__RequestVerificationToken", getAntiForgeryToken());

                const res = await fetch(`/${controller}/DeleteAjax/${id}`, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
                        "X-Requested-With": "XMLHttpRequest"
                    },
                    body: body.toString()
                });
                const data = await res.json();
                showFeedback(data.message, Boolean(data.success));
                if (data.success) {
                    await loadList(getCurrentPage());
                }
            } catch {
                showFeedback("Failed to delete item.", false);
            } finally {
                deleteBtn.disabled = false;
            }
        }
    });

    openCreateBtn?.addEventListener("click", async () => {
        modalTitle.textContent = `Create ${singular}`;
        modalBody.innerHTML = `<div class="text-center py-3 text-secondary">Loading...</div>`;
        modal.show();

        const res = await fetch(`/${controller}/CreateForm`);
        modalBody.innerHTML = res.ok ? await res.text() : `<div class="text-danger">Unable to load form.</div>`;
    });

    modalBody?.addEventListener("submit", async (e) => {
        const form = e.target.closest("#lookupAjaxForm");
        if (!form) return;
        e.preventDefault();

        const submitBtn = form.querySelector("#btnAjaxSave");
        const spinner = form.querySelector("#ajaxSaveSpinner");
        const isCreate = form.dataset.action === "CreateAjax";
        const id = form.dataset.id;
        const url = isCreate ? `/${controller}/CreateAjax` : `/${controller}/EditAjax/${id}`;

        if (submitBtn) submitBtn.disabled = true;
        if (spinner) spinner.classList.remove("d-none");

        try {
            const formData = new URLSearchParams(new FormData(form));
            const res = await fetch(url, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
                    "X-Requested-With": "XMLHttpRequest"
                },
                body: formData.toString()
            });

            if (res.status === 400) {
                modalBody.innerHTML = await res.text();
                return;
            }

            const data = await res.json();
            if (data.success) {
                modal.hide();
                showFeedback(data.message, true);
                await loadList(isCreate ? 1 : getCurrentPage());
            } else {
                showFeedback(data.message || "Operation failed.", false);
            }
        } catch {
            showFeedback("Network error while saving.", false);
        } finally {
            const currentBtn = modalBody.querySelector("#btnAjaxSave");
            const currentSpinner = modalBody.querySelector("#ajaxSaveSpinner");
            if (currentBtn) currentBtn.disabled = false;
            if (currentSpinner) currentSpinner.classList.add("d-none");
        }
    });
})();