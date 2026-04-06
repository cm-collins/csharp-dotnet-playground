namespace Samples.Collections;

public class EnumerableVsIEnumerable
{
    public static void Run()
    {
        IEnumerable<int> grades = new List<int> { 85, 90, 78, 92, 88 };

        // Extension method syntax
        var passingGrades = grades.Where(g => g >= 80);

        // What the compiler actually does — calls the static Enumerable class
        var alsoPassingGrades = Enumerable.Where(grades, g => g >= 80);

        Console.WriteLine("Passing Grades (Extension Method): " + string.Join(", ", passingGrades));
        Console.WriteLine("Passing Grades (Enumerable Class): " + string.Join(", ", alsoPassingGrades));
    }
}
