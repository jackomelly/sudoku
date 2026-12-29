# Sudoku

A Windows desktop application (.NET 9 / WinForms) to play, load/save, and automatically solve 9×9 Sudoku puzzles, with a step-by-step "explain" mode that shows the reasoning behind each solved cell.

## Features

- **Manual play**: type digits directly into the 9×9 grid. Cells that were part of the originally loaded/typed puzzle are locked once solving starts; cells filled in by the solver are visually distinguished.
- **Load / Save**: puzzles can be loaded from and saved to a simple text file (a 9×9 grid with `.` for empty cells).
- **Solve (brute force)**: a straightforward trial-and-error backtracking solver — tries `1`-`9` in each empty cell in turn and backtracks when a dead end is reached.
- **Solve and explain**: a solver that mimics human solving techniques, applied in increasing order of difficulty, and records a human-readable comment for every move:
  - *naked single* — a cell that has only one possible candidate value.
  - *hidden single* — a value that can only go in one cell within a row, column, or 3×3 box.
  - *pair inspection* — a simple form of naked/hidden pair elimination between two cells.
  - *trial with backtracking* — used only when the simpler techniques get stuck.

  The list of steps can be browsed afterwards: selecting one shows the board exactly as it was at that point in the solution.
- **Clear solution / Clear board**, **Break** (cancel an ongoing solve), and a configurable board **font**.

Both solvers run on a background thread (`BackgroundWorker`), so the UI stays responsive and reports progress via a progress bar while solving.

## Code structure

| Path | Content |
|---|---|
| `Sudoku/Program.cs` | Application entry point (`Main`), WinForms initialization with High DPI support. |
| `Sudoku/Gui/Form1.cs` + `.Designer.cs` | Main window: menu (File / Tools), progress bar, step list, and wiring to the solvers via `BackgroundWorker`. |
| `Sudoku/Gui/CtBoardGrid.cs` + `.Designer.cs` | User control that draws the 9×9 board (based on `DataGridView`), including coordinate headers, cell styling (locked/solution/default) and input validation (digits `1`-`9` only). |
| `Sudoku/Logic/Tools.cs` | Core data types and the `Board` / `Solver` base classes: `Square`, `SquareValued`, empty/filled square tracking, solving loop, progress and history. |
| `Sudoku/Logic/Definitions.cs` | Sudoku rule checks (`TableIsLegal`, row/column/box legality) and the `Square3x3` helper that maps the nine 3×3 boxes. |
| `Sudoku/Logic/BruteForce.cs` | `BruteForceSolver` — plain backtracking solver. |
| `Sudoku/Logic/Elementar.cs` | `ElementarSolver` — human-style step-by-step solver with commentary (naked single, hidden single, pair inspection, guided trial and backtrack). |
| `Sudoku/Logic/Repository.cs` | Load/save of a puzzle to/from a plain text file. |

The solving logic under `Sudoku/Logic` has no dependency on WinForms and can be used or tested independently of the UI.

## Requirements

- .NET 9 SDK (or later) with the Windows Desktop workload.
- Windows (the project targets `net9.0-windows` and uses Windows Forms).

## Build and run

```powershell
dotnet build Sudoku.sln -c Release
dotnet run --project Sudoku\Sudoku.csproj
```

or open `Sudoku.sln` in Visual Studio and run the `Sudoku` project.
