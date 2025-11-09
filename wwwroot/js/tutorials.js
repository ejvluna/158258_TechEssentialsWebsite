// tutorial.js contains all the client-side logic for the tutorials page

// Function filters tutorials based on selected category
$(document).ready(function () {
    function filterTutorials() {
        var selectedCategory = $('#categoryFilter').val();
        // Loop through each tutorial card to check its category
        $('.tutorial-card').each(function () {
            var card = $(this);
            var cardCategory = card.data('category');
            // Show or hide the card based on the selected category
            if (selectedCategory === 'all' || cardCategory === selectedCategory) {
                card.show();
            } else {
                card.hide();
            }
        });
    }

    // Event listener to filter items based on category selection change
    $('#categoryFilter').on('change', function () {
        filterTutorials();
    });

});