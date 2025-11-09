// GlossaryItem.js contains the JavaScript functions required to display the glossary item modal and sort the glossary table

// Function updates the sort indicators on the glossary table headers
function updateSortIndicators(columnIndex, direction) {
    // Get all table header elements
    const headers = document.querySelectorAll('th');
    // Loop through each header to update the sort indicators
    headers.forEach((header, index) => {
        // Remove existing sort indicator classes
        header.classList.remove('sorting-asc', 'sorting-desc');
        // Add the appropriate sort indicator class to the sorted column
        if (index === columnIndex) {
            header.classList.add(direction === 'asc' ? 'sorting-asc' : 'sorting-desc');
        }
    });
}

// Function sorts the glossary table by the specified column index using the specified direction (ascending or descending)
function sortTable(n) {
    var table, rows, switching, i, x, y, shouldSwitch, dir, switchcount = 0;
    table = document.querySelector("table");
    switching = true;
    dir = "asc"; // Set the initial sorting direction to ascending
    // Use a loop to continue switching rows until no more switches are needed
    while (switching) {
        switching = false;
        rows = table.rows;
        // Loop through all table rows (except the header row) to find rows that need to be switched
        for (i = 1; i < (rows.length - 1); i++) {
            shouldSwitch = false;
            x = rows[i].getElementsByTagName("TD")[n];
            y = rows[i + 1].getElementsByTagName("TD")[n];
            // Compare the two rows based on the current direction
            if (dir == "asc") {
                // If the current direction is ascending, check if the current row should switch with the next row
                if (x.innerHTML.toLowerCase() > y.innerHTML.toLowerCase()) {
                    shouldSwitch = true;
                    break;
                }
                // If the current direction is descending, check if the current row should switch with the next row
            } else if (dir == "desc") {
                if (x.innerHTML.toLowerCase() < y.innerHTML.toLowerCase()) {
                    shouldSwitch = true;
                    break;
                }
            }
        }
        // If a switch is required, switch the rows and mark that a switch has been done
        if (shouldSwitch) {
            rows[i].parentNode.insertBefore(rows[i + 1], rows[i]);
            switching = true;
            switchcount++;
        
        } else {
            // If no switch has been done and the direction is "asc", set the direction to "desc" and continue sorting
            if (switchcount == 0 && dir == "asc") {
                dir = "desc";
                switching = true;
            }
        }
    }
    // After sorting is complete update the sort visual indicators
    updateSortIndicators(n, dir);
}

// Function searches the glossary for a search term and hides rows that do not match the search term
function searchGlossary() {
    const input = document.getElementById('searchInput');
    const filter = input.value.toUpperCase();
    const table = document.querySelector('table');
    const rows = table.getElementsByTagName('tr');
    // Loop through all table rows, starting from the second row (index 1) to skip the header
    for (let i = 1; i < rows.length; i++) {
        const term = rows[i].getElementsByTagName('td')[0];
        const definition = rows[i].getElementsByTagName('td')[1];
        // Check if the term or definition cell exists before comparing their text content with the search filter
        if (term || definition) {
            const termText = term.textContent || term.innerText;
            const definitionText = definition.textContent || definition.innerText;
            // Display the row if the filter matches the term or definition (defaults to show row for empty string)
            if (termText.toUpperCase().indexOf(filter) > -1 || definitionText.toUpperCase().indexOf(filter) > -1) {
                rows[i].style.display = '';
            } else {
                rows[i].style.display = 'none';
            }
        }
    }
}

// Function adds event listener to the search input to call the searchGlossary function when the input value changes
document.addEventListener('DOMContentLoaded', function () {
    const searchInput = document.getElementById('searchInput');
    // Check if the search input element exists
    if (searchInput) {
        // Add event listener to call searchGlossary function on keyup event
        searchInput.addEventListener('keyup', searchGlossary);
    }
});