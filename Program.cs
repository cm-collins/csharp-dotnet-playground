using Samples.Collections;

Console.WriteLine("=== C# .NET Playground ===\n");

// Collections
Console.WriteLine("--- Enumerable.Range ---");
EnumerableExamples.RangeExample();

Console.WriteLine("\n--- IEnumerable: Custom Collection ---");
IEnumerableExamples.CustomCollectionExample();

Console.WriteLine("\n--- IEnumerable: List ---");
IEnumerableExamples.ListExample();

Console.WriteLine("\n--- Enumerable vs IEnumerable ---");
EnumerableVsIEnumerable.Run();
