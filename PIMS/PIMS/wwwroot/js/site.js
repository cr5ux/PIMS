// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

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