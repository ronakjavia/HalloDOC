$(document).ready(function () {
    $('#confirmBtn').click(function () {
        console.log("hiii");
        var textarea = $('#textarea').val();
        console.log(textarea);
        $.ajax({
            type: 'POST',
            url: '/Admin/CancelCase',
            data: {
                data : textarea,
            }
        });
    });
});