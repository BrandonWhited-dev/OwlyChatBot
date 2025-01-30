const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .build();

connection.start().catch(err => console.error(err.toString()));

connection.on("ReceiveMessage", (user, message) => {
    const li = document.createElement("li");
    li.innerHTML = `<strong>${user}:</strong> ${message}`;
    document.getElementById("messagesList").appendChild(li);
});

document.getElementById("sendButton").addEventListener("click", function () {
    const user = "Temple Student";
    const message = document.getElementById("messageInput").value;

    connection.invoke("SendMessage", user, message)
        .catch(err => console.error(err.toString()));
});
