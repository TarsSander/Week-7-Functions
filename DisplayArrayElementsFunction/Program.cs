string[] fruitBasket = { "apples", "bananas", "oranges" };
string[] pets = {"cats", "dogs", "fish", "hamsters"};
string[] characters = { "Harry", "Ron" };
int[] numbers = { 0, 1, 2, 3, 4, 5, 6, 7};

PrintArrayElements(fruitBasket);
PrintArrayElements(pets);
PrintArrayElements(characters);
PrintArrayElements(numbers);


static void PrintArrayElements<T>(T[] someArray)
{
    for (int i = 0; i < someArray.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {someArray[i]}");
    }
}