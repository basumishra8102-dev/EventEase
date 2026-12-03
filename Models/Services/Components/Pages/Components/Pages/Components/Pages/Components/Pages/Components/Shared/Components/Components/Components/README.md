
# EventEase - Event Management Application

EventEase is a Blazor-based event management application developed using C# and .NET.

## Project Overview

EventEase helps users explore events, register for events, and manage attendee attendance through a simple and responsive interface.

## Features

- Display available events using reusable Event Cards.
- View event details, dates, locations, and available seats.
- Edit event names using interactive data binding.
- Register attendees for events.
- Validate registration forms using Data Annotations.
- Prevent duplicate registrations.
- Track attendee attendance.
- Mark attendees as Present or Absent.
- Display registration and attendance statistics.
- Navigate between pages using Blazor routing.
- Display a custom 404 page for invalid routes.
- Manage user session state.

## Technologies Used

- C#
- .NET 8
- Blazor Server
- Razor Components
- HTML
- Bootstrap 5

## Project Structure

```text
EventEase/
│
├── Components/
│   ├── App.razor
│   ├── Routes.razor
│   ├── _Imports.razor
│   ├── Layout/
│   ├── Pages/
│   │   ├── Home.razor
│   │   ├── Events.razor
│   │   ├── Registration.razor
│   │   └── Attendance.razor
│   └── Shared/
│       └── EventCard.razor
│
├── Models/
│   ├── Event.cs
│   └── Attendee.cs
│
├── Services/
│   └── EventService.cs
│
├── Program.cs
└── EventEase.csproj
```

## Getting Started

1. Install the .NET 8 SDK.
2. Clone this repository.
3. Open the project folder in Visual Studio or VS Code.
4. Open a terminal in the project folder.
5. Run:

```bash
dotnet restore
dotnet run
```

6. Open the local URL shown in the terminal.

## Learning Outcomes

This project demonstrates Blazor components, routing, data binding, form validation, dependency injection, session state, and event management.

## Author

Developed as part of the Blazor for Front-End Development course.
