List<string> Fruits = new List<string>() { "Pineapple", "Apple", "Banana", "Orange", "Blueberries" };
// For each fruit, print it
Console.WriteLine();
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}
Console.WriteLine();
// Add 2 more fruits
Fruits.Insert(5, "Grape");
Fruits.Insert(6, "Dragonfruit");
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}
Console.WriteLine();
// Pick 2 random ones to remove that aren't the new ones
Random rand = new Random();
int randy = rand.Next(0, 4);
Fruits.Remove(Fruits[randy]);
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}
Console.WriteLine();
randy = rand.Next(0, 3);
Fruits.Remove(Fruits[randy]);
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}
Console.WriteLine();
// Sorts the fruit
Fruits.Sort();
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}
Console.WriteLine();
// Counts the amount of items in the list
int count = Fruits.Count();
Console.WriteLine(count);
Console.WriteLine();
// Reverses the order of the sort from before
Fruits.Reverse();
foreach (string fruit in Fruits)
{
    Console.WriteLine(fruit);
}
Console.WriteLine();