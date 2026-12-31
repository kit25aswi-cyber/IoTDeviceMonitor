# IoT Device Monitor

## Project Overview

IoT Device Monitor is a C# console-based application developed to manage and monitor IoT devices such as routers, switches, and servers.

The application allows users to add, update, delete, search, sort, and monitor device information. It also supports JSON-based data storage and activity logging.

## Features

- Add and manage IoT devices.
- Prevent duplicate device IDs.
- Update device names, IP addresses, and statuses.
- Delete devices.
- Search devices by ID or name.
- Sort devices by ID and name.
- Monitor device statuses: Online, Offline, and Maintenance.
- Save and load device information using JSON.
- Generate device health reports.
- Record application activities using logging.
- Validate user input and IP addresses.

## Technologies Used

- C#
- .NET 10
- Visual Studio
- JSON
- xUnit for unit testing
- Git and GitHub

## Project Structure

```text
IoTDeviceMonitor/
│
├── IoTDeviceMonitor/
│   ├── Data/
│   ├── Interfaces/
│   ├── Models/
│   ├── Services/
│   ├── Utilities/
│   └── Program.cs
│
├── IoTDeviceMonitor.Tests/
│   └── DeviceServiceTests.cs
│
├── IoTDeviceMonitor.sln
└── README.md
```

## How to Run the Project

1. Clone the repository:

```bash
git clone https://github.com/kit25aswi-cyber/IoTDeviceMonitor.git
```

2. Open the solution file:

```text
IoTDeviceMonitor.sln
```

3. Build the project:

```bash
dotnet build
```

4. Run the application:

```bash
dotnet run --project IoTDeviceMonitor
```

## Running Unit Tests

Execute the following command:

```bash
dotnet test
```

## Data Storage

Device information is stored in JSON format using the `JsonDeviceRepository` class.

Application activities are recorded in a log file using the `LoggingService` class.

## Testing

The project includes automated unit tests using xUnit to verify device management, validation, searching, sorting, reporting, and JSON persistence functionality.

## Author

Developed as an IoT Device Monitor project using C# and .NET.
