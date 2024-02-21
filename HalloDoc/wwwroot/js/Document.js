$(function () {
    

    $('#topflexCheckDefault').change(function () {
        $('.table tbody input[type="checkbox"]').prop('checked', $(this).is(':checked'));
    });

    // Uncheck main checkbox in header when any checkbox in table body is unchecked
    $('.table tbody input[type="checkbox"]').change(function () {
        if (!$(this).is(':checked')) {
            $('#topflexCheckDefault').prop('checked', false);
        }
    });