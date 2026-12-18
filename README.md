# UniBookSwap: University Book Exchange and Sharing System

A C# Windows Forms application that allows university students to exchange or share books they no longer use with other students.

## About the Project

Many students own textbooks and other books they no longer need, while other students are looking for exactly those books. UniBookSwap connects them. Students can list their unused books, browse available books, and send exchange requests to other students.

The system has two user roles, **Student** and **Administrator**, each with different permissions.

## Features

### Student
- Register and log in to the system
- Add books to the system (create a book listing)
- View all available books
- Create exchange requests for books listed by other students
- Track the status of their own exchange requests

### Administrator
- Manage users (view, edit, remove)
- Manage book listings (review, edit, remove)
- Monitor exchange activity in the system

## Technologies Used

- **Language:** C#
- **Framework:** .NET, Windows Forms
- **Architecture:** Windows Forms UI project with a separate Class Library for the business/data classes
- **IDE:** Visual Studio

## Project Structure

```
UniBookSwap/
├── UniBookSwap.sln          # Visual Studio solution file
├── WinFormsProject/         # Windows Forms user interface
└── ClassLibrary/            # Class library containing the model classes
```

> Folder names may differ slightly. Update this section to match your actual project.

## Getting Started

1. Clone or download this repository.
2. Open the `.sln` file in Visual Studio.
3. Make sure the Windows Forms project references the Class Library project.
4. Build the solution (`Ctrl + Shift + B`).
5. Run the application (`F5`).

## Sustainable Development Goals

This project aims to contribute to the United Nations Sustainable Development Goals by giving unused books a second life:

- **SDG 4: Quality Education.** Makes educational resources more accessible to students.
- **SDG 12: Responsible Consumption and Production.** Encourages reuse and reduces waste.

## Author

Developed by [@ahmetberagultekin](https://github.com/ahmetberagultekin)

## License

This project was developed for educational purposes.
