namespace WorkerProcess
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                if (args.Length == 0)
                {
                    Console.WriteLine("No arguments provided");
                    return;
                }

                string command = args[0];

                if (command == "copy")
                {
                    string sourcePath = args[1];
                    string destinationPath = args[2];

                    File.Copy(sourcePath, destinationPath, true);
                }
                else if (command == "encrypt")
                {
                    string inputPath = args[1];
                    string tablePath = args[2];
                    string outputPath = args.Length > 3 ? args[3] : inputPath;

                    var table = loadTable(tablePath);

                    processFile(inputPath, outputPath, table);
                }
                else if (command == "decrypt")
                {
                    string inputPath = args[1];
                    string tablePath = args[2];
                    string outputPath = args.Length > 3 ? args[3] : inputPath;

                    var table = loadTable(tablePath);
                    var reversedTable = reverseTable(table);
                    processFile(inputPath, outputPath, reversedTable);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static Dictionary<char, char> loadTable(string path)
        {
            var dict = new Dictionary<char, char>();
            var lines = File.ReadAllLines(path);

            foreach (var line in lines)
            {
                var parts = line.Split(':');

                if (parts.Length == 2)
                {
                    char key = parts[0].Trim()[0];
                    char value = parts[1].Trim()[0];

                    dict[key] = value;
                }
            }

            return dict;
        }

        static Dictionary<char, char> reverseTable(Dictionary<char, char> table)
        {
            var reversed = new Dictionary<char, char>();

            foreach (var pair in table)
                reversed[pair.Value] = pair.Key;

            return reversed;
        }

        static void processFile(string inputPath, string outputPath, Dictionary<char, char> table)
        {
            string text = File.ReadAllText(inputPath);
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                result[i] = table.ContainsKey(c) ? table[c] : c;
            }

            File.WriteAllText(outputPath, new string(result));
        }
    }
}