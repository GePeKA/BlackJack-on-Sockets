# Multiplayer Blackjack - .NET WPF & Socket Server

A feature-rich, multiplayer Blackjack (21) game built on the .NET platform.

## 🚀 Tech Stack

* **Platform:** .NET
* **Client:** WPF (Windows Presentation Foundation)
* **Networking:** Asynchronous TCP Sockets
* **Protocol:** Custom binary protocol over TCP

## ✨ Features

*   Real-time multiplayer Blackjack.
*   Elegant and responsive WPF client interface.
*   Custom, lightweight protocol for efficient network communication.
*   Asynchronous server handling multiple concurrent game sessions.

## 🏗️ Architecture

The solution is split into two main components:

1.  **Game Server:** A console application that manages game logic, player sessions, and communication via raw sockets.
2.  **Game Client:** A WPF application providing the user interface and communicating with the server using the custom protocol.