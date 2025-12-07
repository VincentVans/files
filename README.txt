Print Queue Cleaner - Compilation & Usage Instructions
======================================================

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
