namespace AoC2026.Days;

public static class Day1
{
    public static async Task Run()
    {
        var input = await InputGetter.GetFromLinesAsLong(1);
        var timedExecutor = new TimedExecutor();
        await timedExecutor.ExecuteTimed(() => PartOne(input)); //281965740        
        await timedExecutor.ExecuteTimed(() => PartTwo(input)); //143638748
    }

    private static async Task PartOne(long[] input)
    {
        var groups = input.GroupBy(i => i)
            .OrderByDescending(o => o.Count())
            .Take(3);
        
        var total = Maths.MultiplyNumbers(groups.Select(g => g.Key).ToList());
        Console.WriteLine($"PartOne: {total}");
    }

        private static async Task PartTwo(long[] input)
    {
        var groups = input.GroupBy(i => i)
            .OrderBy(o => o.Count())
            .Take(3);
        
        var total = Maths.MultiplyNumbers(groups.Select(g => g.Key).ToList());
        Console.WriteLine($"PartTwo: {total}");
    }
}
