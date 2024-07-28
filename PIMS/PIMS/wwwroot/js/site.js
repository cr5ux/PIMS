

// Write your JavaScript code.
document.getElementById("sidebar2").style.visibility = "hidden";
document.getElementById("sidebar2").style.width = "0px";

function openNav() {
   

    if (window.innerWidth <= 635 && document.getElementById("sidebar").style.visibility == "hidden") {
    
        document.getElementById("sidebar").style.visibility = "visible";
        document.getElementById("sidebar").style.width = "100%"
        document.getElementById("sidebar2").style.visibility = "hidden";
        document.getElementById("sidebar2").style.width = "0";
    }
    else if (window.innerWidth <= 635 && document.getElementById("sidebar").style.visibility == "visible") {
     
        document.getElementById("sidebar").style.visibility = "hidden";
        document.getElementById("sidebar").style.width = "0"
        document.getElementById("sidebar2").style.visibility = "hidden";
        document.getElementById("sidebar2").style.width = "0";
    }
    else if (window.innerWidth > 635 &&document.getElementById("sidebar").style.width == "0px") {
        document.getElementById("sidebar2").style.visibility = "hidden";
        document.getElementById("sidebar2").style.width = "0px";
        document.getElementById("sidebar").style.visibility = "visible";
        document.getElementById("sidebar").style.width = "200px";
    }
    else if (window.innerWidth > 635 && document.getElementById("sidebar").style.width != "0px") {

        document.getElementById("sidebar").style.visibility = "hidden";
        document.getElementById("sidebar2").style.visibility = "visible";
        document.getElementById("sidebar2").style.width = "40px";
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