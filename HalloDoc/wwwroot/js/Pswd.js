function validatePswd() {
    var pswd = document.UName.innerHTML;
    console.log(pswd);

    var validRegex = /^(?=.*[0-9])(?=.*[!@#$%^&*])[a-zA-Z0-9!@#$%^&*]{8,15}$/;

    if (pswd.match(validRegex)) {
        document.getElementById('pword').innerHTML = '';
        return true;
    }
    else {
        document.getElementById('pword').innerHTML = '';
        document.getElementById('pword').innerHTML = 'Please provide correct Password.';
        document.formprofile.Pword.focus();
        return false;
    }
}