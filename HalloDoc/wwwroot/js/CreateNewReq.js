document.getElementById('continue').addEventListener('click', function () {
  var selectedOption = document.querySelector('input[name="options-outlined"]:checked').id

  if (selectedOption === 'me') {
    window.location.href = '/Dashboard/Me'
  } else if (selectedOption === 'some') {
    window.location.href = '/Dashboard/SomeOneElse'
  } else {
    // Redirect to other request view page
    window.location.href = '/Dashboard/Dashboard'
  }
})
