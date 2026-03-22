using System;
using System.Threading;
using System.Diagnostics;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.NetworkInformation;
using System.Reflection.Metadata;
using System.Xml.Linq;
using System.Diagnostics.Metrics;

namespace IDE
{
    // Line numbers
    // Tab / indent support
    // Monospace font
    // Syntax coloring(basic)
    // get input
    // Before runtime Shows errors
    // Colored output
    // New file
    // Open file
    // Save / Save As
    // Detect file extension
    // Choose language (Python, C#, Lua, JS, etc.)
    // Map language → runner
    // Parse error output
    // Highlight line number
    // Jump to error line
    // Stop infinite loops
    // Kill runaway scripts
    // Press Enter → keep indent
    // Tab / Shift+Tab support
    // Folder-based project
    // Run inside project root
    // Detect config files
    // Quick open list
    // Restore last session

    public partial class Form1 : Form
    {
        string tempPath = "";
        string currFile = "";
        Lan lan = Lan.CS;

        // Ruby - not sure if work
        // Lua - not sure if work
        // PHP -  not sure if work
        // Perl -- perl script.pl
        // R -- Rscript script.R
        // Groovy -- groovy script.groovy
        // Julia -- julia script.jl

        // Java -- javac Main.java \n java Main
        // Kotlin -- kotlinc Main.kt -include-runtime -d app.jar \n java -jar app.jar
        // CSX -- dotnet script main.csx
        // TypeScript -- ts-node script.ts
        // Tcl -- tclsh script.tcl
        // Scheme -- racket script.rkt
        // Lisp -- sbcl --script script.lisp
        // Ocaml -- ocaml script.ml
        // Awk -- awk -f script.awk
        // Nim -- nim r script.nim
        // Dart -- dart run script.dart
        // Scala -- scala script.scala
        // Elixir -- elixir script.exs
        // Crystall -- crystal run script.cr
        // Brain fuck -- bf script.bf
        // Pascal -- fpc script.pas \n script.exe
        // Basic -- fbc script.bas


        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
            OutputText.ReadOnly = true;

            tempPath = Path.Combine(Path.GetTempPath(), "IDE_Run");
            Directory.CreateDirectory(tempPath);
            switch (lan)
            {
                case Lan.CS:
                    CodeBox.Text = "using System;\r\n\r\nnamespace HelloWorld {\r\n  class Program {\r\n    static void Main(string[] args) {\r\n      Console.WriteLine(\"Hello From C#!\");    \r\n    }\r\n  }\r\n}";
                    MakeCode("Program.cs");
                    currFile = "Program.cs";
                    break;
                case Lan.PY:
                    CodeBox.Text = "\r\n      print(\"Hello From Python!\")";
                    MakeCode("main.py");
                    currFile = "main.py";
                    break;
                case Lan.LUA:
                    CodeBox.Text = "\r\n      print(\"Hello From Lua!\")";
                    MakeCode("script.lua");
                    currFile = "script.lua";
                    break;
                case Lan.JS:
                    CodeBox.Text = "\r\n      console.log(\"Hello From Java Script!\")";
                    MakeCode("index.js");
                    currFile = "index.js";
                    break;
                case Lan.RB:
                    CodeBox.Text = "\r\n      puts  \"Hello From Ruby!\"";
                    MakeCode("script.rb");
                    currFile = "script.rb";
                    break;
                case Lan.PS:
                    CodeBox.Text = "\r\n      Write-Host 'Hello From PowerShell!'";
                    MakeCode("script.ps1");
                    currFile = "script.ps1";
                    break;
                case Lan.BAT:
                    CodeBox.Text = "\r\n      @echo off\r\necho Hello From Batch!";
                    MakeCode("script.bat");
                    currFile = "script.bat";
                    break;
                case Lan.PHP:
                    CodeBox.Text = "\r\n      <?php\r\necho 'Hello World!';\r\n?>\r\n";
                    MakeCode("script.php");
                    currFile = "script.php";
                    break;
            }

            if (lan == Lan.CS)
            {
                string csprojContent = @"
                <Project Sdk=""Microsoft.NET.Sdk"">
                  <PropertyGroup>
                    <OutputType>Exe</OutputType>
                    <TargetFramework>net8.0-windows</TargetFramework>
                  </PropertyGroup>
                </Project>";
                File.WriteAllText(Path.Combine(tempPath, "TempProject.csproj"), csprojContent);
            }
            
            string[] s = Directory.GetFiles(tempPath);
            foreach (string fullFile in s)
            {
                string[] file = fullFile.Split('\\');
                FolderList.Items.Add(file[file.Length - 1]);
            }
        }

        private void DebugWithoutDebuggingBttn_Click(object sender, EventArgs e)
        {
            switch (lan)
            {
                case Lan.CS:
                    RunCode("dotnet", "run", "Program.cs", "TempProject.csproj");
                    break;
                case Lan.PY:
                    RunCode("python", "run", "main.py");
                    break;
                case Lan.LUA:
                    RunCode("lua", "run", "script.lua");
                    break;
                case Lan.JS:
                    RunCode("node", "run", "index.js");
                    break;
                case Lan.RB:
                    RunCode("ruby", "run", "script.rb");
                    break;
                case Lan.PS:
                    RunCode("powershell", "run", "script.ps1");
                    break;
                case Lan.BAT:
                    RunCode("cmd.exe", "run", "script.bat");
                    break;
                case Lan.PHP:
                    RunCode("php", "run", "script.php");
                    break;
            }
        }

        void MakeCode(string _tempPathScript)
        {
            File.WriteAllText(Path.Combine(tempPath, _tempPathScript), CodeBox.Text);
        }

        void RunCode(string _lan, string _command, string _tempPathScript, string _tempPathPro = null)
        {
            File.WriteAllText(Path.Combine(tempPath, _tempPathScript), CodeBox.Text);

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = _lan,
                Arguments = (_lan == "dotnet") ? _command :
                    (_lan == "powershell" || _lan == "pwsh" || _lan == "powershell.exe") ? $"-File \"{Path.Combine(tempPath, _tempPathScript)}\"" :
                    (_lan == "cmd.exe") ? $"/c \"{Path.Combine(tempPath, _tempPathScript)}\"" :
                    $"\"{Path.Combine(tempPath, _tempPathScript)}\"",
                WorkingDirectory = tempPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            Process p = Process.Start(psi);
            string output = p.StandardOutput.ReadToEnd();
            AddTextToConsole(output, (output.Contains("): error")) ? AlertLvl.ERROR : AlertLvl.NONE);
            AddTextToConsole(p.StandardError.ReadToEnd(), AlertLvl.ERROR);
        }

        public void AddTextToConsole(string _text, AlertLvl _lvl)
        {
            Color color = (_lvl == AlertLvl.ERROR)? Color.Red : (_lvl == AlertLvl.WARING) ? Color.Yellow : (_lvl == AlertLvl.COMMAND) ? Color.Blue : Color.Lime;

            OutputText.SelectionStart = OutputText.TextLength;
            OutputText.SelectionLength = 0;
            OutputText.SelectionColor = color;
            OutputText.AppendText(_text);
            OutputText.SelectionColor = OutputText.ForeColor;
        }

        private void FolderList_SelectedIndexChanged(object sender, EventArgs e)
        {
            File.WriteAllLines($"{tempPath}\\{currFile}", CodeBox.Text.Split('\n'));
            CodeBox.Text = File.ReadAllText($"{tempPath}\\{FolderList.Text}");
            currFile = FolderList.Text;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Directory.Delete(tempPath, true );
            // Your exit logic here
            MessageBox.Show("The form is closing!");

            // Optional: cancel closing
            // e.Cancel = true;
        }
    }
}
