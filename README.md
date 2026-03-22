# QR'S IDE
 
A lightweight multi-language desktop IDE built in C# and WinForms — created in one day.
 
---
 
## What is it?
 
A desktop code editor that writes your code to a temp file, runs it through the real language runtime on your machine, and captures the output — all inside a clean WinForms interface.
 
Not a toy — it spawns real compilers and interpreters via `System.Diagnostics.Process`, captures stdout and stderr separately, and color codes output by severity.
 
---
 
## Supported Languages
 
| Language | Runtime | Command |
|----------|---------|---------|
| C# | dotnet | `dotnet run` |
| Python | python | `python script.py` |
| Lua | lua | `lua script.lua` |
| JavaScript | node | `node index.js` |
| Ruby | ruby | `ruby script.rb` |
| PowerShell | powershell | `-File script.ps1` |
| Batch | cmd.exe | `/c script.bat` |
| PHP | php | `php script.php` |
 
---
 
## How it works
 
```
User writes code in editor
          │
          ▼
Code saved to temp file on disk
          │
          ▼
ProcessStartInfo built for selected language
          │
          ▼
Real runtime spawned as child process
          │
          ▼
stdout and stderr captured separately
          │
          ▼
Output displayed with color coding
          │
          ▼
Temp files cleaned up on close
```
 
---
 
## Output Color Coding
 
| Color | Meaning |
|-------|---------|
| 🟢 Green | Normal output |
| 🔴 Red | Errors and exceptions |
| 🟡 Yellow | Warnings |
| 🔵 Blue | Commands |
 
Error detection parses compiler output for patterns like `): error` to automatically color C# compiler errors red.
 
---
 
## Features
 
- **Real compiler integration** — not simulated, spawns actual runtimes
- **Separate stdout / stderr** — errors and output handled independently
- **Color coded output** — errors red, warnings yellow, normal output green
- **File browser** — switch between files in the project
- **Boilerplate per language** — hello world loaded automatically on language switch
- **C# project support** — generates a real `.csproj` for dotnet compilation
- **Temp folder management** — creates and cleans up temp files automatically
- **Multi-file support** — save and switch between files in the project panel
 
---
 
## Tech Stack
 
- **Language:** C#
- **Framework:** WinForms / .NET
- **Key API:** System.Diagnostics.Process
- **IDE:** Visual Studio
 
---
 
## Project Structure
 
```
Form1.cs            Main IDE window — editor, runner, output
AlertLvl.cs         Enum for output severity (NONE, COMMAND, WARNING, ERROR)
Lan.cs              Enum for supported languages
Program.cs          Entry point
```
 
---
 
## Requirements
 
To run code in each language you need the runtime installed on your machine:
 
| Language | Required |
|----------|---------|
| C# | .NET SDK |
| Python | Python 3.x |
| Lua | Lua interpreter |
| JavaScript | Node.js |
| Ruby | Ruby |
| PowerShell | Built into Windows |
| Batch | Built into Windows |
| PHP | PHP |
 
---
 
## Usage
 
1. Open the project in Visual Studio
2. Build and run
3. Select your language from the dropdown
4. Write your code
5. Click **Run**
6. See output in the panel below
 
---
 
## Project Status
 
| Feature | Status |
|---------|--------|
| Multi-language execution | ✅ Working |
| stdout / stderr capture | ✅ Working |
| Color coded output | ✅ Working |
| File browser | ✅ Working |
| C# project generation | ✅ Working |
| Temp folder cleanup | ✅ Working |
| Boilerplate per language | ✅ Working |
| Async execution | 📋 Planned |
| Syntax highlighting | 📋 Planned |
| Process kill button | 📋 Planned |
| Line numbers | 📋 Planned |
| Auto indent | 📋 Planned |
| More languages | 📋 Planned |
 
---
 
## Planned Languages
 
From the roadmap comments in the source:
 
- Java, Kotlin, Dart, Scala
- TypeScript (ts-node)
- Perl, R, Julia, Nim
- Elixir, OCaml, Haskell
- Pascal, Basic
- Brainfuck
 
---
 
## What I Learned
 
- How IDEs actually execute code under the hood
- Using `System.Diagnostics.Process` to spawn child processes
- Redirecting and reading stdout and stderr streams
- Parsing compiler error output to detect severity
- Managing temp files and directories safely
- Building a multi-component WinForms application
 
---
 
## Related Projects
 
- [Browser Compiler](https://github.com/Darklord1234938/Online-compiler) — Browser version of the same concept using WebAssembly runtimes
- [QiByte](https://github.com/Darklord1234938/QiByte) — Custom VM that could be integrated as a future language target
 
---
 
## Author
 
**Quidon Roethof** — Software Developer, Netherlands
 
*Built in one day to understand how IDEs actually work under the hood — turns out it's just process spawning and stream capture.*