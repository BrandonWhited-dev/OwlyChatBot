const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .build();

// Start the connection
connection.start().catch(err => console.error(err.toString()));

// Receive messages
connection.on("ReceiveMessage", (user, message) => {
    const li = document.createElement("li");
    li.textContent = `${user}: ${message}`;
    document.getElementById("messagesList").appendChild(li);
});

// Send message function
document.getElementById("sendButton").addEventListener("click", function () {
    const user = document.getElementById("userInput").value;
    const message = document.getElementById("messageInput").value;
    
    connection.invoke("SendMessage", user, message).catch(err => console.error(err.toString()));
});
