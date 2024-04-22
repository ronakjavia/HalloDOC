function validateEmail() {
    var emailID = document.form1.Email.value;
    var validRegex = /^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$/;

    if (emailID.match(validRegex)) {
        document.getElementById('email').innerHTML = '';
        return true;
    }
    else {
        document.getElementById('email').innerHTML = '';
        document.getElementById('email').innerHTML = 'Please provide correct email id.';
        document.form1.Email.focus();
        return false;
    }
}