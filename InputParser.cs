namespace CaterpillarControlSystem
{
    internal sealed class InputParser
    {
        public List<(char direction, int steps)> ParseCommands(IEnumerable<string> lines, Logger logger)
        {
            var commands = new List<(char, int)>();
            foreach (var line in lines)
            {
                string command = line.Trim();
                if (string.IsNullOrEmpty(command)) continue;

                var parts = command.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                {
                    Console.WriteLine($"Invalid command '{command}' — ignoring.");
                    logger.LogEvent($"Invalid command ignored: {command}");
                    continue;
                }

                char direction = parts[0].ToUpperInvariant()[0];
                if (!"UDLR".Contains(direction))
                {
                    Console.WriteLine($"Invalid direction '{parts[0]}' in '{command}' - ignoring.");
                    logger.LogEvent($"Invalid direction ignored: {command}");
                    continue;
                }

                if (!int.TryParse(parts[1], out int steps) || steps < 1)
                {
                    Console.WriteLine($"Invalid step count '{parts[1]}' in '{command}' - ignoring.");
                    logger.LogEvent($"Invalid steps ignored: {command}");
                    continue;
                }
                commands.Add((direction, steps));
            }

            Console.WriteLine($"Parsed {commands.Count} valid commands.");
            logger.LogEvent($"Parsed {commands.Count} valid commands.");
            return commands;
        }
    }
}
