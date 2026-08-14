document.addEventListener('DOMContentLoaded', () => {
    const deleteModal = document.getElementById('globalDeleteModal');

    if (deleteModal) {
        deleteModal.addEventListener('show.bs.modal', event => {
            const button = event.relatedTarget;

            //Pobranie danych z atrybutów klikniętego przycisku
            const actionUrl = button.getAttribute('data-delete-url');
            const itemName = button.getAttribute('data-item-name') || 'ten element';
            const subtext = button.getAttribute('data-subtext') || 'Tej operacji nie można cofnąć.';

            //Podmiana zawartości
            deleteModal.querySelector('#globalDeleteModalText').innerHTML =
                `Czy na pewno chcesz usunąć <strong>${itemName}</strong>?`;
            deleteModal.querySelector('#globalDeleteModalSubtext').textContent = subtext;

            //Usunięcie adresu formularza (post)
            deleteModal.querySelector('#globalDeleteForm').action = actionUrl;
        });
    }
});