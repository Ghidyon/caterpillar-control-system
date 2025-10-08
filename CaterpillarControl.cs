namespace CaterpillarControlSystem
{
    internal sealed class CaterpillarControl
    {
        private readonly Logger _logger;
        private readonly MapUtilities _map;
        private readonly InputParser _parser;
        private readonly List<MovementRuleEngine.Position> _segments = new();

        private bool _disintegrated = false;

        public CaterpillarControl(Logger logger, MapUtilities map, InputParser parser)
        {
            _logger = logger;
            _map = map;
            _parser = parser;
        }

        public void Run()
        {
            InitializeCaterpillar();
            ProcessCommands();
        }

        #region Private Methods

        private void InitializeCaterpillar()
        {
            (int startRow, int startColumn) = _map.FindStartPosition();
            if (startRow < 0)
            {
                _logger.LogEvent("ERROR: Start not found");
                throw new InvalidOperationException("Start not found");
            }

            _segments.Add(new(startRow, startColumn));
            _segments.Add(new(startRow, startColumn));

            _logger.LogEvent($"Initialized caterpillar at position head/tail = ({startRow},{startColumn}) with length {_segments.Count}.");
        }

        // Read commands from console input.
        private void ProcessCommands()
        {
            Console.WriteLine("Enter movement commands (one per line) in form of 'U 3' or 'R 4'. Press Enter on blank line to run.");
            Console.WriteLine("Press Ctrl + C to exit anytime.");

            var input = new List<string>();
            while (true)
            {
                string? line = Console.ReadLine();
                if (line == null) break;
                if (string.IsNullOrWhiteSpace(line)) break;
                input.Add(line.Trim());
            }

            var commands = _parser.ParseCommands(input, _logger);
            foreach (var command in commands)
            {
                ExecuteCommand(command.direction, command.steps);
                if (_disintegrated) break;
            }

            _logger.LogEvent($"Run ended. Final caterpillar length {_segments.Count}. Final head at ({_segments[0].Row},{_segments[0].Column}).");
            Console.WriteLine("Run completed. Log written to " + Path.GetFullPath(Constants.LogPath));
        }

        private void ExecuteCommand(char direction, int steps)
        {
            _logger.LogEvent($"COMMAND: {direction} {steps}");
            Console.WriteLine($"\nExecuting command: {direction} {steps}");

            // Execute steps sequentially
            for (int step = 0; step < steps; ++step)
            {
                // Move Caterpillar
                MoveCaterpillar(direction, step, steps);

                // Check for obstacle collisions (if any segment now sits on a #)
                _disintegrated = CheckForObstacleCollision();
                if (_disintegrated) break;

                // Check for spice or booster ingestion in order of segments (head first), First arrival removes the resource
                HandleSpiceOrBoosterIngestion();

                // After step, render radar
                RadarRenderer.Render(_segments, _map, _logger);
            }
        }

        private void MoveCaterpillar(char direction, int step, int steps)
        {
            // Move head
            var newHead = MovementRuleEngine.MoveOneSegment(_segments[0], direction);
            _segments[0] = newHead;
            _logger.LogEvent($"Step {step + 1}/{steps} - Head moved to ({newHead.Row},{newHead.Column})");

            // Move followers
            for (int i = 1; i < _segments.Count; ++i)
            {
                var leader = _segments[i - 1];
                var follower = _segments[i];
                if (!MovementRuleEngine.IsTouching(leader, follower))
                {
                    var newFollower = MovementRuleEngine.MoveFollower(leader, follower);
                    _segments[i] = newFollower;
                    _logger.LogEvent($"Segment {i} moved to ({newFollower.Row},{newFollower.Column})");
                }
            }
        }

        private bool CheckForObstacleCollision()
        {
            for (int i = 0; i < _segments.Count; ++i)
            {
                var segment = _segments[i];
                char symbol = _map.GetSymbol(segment.Row, segment.Column);
                if (symbol == '#')
                {
                    _logger.LogEvent($"DISINTEGRATE: Segment {i} at ({segment.Row},{segment.Column}) hit obstacle (#).");
                    Console.WriteLine($"Caterpillar disintegrated: Segment {i} hit obstacle at ({segment.Row},{segment.Column}).");
                    return true;
                }
            }
            return false;
        }

        private void HandleSpiceOrBoosterIngestion()
        {
            bool eventOccurred = false;
            for (int i = 0; i < _segments.Count && !eventOccurred; ++i)
            {
                var segment = _segments[i];
                string key = $"{segment.Row},{segment.Column}";
                char symbol = _map.GetSymbol(segment.Row, segment.Column);

                if (symbol == '$' && _map.RemovedSpices.Contains(key))
                {
                    _map.RemoveSpice(segment.Row, segment.Column);
                    _logger.LogEvent($"SPICE_COLLECTED: Segment {i} at ({key}) collected spice ($).");
                    Console.WriteLine($"Spice collected at ({key}) by segment {i}.");
                    eventOccurred = true; // allow one event per segment resolution; other segments will see nothing afterwards.
                }
                else if (symbol == 'B' && _map.RemovedBoosters.Contains(key))
                {
                    _map.RemoveBooster(segment.Row, segment.Column);
                    _logger.LogEvent($"BOOSTER_CONSUMED: Segment {i} at ({key}) consumed booster (B).");
                    Console.WriteLine($"Booster consumed at ({key}) by segment {i}.");
                    HandleBooster();
                    eventOccurred = true;
                }
            }
        }

        // Apply growth/shrink logic (Linear Growth at tail)
        private void HandleBooster()
        {
            Console.WriteLine($"Booster found. Choose action: (G)row / (S)hrink : ");
            string choice = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "No Response";

            if (choice == "G")
            {
                if (_segments.Count < Constants.MaxSegments)
                {
                    var tail = _segments[_segments.Count - 1];
                    _segments.Add(new(tail.Row, tail.Column));
                    _logger.LogEvent($"USER-GROW: New segment appended at tail position ({tail.Row},{tail.Column}). New length {_segments.Count}.");
                    Console.WriteLine($"Caterpillar grew to length {_segments.Count}");
                }
                else
                {
                    _logger.LogEvent("USER-GROW: Requested but already at max length; no growth applied.");
                    Console.WriteLine($"Caterpillar is at maximum length ({Constants.MaxSegments}); no growth applied.");
                }
            }
            else if (choice == "S")
            {
                if (_segments.Count > 2)
                {
                    var old = _segments[_segments.Count - 1];
                    _segments.RemoveAt(_segments.Count - 1);
                    _logger.LogEvent($"USER-SHRINK: Removed tail segment at ({old.Row},{old.Column}). New length {_segments.Count}.");
                    Console.WriteLine($"Caterpillar shrinked to length {_segments.Count}");
                }
                else
                {
                    _logger.LogEvent("USER-SHRINK: Requested but already at minimum length 2; no shrink applied.");
                    Console.WriteLine("Caterpillar already at mininum length 2; cannot shrink.");
                }
            }
            else
            {
                _logger.LogEvent("USER-CHOICE: No valid choice selected. Skipping.");
                Console.WriteLine("No valid choice selected.");
            }
        }

        #endregion
    }
}
