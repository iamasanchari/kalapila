var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

//Disable send button until connection is established
document.getElementById("sendButton").disabled = true;

connection.on("ReceiveMessage", function (user, message, topicId,Uid) {
    var msg = message.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
    var encodedMsg = user + " says " + msg; 

    if (topicId == getCookie('CurrTopic')) {

   
        $("#messagesList").append("<div><Strong> <i class='fa fa-bell'></i> " + user + " :</strong> " + msg+" </div>")

    $("#ScrollDiv").stop().animate({ scrollTop: $("#ScrollDiv")[0].scrollHeight }, 1000);
}
});

connection.start().then(function () {
    document.getElementById("sendButton").disabled = false;
}).catch(function (err) {
    return console.error(err.toString());
});

document.getElementById("sendButton").addEventListener("click", function (event) {
     
    var message = document.getElementById("messageInput").value;
     

    if (message== '') {
        return;

    }

    $("#messageInput").val('');

    connection.invoke("SendMessage", getCookie('NickName'), message, getCookie('CurrTopic'), getCookie('Uid')).catch(function (err) {
        return console.error(err.toString());
    });
    event.preventDefault();
});
