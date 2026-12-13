# Learn C# on a Mac

Work through **Weeks 1–7** in order. You can do the console exercises on macOS, including Week 6’s classes and tests. Skip the optional Canvas exercises in Week 6. The original Week 8 project requires Windows Forms.

[Download the PDF study guide](CSharp%20on%20Mac%20-%20Start%20Here.pdf)

## Get started

1. Install a supported **.NET SDK** for your version of macOS. Pick **Arm64** for Apple silicon or **x64** for Intel. Run `dotnet --info` in Terminal to check the installation. [Microsoft’s setup guide](https://learn.microsoft.com/en-us/dotnet/core/install/macos)
2. Use **VS Code** to edit C#. The C# Dev Kit extension adds project and debugging tools. [C# in VS Code](https://code.visualstudio.com/docs/csharp/get-started)
3. Download the materials using **Code → Download ZIP** above, then open worksheets and the reference in Word or Pages and slides in PowerPoint or Keynote. [Apple’s Office file guide](https://support.apple.com/en-gb/105050)

In Terminal, set up a project for Week 1’s first exercise.

```sh
mkdir -p ~/CSharpPractice
cd ~/CSharpPractice
dotnet new console -o Week01-Greeting
cd Week01-Greeting
dotnet run
```

You should see `Hello, World!`. Open the project folder in VS Code, replace `Program.cs` with the greeting below, then run `dotnet run` again.

```csharp
Console.Write("What is your name? ");
string? name = Console.ReadLine();
Console.WriteLine($"Hi {name}!");
```

Use a new console project for each exercise you want to keep. Check the [Programming Reference](00%20Reference/Programming%20Reference.docx) when you get stuck on syntax.

## Study order

Read the slides where provided, then try the worksheet’s warm-ups and essential tasks.

| Week | Materials | What to do |
| --- | --- | --- |
| 01 | [Console I/O, variables and classes](01%20Console%20I-O%2C%20Variables%20and%20Classes) | Start with a greeting and number exercises, then create a `Person` class. |
| 02 | [Operators and selection](02%20Operators%20and%20Selection) | Practise arithmetic, `if` and `switch`. Use dummy credentials for the login comparison exercise. |
| 03 | [Functions, return values and parameters](03%20Functions%2C%20Return%20and%20Parameters) | Start with `ReadInt`, then pass in a prompt and return the typed number. |
| 04 | [For and while](04%20For%20and%20While) | Practise both kinds of loop. The worksheet deadline is from the original course. |
| 05 | [Collections and foreach](05%20Collections%20and%20foreach) | Collect values in a `List<T>` and process them with `foreach`. |
| 06 | [Class member functions and testing](06%20Class%20Member%20Functions%20and%20Testing) | Do the classes and `Debug.Assert` checks in a console project. Skip the `Canvas.cs` drawing sequence and resume at **Tougher Tasks**. Its image-export setup uses Windows-specific `System.Drawing.Common`. [Microsoft’s compatibility note](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/7.0/system-drawing) |
| 07 | [File I/O](07%20File%20IO) | Run from your project folder and use relative filenames such as `numbers.txt`. Use `Path.Combine` for subfolders and disposable sample files for tasks that overwrite files. |
| 08 | [GUIs and events](08%20GUIs%20-%20Windows%20Forms) | Read about buttons, labels, text boxes and events. The WinForms solution targets .NET Framework 4.7.2 and requires Windows. On a Mac, try the greeting with an HTML input, a button and a JavaScript click handler. [Microsoft’s Windows Forms overview](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/) |

## Using the original solutions

Look in each week’s **Solutions** subfolder where provided. The six supplied `Solutions.cs` files had compilation errors when tested as whole files in fresh .NET console projects on Windows. Use an individual exercise block and bring over only the classes or helper methods it needs. In Week 7’s chat example, the class is named `T4` but the constructor and startup call are named `T3`. Make the names agree if you try that example.

## A first cybersecurity project

After Week 7, write a C# console program that reads a made-up login log and counts failed attempts per account. Use conditions, collections, tests and file reading. Try an empty line, a missing field and a log with zero failures.
