using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace AdventOfCode;

internal class Program
{
    public static async Task Main(string[] args)
    {
        if (args.Length < 2 || !int.TryParse(args[0], out int year) || !int.TryParse(args[1], out int day))
        {
            Console.WriteLine("Usage: dotnet run -- <year> <day> [--test | -t]");
            Console.WriteLine("Example: dotnet run -- 2026 1 --test");
            return;
        }

        bool isTest = args.Any(a => a.Equals("--test", StringComparison.OrdinalIgnoreCase) 
                                 || a.Equals("-t", StringComparison.OrdinalIgnoreCase));

        var assembly = typeof(Program).Assembly;
        string typeName = $"AdventOfCode.Y{year}.Day{day}.Solution";
        Type? solutionType = assembly.GetType(typeName);

        if (solutionType is null)
        {
            Console.WriteLine($"Error: Class '{typeName}' not found.");
            return;
        }

        var sw = new Stopwatch();

        if (isTest)
        {
            Console.WriteLine($"=== {year} Day {day} [TEST] ===");

            string input1 = await ReadEmbeddedInputAsync(assembly, year, day, "testPart1.txt", "test.txt");
            var solver1 = CreateSolver(solutionType, input1);
            
            sw.Start();
            long res1 = solver1.SolvePartOne();
            sw.Stop();
            Console.WriteLine($"Part 1 (Test): {res1} ({sw.ElapsedMilliseconds}ms)");

            string input2 = await ReadEmbeddedInputAsync(assembly, year, day, "testPart2.txt", "testPart1.txt", "test.txt");
            var solver2 = CreateSolver(solutionType, input2);

            sw.Restart();
            long res2 = solver2.SolvePartTwo();
            sw.Stop();
            Console.WriteLine($"Part 2 (Test): {res2} ({sw.ElapsedMilliseconds}ms)");
        }
        else
        {
            Console.WriteLine($"=== {year} Day {day} ===");

            string input = await ReadEmbeddedInputAsync(assembly, year, day, "input.txt");
            var solver = CreateSolver(solutionType, input);

            sw.Start();
            Console.WriteLine($"Part 1: {solver.SolvePartOne()}");
            Console.WriteLine($"Part 2: {solver.SolvePartTwo()}");
            sw.Stop();
            Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds}ms");
        }
    }

    private static ISolver CreateSolver(Type solutionType, string input)
    {
        if (Activator.CreateInstance(solutionType, input) is not ISolver solver)
            throw new InvalidOperationException($"Could not create instance of {solutionType.FullName}.");
        
        return solver;
    }

    private static async Task<string> ReadEmbeddedInputAsync(Assembly assembly, int year, int day, params string[] fileNames)
    {
        foreach (var fileName in fileNames)
        {
            string resourceName = $"AdventOfCode._{year}.Day{day}.{fileName}";
            await using var stream = assembly.GetManifestResourceStream(resourceName);
            
            if (stream is not null)
            {
                using var reader = new StreamReader(stream, Encoding.UTF8);
                string content = await reader.ReadToEndAsync();
                
                if (string.IsNullOrWhiteSpace(content))
                    throw new Exception($"Input file '{fileName}' for {year} Day {day} is empty.");
                    
                return content;
            }
        }

        throw new FileNotFoundException($"None of the files ({string.Join(", ", fileNames)}) found for {year} Day {day}.");
    }
}