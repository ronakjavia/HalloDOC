$(document).ready(function(){
    $('#select_all').on('click',function(){
        if(this.checked){
            $('.checkbox').each(function(){
                this.checked = true;
            });
        }else{
             $('.checkbox').each(function(){
                this.checked = false;
            });
        }
    });
    
    $('.checkbox').on('click',function(){
        if($('.checkbox:checked').length == $('.checkbox').length){
            $('#select_all').prop('checked',true);
        }else{
            $('#select_all').prop('checked',false);
        }
    });
});
function dow() {

    $('tbody tr').each(function () {
        if ($(this).find('.form-check-input').prop('checked')) {
            var downloadLink = $(this).find('.document-button').attr('href');

            var hiddenLink = document.createElement('a');
            hiddenLink.href = downloadLink;
            hiddenLink.target = '_blank';
            hiddenLink.download = '';
            document.body.appendChild(hiddenLink);
            hiddenLink.click();
            document.body.removeChild(hiddenLink);
        }
    });
}