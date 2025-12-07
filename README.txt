Print Queue Cleaner - Compilation & Usage Instructions
======================================================

COMPILATION ON WINDOWS
----------------------

Method 1: Using Visual Studio Developer Command Prompt (Recommended)
1. Open "Developer Command Prompt for VS" (or "x64 Native Tools Command Prompt")
2. Navigate to the directory containing PrintQueueCleaner.cs
3. Run: csc /out:PrintQueueCleaner.exe PrintQueueCleaner.cs
4. The executable will be created in the same directory

Method 2: Using .NET SDK Command Line
1. Open Command Prompt or PowerShell
2. Navigate to the directory containing PrintQueueCleaner.cs
3. Run: dotnet build PrintQueueCleaner.cs
   (Or use csc.exe directly if you have .NET Framework installed)

Method 3: Manual csc.exe path
If csc.exe is not in your PATH, you can find it at:
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe (64-bit)
C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe (32-bit)

Then run:
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /out:PrintQueueCleaner.exe PrintQueueCleaner.cs


CROSS-COMPILATION FROM LINUX (Optional)
----------------------------------------
If you want to compile from Linux, you can use Mono:

1. Install mono-complete: sudo apt-get install mono-complete
2. Compile: mcs -out:PrintQueueCleaner.exe PrintQueueCleaner.cs
3. Transfer the .exe to Windows

Note: The executable will still need to be run on Windows.


USAGE
-----
1. Right-click PrintQueueCleaner.exe
2. Select "Run as Administrator"
3. Follow the on-screen prompts

IMPORTANT: This program MUST be run with Administrator privileges!


WHAT IT DOES
------------
1. Stops the Print Spooler service (Spooler)
2. Terminates any printfilterpipelinesvc.exe processes
3. Deletes all files in C:\Windows\System32\spool\PRINTERS
4. Restarts the Print Spooler service


TROUBLESHOOTING
---------------
- "This program must be run as Administrator!" 
  → Right-click the .exe and select "Run as Administrator"

- Service timeout errors
  → The program waits 30 seconds for services to stop/start
  → If this fails, try running it again

- Access denied errors
  → Ensure you're running as Administrator
  → Check that no print jobs are actively processing
