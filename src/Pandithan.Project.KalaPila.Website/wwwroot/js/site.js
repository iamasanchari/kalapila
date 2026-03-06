// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code. 

 
function getCookie(cname) {
    var name = cname + "=";
    var decodedCookie = decodeURIComponent(document.cookie);
    var ca = decodedCookie.split(';');
    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0) == ' ') {
            c = c.substring(1);
        }
        if (c.indexOf(name) == 0) {
            return c.substring(name.length, c.length);
        }
    }
    return "";
}

function getQueryStringValue(key) {
    return decodeURIComponent(window.location.search.replace(new RegExp("^(?:.*[&\\?]" + encodeURIComponent(key).replace(/[\.\+\*]/g, "\\$&") + "(?:\\=([^&]*))?)?.*$", "i"), "$1"));
}  


function InvokeToaster() {
    // Get the snackbar DIV
    var x = document.getElementById("snackbar");

    // Add the "show" class to DIV
    x.className = "show";

    // After 3 seconds, remove the show class from DIV
    setTimeout(function () { x.className = x.className.replace("show", ""); }, 3000);
}

$(document).ready(function () {

    $('#ArgumentCollector').fadeOut(1000);

    if ($('#ScrollDiv').length) {

    
        $("#ScrollDiv").stop().animate({ scrollTop: $("#ScrollDiv")[0].scrollHeight }, 1000);
    
    }

    if ($('#isArgumentCb').length) {

         

        $('#isArgumentCb').change(function () {
            if (this.checked) {
               
                $('#ArgumentCollector').fadeIn(1000);
            }
            else {
                
                $('#ArgumentCollector').fadeOut(1000);
            }
            
        });
    }
});

postBackResponse = function (xhr) {

    alert(xhr.responseJSON.responseMessage);
    location.reload();
};



 