// Sets up a connection with SignalR
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .build();

connection.start().catch(err => console.error(err.toString()));

// Puts received message in the visual chat area
connection.on("ReceiveMessage", (user, message) => {
    const li = document.createElement("li");

    if (user === "Temple Student") {
        li.style.listStyleType = "none";
        li.className = "StudentMessage";
        li.innerHTML = `
         <img src="/images/temple.png" alt="temple" style="width:20px; height:20px; vertical-align:middle; margin-right:5px;">

          <strong>${user}:</strong> ${message}`;
    } else {
        // Remove bullet point and add the Owly icon for other users
        li.style.listStyleType = "none";
        li.className = "BotMessage";
        li.innerHTML = `
            <img src="/images/owly.png" alt="Owly Icon" style="width:20px; height:20px; vertical-align:middle; margin-right:5px;">
            <strong>${user}:</strong> ${message}
        `;
    }

    document.getElementById("messagesList").appendChild(li);
});

// Sends the message typed in the message box
document.getElementById("sendButton").addEventListener("click", function () {
    const user = "Temple Student";
    const message = document.getElementById("messageInput").value;

    connection.invoke("SendMessage", user, message)
        .catch(err => console.error(err.toString()));

    document.getElementById("messageInput").value = ''; // Clear input after sending
});