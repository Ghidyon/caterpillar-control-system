using System.Text;

namespace CaterpillarControlSystem
{
    internal sealed class RadarRenderer
    {
        public static void Render(List<MovementRuleEngine.Position> segments, MapUtilities map, Logger logger)
        {
            var head = segments.First();
            int half = Constants.RadarSize / 2;
            long top = head.Row - half;
            long left = head.Column - half;

            var sb = new StringBuilder();
            sb.AppendLine("Radar (11x11) centered on head (H):");

            for (int row = 0; row < Constants.RadarSize; ++row)
            {
                for (int column = 0; column < Constants.RadarSize; ++column)
                {
                    long worldRow = top + row;
                    long worldColumn = left + column;

                    // check if any segment occupies this world cell - which overlay takes precedence?
                    // Order: head 'H' first, intermediate '0', tail 'T' (H, if it overlaps with other segments).
                    char symbol = map.GetSymbol(worldRow, worldColumn);
                    int segmentIndex = segments.FindIndex(s => s.Row == worldRow && s.Column == worldColumn);

                    if (segmentIndex == 0) symbol = 'H';
                    else if (segmentIndex == segments.Count - 1) symbol = 'T';
                    else if (segmentIndex >= 1 && segmentIndex < segments.Count - 1) symbol = '0';
                
                    sb.Append(symbol);
                }
                sb.AppendLine();
            }

            string radar = sb.ToString();
            Console.WriteLine(radar);
            logger.LogEvent("Radar Snapshot:\n" + radar.Replace("\r", ""));
        }
    }
}
