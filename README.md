# WinForms Clean Architecture Example

This is a sample Windows Forms application built with .NET 8 and Clean Architecture.

## Prerequisites

*   .NET 8 SDK
*   Visual Studio 2022 or a compatible IDE

## How to Run

1.  Open the `WinFormsCleanArch.sln` file in Visual Studio.
2.  Set the `Presentation.WinForms` project as the startup project.
3.  Press `F5` or click the "Start" button to build and run the application.

## Project Structure

The solution is divided into four projects:

*   **Domain:** Contains the entities and business logic.
*   **Application:** Contains the use cases and repository interfaces.
*   **Infrastructure:** Contains the implementation of the repositories and other external services.
*   **Presentation.WinForms:** Contains the user interface, including forms and user controls.
