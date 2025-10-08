namespace CaterpillarControlSystem
{
    internal static class Constants
    {
        public const int TileSize = 30;
        public const int RadarSize = 11; // 11x11 radar centered on head
        public const int MaxSegments = 5; // max number of segments (head + others)
        public const int MinSegments = 2;
        public const string LogPath = "commands.log";
    }
}
