$(document).ready(function () {
  $("#select_all").on("click", function () {
    if (this.checked) {
      $("#select_one").each(function () {
        this.checked = true;
        console.log("yes");
    });
} else {
    $("#select_one").each(function () {
        this.checked = false;
        console.log("no");
    });
    }
  });

  $("#select_one").on("click", function () {
    if ($("#select_one:checked").length == $("#select_one").length) {
      $("#select_all").prop("checked", true);
    } else {
      $("#select_all").prop("checked", false);
    }
  });
});

var sList = "";
$("input[type=checkbox]").each(function () {
  var sThisVal = this.checked ? "1" : "0";
  sList += sList == "" ? sThisVal : "," + sThisVal;
});
console.log(sList);
