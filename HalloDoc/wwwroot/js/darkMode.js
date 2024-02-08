// DARK-MODE

function darkmode(){
  var SetTheme = document.body;
  SetTheme.getAttribute("data-bs-theme")
  var theme;
  if(SetTheme.getAttribute("data-bs-theme") == 'light'){
      theme = "light";
  }else{
      theme = "dark";
  }
  // save to localStorage
  localStorage.setItem("PageTheme", JSON.stringify(theme));
}

setInterval(() => {
  let GetTheme = JSON.parse(localStorage.getItem("PageTheme"));
  if(GetTheme === "light"){
      document.body.setAttribute("data-bs-theme", "dark");
  }else{
      document.body.setAttribute("data-bs-theme", "light");
  }
}, 1);

