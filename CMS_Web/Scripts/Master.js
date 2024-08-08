// JavaScript to toggle the dropdown
//document.addEventListener('DOMContentLoaded', function () {
//    var dropdownToggles = document.querySelectorAll('.nav nav-pills > ul > li > a');
//    dropdownToggles.forEach(function (toggle) {
//        toggle.addEventListener('click', function (event) {
//            event.preventDefault();
//            var dropdown = this.nextElementSibling;
//            if (dropdown.style.display == 'block') {
//                dropdown.style.display = 'none';
//            } else {
//                dropdown.style.display = 'block';
//            }
//        });
//    });
//});

//document.addEventListener('DOMContentLoaded', function () {
//    var dropdownToggles = document.querySelectorAll('#menu .nav-link');
//    dropdownToggles.forEach(function (toggle) {
//        toggle.addEventListener('click', function (event) {
//            // Check if this nav-link has a collapse (submenu)
//            var collapseElement = this.nextElementSibling;
//            if (collapseElement && collapseElement.classList.contains('collapse')) {
//                event.preventDefault(); // Prevent default anchor behavior
//                // Toggle the show class on the submenu
//                collapseElement.classList.toggle('show');
//            }
//        });
//    });
//});

$(document).ready(function () {
        $('.gridview_datatable').DataTable();
});