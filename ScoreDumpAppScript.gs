// Golf Tracker — Score Dump Web App
// ==========================================================
// HOW TO SET UP:
// 1. In your Google Sheet, go to Extensions > Apps Script
// 2. Paste this entire file into the editor, replacing any existing code
// 3. Click Deploy > New deployment
//    - Type: Web app
//    - Execute as: Me
//    - Who has access: Anyone  (the URL itself acts as the secret)
// 4. Click Deploy, copy the Web App URL
// 5. Paste the URL into Golf Tracker > Set API Key… > Sheets Webhook URL
// ==========================================================

var DUMP_SHEET_NAME = "ScoreDump";
var MAIN_SHEET_NAME = "Season 10"; // <-- Update this each season

// Column order in row 6 of the main sheet (zero-indexed from col B)
// Edit this map so the left side matches what the AI returns from the game,
// and the right side matches the nickname header in row 6 of the main sheet.
var NAME_MAP = {
  "Buzz": "Buzz",
  "Ryano": "Ryano",
  "T-bone": "T-bone",
  "Curtis": "Curtis",
  "Connor": "Connor",
  "Josh": "Josh",
  "Cody": "Cody",
  "Quin": "Quin",
  "Philip": "Philip"
  // Add more mappings here if in-game names differ, e.g.:
  // "BuzzLightyear_Steam": "Buzz"
};

// ── Webhook receiver ──────────────────────────────────────
// Called by the Golf Tracker app when scores are captured.
// Appends one row per player to the ScoreDump sheet.
function doPost(e) {
  try {
    var data = JSON.parse(e.postData.contents);
    var ss = SpreadsheetApp.getActiveSpreadsheet();
    var dump = ss.getSheetByName(DUMP_SHEET_NAME);

    if (!dump) {
      dump = ss.insertSheet(DUMP_SHEET_NAME);
      dump.appendRow(["Timestamp", "Player", "Score"]);
      dump.setFrozenRows(1);
    }

    var timestamp = data.timestamp;
    data.scores.forEach(function (entry) {
      dump.appendRow([timestamp, entry.name, entry.score]);
    });

    return ContentService
      .createTextOutput(JSON.stringify({ status: "ok", rows: data.scores.length }))
      .setMimeType(ContentService.MimeType.JSON);

  } catch (err) {
    return ContentService
      .createTextOutput(JSON.stringify({ status: "error", message: err.message }))
      .setMimeType(ContentService.MimeType.JSON);
  }
}

// ── Apply Scores button ───────────────────────────────────
// Wire this function to your "Apply Scores" button (or create a new one).
// It reads the ScoreDump sheet, writes scores into the correct cells on the
// main sheet, then clears the dump rows (keeps the header).
function applyScoresFromDump() {
  var ss = SpreadsheetApp.getActiveSpreadsheet();
  var dump = ss.getSheetByName(DUMP_SHEET_NAME);
  var main = ss.getSheetByName(MAIN_SHEET_NAME);

  if (!dump || dump.getLastRow() <= 1) {
    SpreadsheetApp.getUi().alert("ScoreDump is empty — nothing to apply.");
    return;
  }

  // Read player headers from row 6 (columns B onward)
  var headerRow = 6;
  var lastCol = main.getLastColumn();
  var headers = main.getRange(headerRow, 2, 1, lastCol - 1).getValues()[0];

  // Day label → row number map (rows 7–11)
  var dayRows = { Monday: 7, Tuesday: 8, Wednesday: 9, Thursday: 10, Friday: 11 };
  var today = ["Sunday","Monday","Tuesday","Wednesday","Thursday","Friday","Saturday"][new Date().getDay()];
  var targetRow = dayRows[today];

  if (!targetRow) {
    SpreadsheetApp.getUi().alert("Today is " + today + " — no score row mapped. Edit dayRows in the script if needed.");
    return;
  }

  // Read dump rows (skip header)
  var dumpData = dump.getRange(2, 1, dump.getLastRow() - 1, 3).getValues();
  var applied = 0;
  var skipped = [];

  dumpData.forEach(function (row) {
    var gameName = row[1].toString().trim();
    var score = row[2];
    var sheetName = NAME_MAP[gameName] || gameName;
    var colIndex = headers.indexOf(sheetName);

    if (colIndex === -1) {
      skipped.push(gameName);
      return;
    }

    // +2 because headers start at col B (index 2) and indexOf is 0-based
    main.getRange(targetRow, colIndex + 2).setValue(score);
    applied++;
  });

  // Clear dump data (keep header row)
  if (dump.getLastRow() > 1) {
    dump.getRange(2, 1, dump.getLastRow() - 1, dump.getLastColumn()).clearContent();
  }

  var msg = "Applied " + applied + " score(s) to " + today + " row.";
  if (skipped.length > 0) msg += "\nSkipped (no column match): " + skipped.join(", ");
  SpreadsheetApp.getUi().alert(msg);
}
