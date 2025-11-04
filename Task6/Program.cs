

class Task5_Collections
{
    static void Main()
    {
        
        List<string> fruits = new List<string>() { "Mango", "Apple", "Banana" };

        
        fruits.Add("Strawberry");

        
        fruits.Remove("Banana");

        
        Console.WriteLine("List of Fruits:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Console.WriteLine();

        
        Dictionary<int, string> fruitDict = new Dictionary<int, string>()
        {
            { 1, "Mango" },
            { 2, "Apple" },
            { 3, "Strawberry" }
        };

        
        fruitDict.Add(4, "Orange");

        
        Console.WriteLine("Fruit Dictionary (ID -> Name):");
        foreach (KeyValuePair<int, string> kvp in fruitDict)
        {
            Console.WriteLine($"ID: {kvp.Key}, Fruit: {kvp.Value}");
        }
    }
}
