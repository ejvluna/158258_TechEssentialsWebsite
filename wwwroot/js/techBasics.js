// techBasics.js

// A function to find a search term in the title, description, and content of each card
function searchTopics() {
    var input, filter, cards, card, title, description, content, i;
    // Get the search input element and its value, converted to uppercase for case-insensitive comparison
    input = document.getElementById('searchInput');
    filter = input.value.toUpperCase();
    // Get all elements with the class 'card'
    cards = document.getElementsByClassName('card');
    // Loop through all cards to check if they match the search term
    for (i = 0; i < cards.length; i++) {
        card = cards[i];
        // Get the title and description elements of the card
        title = card.querySelector('.card-title');
        description = card.querySelector('.card-text');
        // Get the content from the modal associated with this card
        var modalId = card.querySelector('.btn-primary').getAttribute('data-bs-target');
        var modal = document.querySelector(modalId);
        content = modal ? modal.querySelector('.modal-body').innerHTML : '';
        // Check if the search term is found in the title, description, or content
        if (title.innerText.toUpperCase().indexOf(filter) > -1 ||
            description.innerText.toUpperCase().indexOf(filter) > -1 ||
            content.toUpperCase().indexOf(filter) > -1) {
            // If found, display the card
            card.closest('.col').style.display = "";
        } else {
            // If not found, hide the card
            card.closest('.col').style.display = "none";
        }
    }
}

// Optional: Add an event listener to the search input to call the searchTopics function on keyup vs using the search button. Disabled atm 
/*
document.addEventListener('DOMContentLoaded', function () {
    const searchInput = document.getElementById('searchInput');
    if (searchInput) {
        searchInput.addEventListener('keyup', searchTopics);
    }
});
*/