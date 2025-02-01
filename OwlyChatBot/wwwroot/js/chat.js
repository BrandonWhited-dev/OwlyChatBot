//Sets up a connection with SignalR
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .build();

connection.start().catch(err => console.error(err.toString()));

//Puts recieved message in visual chat area
connection.on("ReceiveMessage", (user, message) => {
    const li = document.createElement("li");
    li.innerHTML = `<strong>${user}:</strong> ${message}`;
    document.getElementById("messagesList").appendChild(li);
});

//Sends the message typed in the message box
document.getElementById("sendButton").addEventListener("click", function () {
    const user = "Temple Student";
    const message = document.getElementById("messageInput").value;

    connection.invoke("SendMessage", user, message)
        .catch(err => console.error(err.toString()));

    document.getElementById("messageInput").value = ''; // Clear input after sending
});

