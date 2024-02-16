document.getElementById('continue').addEventListener('click', function () {
  var selectedOption = document.querySelector(
    'input[name="options-outlined"]:checked',
  ).id

  if (selectedOption === 'me') {
    // Redirect to me request view page
    window.location.href = '/Dashboard/Me'
  } else if (selectedOption === 'some') {
    // Redirect to other request view page
    window.location.href = '/Dashboard/SomeOneElse'
  } else {
    // Redirect to other request view page
    window.location.href = '/Dashboard/Dashboard'
  }
})
