int a = 5;
int b = 6;

Add(a, b);
Add(10, 100);
Add(56583, 658686);

Multiply(a, b);
Multiply(10, 100);
Multiply(56863, 658686);

Subtract(a, b);
Subtract(10, 100);
Subtract(56863, 658686);

Divide(a, b);
Divide(10, 100);
Divide(56863, 658686);

static void Add(int x, int y)
{
    Console.WriteLine($"{x} + {y} = {x + y}");
}

static void Multiply(int x, int y)
{
    Console.WriteLine($"{x} * {y} = {x * y}");
}

static void Subtract(int x, int y) //x-y
{
    Console.WriteLine($"{x} - {y} = {x - y}");
}
static void Divide(int x, int y) // x / y
{
    Console.WriteLine($"{x} / {y} = {x / y}");
}