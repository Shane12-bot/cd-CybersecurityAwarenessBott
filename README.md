# Cybersecurity Awareness Bot

## Overview

The Cybersecurity Awareness Bot is a C# application designed to help South African citizens learn about online safety and common cybersecurity threats.

The application uses a Windows Forms graphical user interface (GUI) to provide interactive cybersecurity education, practical tips, quizzes, task management and chatbot conversations.

## Features

### Part 1 – Basic Chatbot
- Welcome message with ASCII art.
- Audio greeting using a WAV file.
- Randomised cybersecurity tips.
- Password safety, phishing, scams, privacy and safe browsing topics.
- Follow-up responses, including "Tell me more" and "Give me another tip".
- Input validation and error handling.

### Part 2 – GUI and Intelligent Responses
- Windows Forms graphical user interface.
- Conversation memory for the user's name and favourite topic.
- Sentiment detection for worried, curious and frustrated messages.
- Keyword recognition and dynamic responses.
- Clear/reset conversation functionality.

### Part 3 – Advanced Features
- MySQL database integration.
- Task and reminder management.
- Ability to add, complete and delete tasks.
- Cybersecurity quiz containing multiple questions.
- Quiz scoring and answer feedback.
- Activity logging with timestamps.
- Conversation history management.
- Search and review of recorded activities.

## Technologies Used

- C#
- .NET 8
- Windows Forms
- MySQL Server 8.0
- MySqlConnector
- Visual Studio
- Git and GitHub
- GitHub Actions

## Getting Started

### Requirements

- Windows operating system.
- .NET 8 SDK.
- Visual Studio with the .NET desktop development workload.
- MySQL Server 8.0.

### Installation

1. Clone or download this repository.
2. Open the solution in Visual Studio.
3. Restore the required NuGet packages.
4. Configure the MySQL database connection.
5. Ensure the required database and tables are created.
6. Set `CybersecurityAwarenessBot.GUI` as the startup project.
7. Build the solution.
8. Run the application using **Ctrl + F5**.

## Example Messages

- `Tell me about passwords`
- `How can I recognise phishing?`
- `I'm interested in privacy`
- `My name is Alex`
- `What is my name?`
- `Give me another tip`
- `I'm worried about scams`

## Automated Build

The repository includes a GitHub Actions workflow at `.github/workflows/ci.yml` to automate builds when changes are pushed or pull requests are opened.

## Audio

The application uses `Audio/welcome.wav` for its welcome greeting. Ensure the WAV file is included in the repository and copied to the GUI application's output directory.

## Presentation

**Video presentation:**  
https://youtu.be/I7N1AXfFDPQ

## Author

Shane Ratshibvumo  
Student Number: ST10442635
