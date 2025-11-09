// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Script to adjust the height of specified text areas that runs when the DOM content is fully loaded.
document.addEventListener('DOMContentLoaded', function () {
    // Retrieve all textareas with the class 'auto-grow'
    const autoGrowTextareas = document.querySelectorAll('.auto-grow');
    // Loop through each textarea with the class 'auto-grow'
    autoGrowTextareas.forEach(textarea => {
        // Add an event listener to adjust the height on input
        textarea.addEventListener('input', autoGrow);
        // Initial call to set the height to the default value set by CSS
        autoGrow.call(textarea);
    });

    function autoGrow() {
        // Reset the height to auto to calculate the new scroll height
        this.style.height = 'auto';
        // Set the height to the scroll height to fit the content
        this.style.height = (this.scrollHeight) + 'px';
    }
});
