// Project: CaterpillarControlSystem
// Target: .NET 8 (C# 12)
// Compile & run: dotnet run (in a folder with a project that includes this file)
// This program implements:
// - Mirrored 30x30 tile map replication across the plane
// - Caterpillar (head + segments) movement per provided rules
// - Linear growth / shrink at tail when booster consumed
// - Spice and Booster ingestion (they disappear from the mirrored tile instance consumed)
// - Radar: 11x11 view centered on head
// - Logging of every command and step to commands.log

// Usage:
// - Run program. Enter commands line-by-line: e.g "R 4" or "U 1". Press Enter on empty line to finish input and run.

using CaterpillarControlSystem;

using var logger = new Logger(Constants.LogPath);
var map = new MapUtilities();
var parser = new InputParser();
var controller = new CaterpillarControl(logger, map, parser);

controller.Run();