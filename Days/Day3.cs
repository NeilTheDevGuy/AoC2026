namespace AoC2026.Days;

public static class Day3
{
    public static async Task Run()
    {
        var input = await InputGetter.GetFromLinesAsString(3);
        var timedExecutor = new TimedExecutor();
        await timedExecutor.ExecuteTimed(() => PartOne(input)); //413 
        await timedExecutor.ExecuteTimed(() => PartTwo(input)); //2467;
    }

    private static async Task PartOne(string[] input)
    {        
        var squareCount = 0;

        //Go through each line.
        //At the first #, check all positions between that # and the end
        //For each other # found, check the same distance the same number down
        //If all 4 are # then increment
        //Move down a line and repeat

        for (int y = 0; y < input.Length -1; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] == '#')
                {
                    var squaresFromHere = countSquares(x, y, input);
                    if (squaresFromHere > 0)
                    {
                        squareCount += squaresFromHere;

                    }
                }
            }
        }

        Console.WriteLine($"PartOne: {squareCount}");
    }

    private static async Task PartTwo(string[] input)
    {        
        var squareCount = 0;

        for (int y = 0; y < input.Length -1; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] == '#')
                {
                    var squaresFromHere = countStupidRotatedSquares(x, y, input);
                    if (squaresFromHere > 0)
                    {
                        squareCount += squaresFromHere;

                    }
                }
            }
        }

        Console.WriteLine($"PartTwo: {squareCount}");
    }

    private static int countSquares(int x, int y, string[] input)
    {
        var squareCount = 0;
        for (int xToCheck = x + 1; xToCheck < input[y].Length; xToCheck++)
        {
            if (input[y][xToCheck] == '#') //Found another # on the line, now check the equidistant ones on the y axis
            {
                var lineToCheck = xToCheck - x + y; //Distance between original # and the found #
                if (isTree(x, lineToCheck, input) && isTree(xToCheck, lineToCheck, input))
                {
                    squareCount++;
                    //Console.WriteLine($"Found square at TopLeft:{x},{y} - TopRight:{xToCheck},{y} - BottomLeft:{x},{lineToCheck} - BottomRight:{xToCheck},{lineToCheck}");
                }                
            }
        }
        return squareCount;
    }

    private static int countStupidRotatedSquares(int x, int y, string[] input)
    {
        var squareCount = 0;
        //Need to offset the values to account for it going round the "corner"        
        for (int offsetY = 0; y + offsetY < input.Length; offsetY++)
        {
            for (int offsetX = 1; x + offsetX < input[y + offsetY].Length; offsetX++)
            {
                if (isTree(x + offsetX, y + offsetY, input)
                    && isTree(x + offsetX - offsetY, y + offsetY + offsetX, input)
                    && isTree(x - offsetY, y + offsetX, input))
                {
                    squareCount++;
                    //Console.WriteLine($"Found square at TopLeft:{x},{y} - TopRight:{x + offsetX},{y + offsetY} - BottomLeft:{x + offsetX - offsetY},{y + offsetY + offsetX} - BottomRight:{x - offsetY},{y + offsetX}");
                }
            }
        }

        return squareCount;
    }

    private static bool isTree(int x, int y, string[] input)
    {
        return y >= 0 && y < input.Length && x >= 0 && x < input[y].Length && input[y][x] == '#';
    }
}