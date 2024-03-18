// Cancel Case
$(document).ready(function () {
    $('.ConfirmId').click(function () {

        var id = $('#ReqId').val();
        var textarea = $('.TextId').val();
        var select = $('.SelectId').val();

        console.log(id);
        console.log(textarea);
        console.log(select);

        $.ajax({
            type: 'POST',
            url: '/Admin/CancelCase',
            data: {
                id: id,
                text: textarea,
                select: select,
            },
            success: function (data) {
                alert("Cancelled");
                location.reload();
            }
        });

        $('.btn-close').click();
    });
});

// Assign Case
$(document).ready(function () {
    $('.Assignsubmit').click(function () {

        var id = $('#ReqId').val();
        var textarea = $('.AssignText').val();
        var select1 = $('.AssignSelect1').val();
        var select2 = $('.AssignSelect2').val();

        console.log(id);
        console.log(textarea);
        console.log(select1);
        console.log(select2);

        $.ajax({
            type: 'POST',
            url: '/Admin/AssignCase',
            data: {
                id: id,
                text: textarea,
                region: select1,
                phy: select2,
            },
            success: function (data) {
                alert("Assigned");
                location.reload();
            }
        });

        $('.btn-close').click();
    });
});