namespace CaterpillarControlSystem
{
    internal sealed class MapUtilities
    {
        private readonly char[][] _baseMap;
        private readonly HashSet<string> _removedSpices = new();
        private readonly HashSet<string> _removedBoosters = new();
        public IReadOnlyCollection<string> RemovedSpices => _removedSpices;
        public IReadOnlyCollection<string> RemovedBoosters => _removedBoosters;

        public MapUtilities()
        {
            _baseMap = LoadBaseMap();
        }

        public (int row, int column) FindStartPosition()
        {
            for (int r = 0; r < Constants.TileSize; ++r)
                for (int c = 0; c < Constants.TileSize; ++c)
                    if (_baseMap[r][c] == 's') return (r, c);
            return (-1, -1);
        }

        // Return the visible symbol at a map coordinate (row,column) after considering mirroring and removal sets
        // row and column are arbitrary intergers (may be negative)
        public char GetSymbol(long row, long column)
        {
            // map world coordinate to tile and base coordinates using mirrored tiling
            // compute tile indices and base indices
            long tileY = FloorDivision(row, Constants.TileSize);
            long tileX = FloorDivision(column, Constants.TileSize);
            int baseRow = (int)Mod(row, Constants.TileSize);
            int baseColumn = (int)Mod(column, Constants.TileSize);

            // apply reflection depending on tile parity (odd -> reflect)
            // bitwise operation checks if tileY or tileX is odd
            if ((tileY & 1L) != 0L) baseRow = Constants.TileSize - 1 - baseRow;
            if ((tileX & 1L) != 0L) baseColumn = Constants.TileSize - 1 - baseColumn;

            char symbol = _baseMap[baseRow][baseColumn];
            string key = $"{row},{column}";

            // If this exact world coordinate had its spice or booster removed, reflect that:
            if (_removedSpices.Contains(key) && symbol == '$') return '*'; // show as empty
            if (_removedBoosters.Contains(key) && symbol == 'B') return '*'; // show as empty 

            // convert '*' to '.' for visibility;
            // 's' only exists in base map and we can treat it as empty after starting
            if (symbol == '*') return '.';
            if (symbol == 's') return '.';
            return symbol;
        }

        public void RemoveSpice(long row, long column) => _removedSpices.Add($"{row},{column}");
        public void RemoveBooster(long row, long column) => _removedBoosters.Add($"{row},{column}");

        #region Private Methods

        // Load base map (30x30 Square Meter Map)
        private static char[][] LoadBaseMap()
        {
            // Legend
            // - * Empty 1x1 square meter of land
            // - $ Spice to be collected
            // - B Booster
            // - # Obstacles
            // - s Starting position of the worm HT
            string[] lines = [
                "$*********$**********$********",
                "***$*******B*************#****",
                "************************#*****",
                "***#**************************",
                "**$*************************#*",
                "$$***#************************",
                "**************$***************",
                "**********$*********$*****#***",
                "********************$*******$*",
                "*********#****$***************",
                "**B*********$*****************",
                "*************$$****B**********",
                "****$************************B",
                "**********************#*******",
                "***********************$***B**",
                "********$***$*****************",
                "************$*****************",
                "*********$********************",
                "*********************#********",
                "*******$**********************",
                "*#***$****************#*******",
                "****#****$****$********B******",
                "***#**$********************$**",
                "***************#**************",
                "***********$******************",
                "****B****#******B*************",
                "***$***************$*****B****",
                "**********$*********#*$*******",
                "**************#********B******",
                "s**********$*********#*B******"
            ];
            return lines.Select(line => line.ToCharArray()).ToArray();
        }

        // Floor division for negative world coordinates
        private static long FloorDivision(long a, long b)
        {
            long q = a / b;
            if ((a ^ b) < 0 && a % b != 0) --q;
            return q;
        }

        // Positive Modulo
        static long Mod(long a, long b)
        {
            long value = a % b;
            if (value < 0) value += b;
            return value;
        }

        #endregion
    }
}
