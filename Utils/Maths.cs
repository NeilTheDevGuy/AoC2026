namespace AoC2026.Utils;

public class Maths
{
    public record Point (long x, long y, long z);

    public static long CalculateGreatestCommonFactor(long a, long b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }
        
        return a;
    }

    public static long CalculateLeastCommonMultiple(long a, long b)
    {
        var gcf = CalculateGreatestCommonFactor(a, b);
        return gcf == 0 ? 0 : a / gcf * b;
    }

    public static long CalculateLeastCommonMultiple(long[] input)
    {
        long result = 1;

        for (int i = 0; i < input.Length; i++)
        {            
            result = CalculateLeastCommonMultiple(result, input[i]);
        }

        return result;
    }

    public static double FindEuclideanDistance(Point point1, Point point2)
    {
        double dx = point1.x - point2.x;
        double dy = point1.y - point2.y;
        double dz = point1.z - point2.z;
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    public static long MultiplyNumbers(List<long> numbers)
    {
        return numbers.Aggregate(1L, (x, y) => x * y);
    }

    public static long GetArea(Point point1, Point point2)
    {
        return (Math.Abs(point1.x - point2.x) + 1L) * (Math.Abs(point1.y - point2.y) + 1L);
    }
}
