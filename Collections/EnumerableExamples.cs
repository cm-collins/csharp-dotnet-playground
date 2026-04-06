namespace Samples.Collections;

public class EnumerableExamples
{
    public static void RangeExample()
    {
        var numbers = Enumerable.Range(1, 10);
        Console.WriteLine("Enumerable.Range Example:");
        foreach (var number in numbers)
            Console.WriteLine(number);
    }
}
