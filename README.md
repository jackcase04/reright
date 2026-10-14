# ReRight (Controlled Unclassified Information Automatic Formatting Tool)

## Prerequisites

It goes without saying, but you need to be working on Windows for this project, and have Microsoft Office applications (Word, Powerpoint, etc)

1. Install .NET SDK if have not already
    - This is for `dotnet` CLI
    - Check if you already have it by running `dotnet --version`
    - https://dotnet.microsoft.com/download

2. Install .NET 4.8 SDK specifically
    - Download the Developer Pack from here:
    - https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48

## Project structure

- `src/ReRight.Core` - CUI formatting logic
- `src/ReRight.UI` - WinForms logic

## Running the application locally

Run `dotnet restore` to download the dependencies of the project

`dotnet build` to build

`dotnet run --project src/ReRight.UI` from root to run
