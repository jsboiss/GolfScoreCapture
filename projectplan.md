# Golf Tracker — Project Plan

## Goal
A lightweight Windows system tray app that captures Golf With Friends leaderboard scores at the end of a round and saves them to a CSV file, eliminating manual score entry.

## User Flow
1. Finish a round — stay on the leaderboard screen
2. Right-click the tray icon → **Capture Scores**
3. App screenshots the screen, sends it to Claude, extracts names + totals
4. Scores are appended to `scores.csv` with a timestamp

## Tech Stack

| Concern | Choice |
|---|---|
| Language | C# |
| Framework | .NET 8 |
| Project type | WinForms (for tray icon support) |
| Screenshot | `System.Drawing.Graphics` / `Screen` |
| AI vision | Anthropic API (Claude) via `HttpClient` |
| JSON parsing | `System.Text.Json` (built-in) |
| Output | CSV via `System.IO.StreamWriter` |
| Package manager | NuGet |

## Project Structure

```
GolfTracker/
├── GolfTracker.csproj
├── Program.cs              # Entry point, tray icon setup
├── ScreenCapture.cs        # Screenshot logic
├── AnthropicClient.cs      # API call + response parsing
├── ScoreWriter.cs          # CSV append logic
├── appsettings.json        # API key storage
└── README.md
```

## Out of Scope (for now)
- A GUI dashboard for viewing history
- Auto-detection of the leaderboard (no manual trigger needed)
- Support for platforms other than Windows
