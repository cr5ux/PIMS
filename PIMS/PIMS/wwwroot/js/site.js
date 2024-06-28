

// Write your JavaScript code.
function openNav() {
    if (document.getElementById("sidebar").style.width == "0px") {
        document.getElementById("sidebar").style.visibility = "visible";
        document.getElementById("sidebar").style.width = "250px";
    }
    else if (document.getElementById("sidebar").style.width != "0px") {
        document.getElementById("sidebar").style.visibility = "Hidden";
        document.getElementById("sidebar").style.width = "0px"
    }
  
}
//@media screen {
//    .printable { display: none;}
//    .non-printable { display: block;}
//}

//@media print {
//    .non-printable { display: none;}
//    .printable { display: block;}
//}