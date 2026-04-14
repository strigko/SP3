using System.Diagnostics;

namespace ProcessRunner
{
    internal class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Copy file");
                Console.WriteLine("2. Encrypt file");
                Console.WriteLine("3. Decrypt file");


                string choice = Console.ReadLine();

                string arguments = "";
                string commandName = "";

                if (choice == "1")
                {
                    Console.Write("Source path: ");
                    string sourcePath = Console.ReadLine();

                    Console.Write("Destination path: ");
                    string destinationPath = Console.ReadLine();

                    arguments = $"copy \"{sourcePath}\" \"{destinationPath}\"";
                    commandName = "Copy";
                }
                else if (choice == "2")
                {
                    Console.Write("File path: ");
                    string filePath = Console.ReadLine();

                    Console.Write("Table path: ");
                    string tablePath = Console.ReadLine();

                    Console.Write("Output path (Enter = overwrite): ");
                    string outputPath = Console.ReadLine();

                    arguments = string.IsNullOrEmpty(outputPath)
                        ? $"encrypt \"{filePath}\" \"{tablePath}\""
                        : $"encrypt \"{filePath}\" \"{tablePath}\" \"{outputPath}\"";

                    commandName = "Encrypt";
                }
                else if (choice == "3")
                {
                    Console.Write("File path: ");
                    string filePath = Console.ReadLine();

                    Console.Write("Table path: ");
                    string tablePath = Console.ReadLine();

                    Console.Write("Output path or enter to overwrite): ");
                    string outputPath = Console.ReadLine();

                    arguments = string.IsNullOrEmpty(outputPath)
                        ? $"decrypt \"{filePath}\" \"{tablePath}\""
                        : $"decrypt \"{filePath}\" \"{tablePath}\" \"{outputPath}\"";

                    commandName = "Decrypt";
                }
                else
                {
                    continue;
                }

                Console.Clear();
                Console.WriteLine($"Running: {commandName}");

                if (!File.Exists("WorkerProcess.exe"))
                {
                    Console.WriteLine("Error. WorkerProcess.exe was not found.");
                    Console.ReadLine();
                    continue;
                }

                Process process = new Process();
                process.StartInfo.FileName = "WorkerProcess.exe";
                process.StartInfo.Arguments = arguments;
                process.StartInfo.UseShellExecute = false;

                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;

                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                Console.Clear();

                Console.WriteLine("||| OUTPUT |||");
                Console.WriteLine(output);

                Console.WriteLine("||| ERROR |||");
                Console.WriteLine(error);

                Console.WriteLine("Press sth to continue");
                Console.ReadLine();
            }
        }
    }
}