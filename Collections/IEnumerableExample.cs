using System.Collections;

namespace Samples.Collections;

public class MyCollection : IEnumerable<string>
{
    private readonly List<string> _items = new();

    public void Add(string item) => _items.Add(item);

    public IEnumerator<string> GetEnumerator() => _items.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public class IEnumerableExamples
{
    public static void CustomCollectionExample()
    {
        var myCollection = new MyCollection();
        myCollection.Add("Hello");
        myCollection.Add("World");
        myCollection.Add("!");

        Console.WriteLine("Custom Collection Example:");
        foreach (var item in myCollection)
            Console.WriteLine(item);
    }

    public static void ListExample()
    {
        var myList = new List<string> { "Hello", "World", "!" };

        Console.WriteLine("List Example:");
        foreach (var item in myList)
            Console.WriteLine(item);
    }
}
