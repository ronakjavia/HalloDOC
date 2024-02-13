$(document).on('change', ':file', function (e) {
  console.log('in change')
  $('#fileDisplay').val(e.target.value)
})

function selectFileClick() {
  console.log('in trigger')
  $('#fileToUpload').trigger('click')
}
