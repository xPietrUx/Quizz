# 📝 WPF Quiz Application

Welcome to our WPF Quiz Application! This project is a desktop application for creating and solving quizzes, built with C# and the .NET Framework.

## ✨ Key Feature: MVVM Architecture

This project is a practical implementation of the **Model-View-ViewModel (MVVM)** design pattern. The primary goal was to demonstrate a clear separation of concerns between the user interface (View), the application logic (ViewModel), and the data (Model). This makes the application scalable, testable, and maintainable.

## 📂 Project Components

The application is split into two main parts:

### 🧑‍💻 Quiz Creation (`quiz_creation`)

This solution contains the application for creating quizzes. You can define questions, set answers, and save the quiz to a file.

-   **Author:** [Piotr](https://github.com/xPietrUx)

<div align="center">
<img src="./docs/images/creator.png" />
</div>

### 👩‍🎓 Quiz Solver (`quiz_solver`)

This solution contains the application for opening and solving the quizzes created with the Quiz Creation tool.

-   **Author:** [Martyna](https://github.com/mszandala)

<div align="center">
<img src="./docs/images/solver.png" />
</div>

## 🔐 A Note on Security

Please be aware that the encryption used in this project is for **demonstration purposes only**. It was implemented to test the functionality within the MVVM architecture and is **not secure** for production environments. For a real-world application, a more robust and secure encryption method should be used.
