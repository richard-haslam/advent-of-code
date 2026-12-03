using System.Drawing;

internal class Program
{
    public static string Input = File.ReadAllText("Input.txt");

    public static string Example1 =
        """
        #...#
        .....
        .....
        .....
        #...#
        """;

    public static string Example2 =
        """
        .#..#
        .....
        .....
        .#..#
        .....
        """;

    public static string Example3 =
        """
        .....
        .....
        .##..
        .##..
        .....
        """;

    public static string Example4 =
        """
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """;

    public static string Example5 =
        """
        #..#
        .##.
        .##.
        #..#
        """;

    public static string Rotated1 =
    """
    .#...
    ....#
    .....
    #....
    ...#.
    """;

    public static string Rotated2 =
    """
    ..#....
    ....#..
    .#....#
    ...#...
    #....#.
    ..#....
    ....#..
    """;


    private static void Main(string[] args)
    {

        // var map1 = new Map(Example1);
        // var map2 = new Map(Example2);
        // var map3 = new Map(Example3);
        // var map4 = new Map(Example4);
        // var map5 = new Map(Example5);

        var map = new Map(Input);


        // Console.WriteLine(map1.TreeSquaresGridCount());
        // Console.WriteLine(map2.TreeSquaresGridCount());
        // Console.WriteLine(map3.TreeSquaresGridCount());
        // Console.WriteLine(map4.TreeSquaresGridCount());
        // Console.WriteLine(map5.TreeSquaresGridCount());


        // Console.WriteLine(map.TreeSquaresGridCount());

        var rotated1 = new Map(Rotated1);
        var rotated2 = new Map(Rotated2);

        Console.WriteLine(rotated1.TreeSquaresCountAnyRotation());
        Console.WriteLine(rotated2.TreeSquaresCountAnyRotation());
        Console.WriteLine(map.TreeSquaresCountAnyRotation());

    }



    public class Map(string text)
    {
        public string[] Grid = text.Split(Environment.NewLine);

        public int Width => Grid.First().Length;
        public int Height => Grid.Length;

        public bool IsTree(int x, int y)
        {
            if (x < 0 || x >= Width) return false;
            if (y < 0 || y >= Height) return false;

            return Grid[y][x].Equals('#');
        }

        public bool IsTreeSquare(int startX, int startY, int distance)
        {
            if (IsTree(startX, startY) == false) return false;

            if (IsTree(startX + distance, startY) == false) return false;

            if (IsTree(startX, startY + distance) == false) return false;

            if (IsTree(startX + distance, startY + distance) == false) return false;

            return true;
        }

        public IEnumerable<Point> FindTreesToTheRight(Point start)
        {
            for (int x = start.X + 1; x < Width; x++)
            {
                if (IsTree(x, start.Y))
                {
                    yield return new Point(x, start.Y);
                }
            }
        }

        public int TreeSquaresGridCount()
        {
            int squares = 0;

            for (int y = 0; y < Height; y++)
            {

                for (int x = 0; x < Width; x++)
                {
                    if (IsTree(x, y))
                    {

                        foreach (var tree in FindTreesToTheRight(new(x, y)))
                        {
                            var distance = tree.X - x;

                            if (IsTreeSquare(x, y, distance)) squares++;
                        }
                    }
                }
            }

            return squares;
        }

        public IEnumerable<Point> Trees()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (IsTree(x, y))
                    {
                        yield return new Point(x, y);
                    }
                }
            }
        }

        public int TreeSquaresCountAnyRotation()
        {
            int squares = 0;

            var trees = Trees().ToList();

            for (int i = 0; i < trees.Count; i++)
            {
                for (int j = i + 1; j < trees.Count; j++)
                {
                    squares += CountSquaresUsingSide(trees[i], trees[j]);
                }
            }

            return squares / 4;
        }

        private int CountSquaresUsingSide(Point tree1, Point tree2)
        {
            var dx = tree2.X - tree1.X;
            var dy = tree2.Y - tree1.Y;

            int squares = 0;

            if (CornersExist(tree1, tree2, -dy, dx))
            {
                squares++;
            }

            if (CornersExist(tree1, tree2, dy, -dx))
            {
                squares++;
            }

            return squares;
        }

        private bool CornersExist(Point sideStart, Point sideEnd, int perpendicularX, int perpendicularY)
        {
            var thirdCorner = new Point(sideStart.X + perpendicularX, sideStart.Y + perpendicularY);

            var fourthCorner = new Point(sideEnd.X + perpendicularX, sideEnd.Y + perpendicularY);

            return IsTree(thirdCorner.X, thirdCorner.Y) && IsTree(fourthCorner.X, fourthCorner.Y);
        }
    }
}