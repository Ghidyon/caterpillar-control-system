namespace CaterpillarControlSystem
{
    internal sealed class MovementRuleEngine
    {
        internal record Position(long Row, long Column);

        public static Position MoveOneSegment(Position position, char direction)
            => direction switch
            {
                'U' => position with { Row = position.Row - 1 },
                'D' => position with { Row = position.Row + 1 },
                'L' => position with { Column = position.Column - 1 },
                'R' => position with { Column = position.Column + 1 },
                _ => throw new ArgumentException($"Unknown direction: {direction}"),
            };

        // Determine if two coordinates are touching: overlap or 8-neighbours
        public static bool IsTouching(Position positionA, Position positionB)
            => Math.Abs(positionA.Row - positionB.Row) <= 1 && Math.Abs(positionA.Column - positionB.Column) <= 1;

        // Move follower one step towards leader following the rules:
        // - If same row and absolute(difference in column) >= 2 -> move horizontally 1 towards leader
        // - Else if same column and absolute(difference in row) >= 2 -> move vertically 1 towards leader
        // - Else move one step diagonally towards leader (difference in row +/-1, difference in column +/-1)
        public static Position MoveFollower(Position leader, Position follower)
        {
            long differenceInRow = leader.Row - follower.Row;
            long differenceInColumn = leader.Column - follower.Column;
            long absoluteDifferenceInRow = Math.Abs(differenceInRow), absoluteDifferenceInColumn = Math.Abs(differenceInColumn);
            long newRow = follower.Row, newColumn = follower.Column;

            if (leader.Row == follower.Row && absoluteDifferenceInColumn >= 2)
            {
                // move horizontally
                newColumn += Math.Sign(differenceInColumn);
            }
            else if (leader.Column == follower.Column && absoluteDifferenceInRow >= 2)
            {
                // move vertically
                newRow += Math.Sign(differenceInRow);
            }
            else
            {
                // diagonal step towards leader
                newRow += Math.Sign(differenceInRow);
                newColumn += Math.Sign(differenceInColumn);
            }

            return new Position(newRow, newColumn);
        }


    }
}
