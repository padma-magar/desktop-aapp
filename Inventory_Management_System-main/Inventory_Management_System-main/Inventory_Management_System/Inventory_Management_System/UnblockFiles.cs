using System;
using System.IO;
using System.Diagnostics;

class UnblockFiles
{
    static void Main()
    {
        Console.WriteLine("??????????????????????????????????????????");
        Console.WriteLine("?   Unblocking Project Files             ?");
        Console.WriteLine("?   (Removing Internet Zone Mark)        ?");
        Console.WriteLine("??????????????????????????????????????????");
        Console.WriteLine();

        string projectPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
        projectPath = Path.GetDirectoryName(projectPath);

        string[] extensions = { "*.resx", "*.cs", "*.csproj" };
        int count = 0;

        foreach (var pattern in extensions)
        {
            var files = Directory.GetFiles(projectPath, pattern, SearchOption.AllDirectories);
            foreach (var file in files)
            {
                try
                {
                    UnblockFile(file);
                    Console.WriteLine($"? Unblocked: {Path.GetFileName(file)}");
                    count++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"? Error unblocking {Path.GetFileName(file)}: {ex.Message}");
                }
            }
        }

        Console.WriteLine();
        Console.WriteLine($"? Successfully unblocked {count} files!");
        Console.WriteLine();
        Console.WriteLine("Next steps:");
        Console.WriteLine("1. Close Visual Studio");
        Console.WriteLine("2. Reopen the solution");
        Console.WriteLine("3. Build the project");
        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static void UnblockFile(string filePath)
    {
        // Use Windows API to remove zone identifier
        if (File.Exists(filePath))
        {
            try
            {
                // Remove Zone.Identifier alternate data stream
                string zoneIdentifier = filePath + ":Zone.Identifier";
                File.Delete(zoneIdentifier);
            }
            catch
            {
                // If direct deletion fails, try via PowerShell
                RunPowerShellCommand($"Unblock-File -Path '{filePath}'");
            }
        }
    }

    static void RunPowerShellCommand(string command)
    {
        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -Command \"{command}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };

        using (Process process = Process.Start(psi))
        {
            process.WaitForExit();
        }
    }
}
