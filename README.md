# GWF Score Capture

A lightweight Windows system tray app that automatically captures end-of-round leaderboard scores from Golf With Friends. Stay on the results screen, right-click the tray icon, and hit **Capture Scores** — the app screenshots your screen, sends it to an AI vision model, and saves every player's name and stroke count to a timestamped CSV file. No more manual score entry.

<img width="352" height="152" alt="image" src="https://github.com/user-attachments/assets/ca2cd9a7-041e-44a6-8081-e86fed8b6f9e" />

## Features

- One-click score capture from the system tray
- Supports both **Anthropic (Claude)** and **OpenAI (GPT-4o)** as the vision backend
- Saves each round to its own CSV file named by date and time
- API key and provider configured in-app — no config file editing required

## Requirements

- Windows 10/11
- [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)
- An API key from [Anthropic](https://console.anthropic.com/) or [OpenAI](https://platform.openai.com/)

## Setup

1. Clone or download the repository
2. Build and run:
   ```
   dotnet run
   ```
3. Right-click the tray icon and choose **Settings…**
4. Select your preferred provider, enter your API key, and click **Save**

## Usage

1. Finish a round of Golf With Friends and stay on the leaderboard screen
2. Right-click the golf ball tray icon
3. Click **Capture Scores**
4. A notification confirms how many players were saved

Scores are written to timestamped CSV files (e.g. `2026-03-28_14-22-05.csv`) in the same folder as the executable:

```
Name,Score
Player1,24
Player2,31
```

## Tech Stack

| Concern | Details |
|---|---|
| Language | C# / .NET 8 |
| UI | WinForms (system tray) |
| Screenshot | `System.Drawing` |
| AI Vision | Anthropic Claude API or OpenAI API |
| HTTP | `System.Net.Http.HttpClient` |
| Output | CSV via `System.IO.StreamWriter` |
