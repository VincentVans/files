using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.ServiceProcess;
using System.Threading;

namespace PrintQueueCleaner
{
    class Program
    {
        static int Main(string[] args)
        {
            Console.WriteLine("Print Queue Cleaner");
            Console.WriteLine("===================\n");

            // Check for admin privileges
            if (!IsAdministrator())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: This program must be run as Administrator!");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return 1;
            }

            try
            {
                // Step 1: Stop Print Spooler service
                Console.WriteLine("Stopping Print Spooler service...");
                StopService("Spooler");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Print Spooler stopped");
                Console.ResetColor();

                // Step 2: Kill printfilterpipelinesvc.exe if running
                Console.WriteLine("\nKilling printfilterpipelinesvc.exe processes...");
                KillProcess("printfilterpipelinesvc");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Process terminated");
                Console.ResetColor();

                // Step 3: Delete files in spool directory
                string spoolPath = @"C:\Windows\System32\spool\PRINTERS";
                Console.WriteLine($"\nClearing spool directory: {spoolPath}");
                DeleteSpoolFiles(spoolPath);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Spool directory cleared");
                Console.ResetColor();

                // Step 4: Restart Print Spooler service
                Console.WriteLine("\nRestarting Print Spooler service...");
                StartService("Spooler");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Print Spooler restarted");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n===================");
                Console.WriteLine("SUCCESS! Print queue cleared.");
                Console.WriteLine("===================");
                Console.ResetColor();

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return 0;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nERROR: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return 1;
            }
        }

        static bool IsAdministrator()
        {
            WindowsIdentity identity = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        static void StopService(string serviceName)
        {
            using (ServiceController service = new ServiceController(serviceName))
            {
                if (service.Status == ServiceControllerStatus.Running)
                {
                    service.Stop();
                    service.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30));
                }
            }
        }

        static void StartService(string serviceName)
        {
            using (ServiceController service = new ServiceController(serviceName))
            {
                if (service.Status == ServiceControllerStatus.Stopped)
                {
                    service.Start();
                    service.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30));
                }
            }
        }

        static void KillProcess(string processName)
        {
            var processes = Process.GetProcessesByName(processName);
            foreach (var process in processes)
            {
                try
                {
                    process.Kill();
                    process.WaitForExit(5000);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  Warning: Could not kill {processName}: {ex.Message}");
                }
            }
            
            if (processes.Length == 0)
            {
                Console.WriteLine($"  No {processName}.exe processes found");
            }
        }

        static void DeleteSpoolFiles(string path)
        {
            if (!Directory.Exists(path))
            {
                Console.WriteLine($"  Warning: Directory does not exist: {path}");
                return;
            }

            var files = Directory.GetFiles(path);
            int deletedCount = 0;

            foreach (var file in files)
            {
                try
                {
                    File.Delete(file);
                    deletedCount++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  Warning: Could not delete {Path.GetFileName(file)}: {ex.Message}");
                }
            }

            Console.WriteLine($"  Deleted {deletedCount} file(s)");
        }
    }
}
