using System;


Console.Write("Введите количство элементов: ");
var size = Convert.ToInt32(Console.ReadLine());

var array = new int[size];

RandomFill(array, 0, 20);

PrintArray(array);

int second = SecondLargest(array);
Console.WriteLine(second == int.MinValue ? "Нет второго максимума" : second.ToString());

return;

void RandomFill(int[] array, int begin, int end)
{
    var random = new Random();
    for (int i = 0; i < array.Length; i++)
    {
        array[i] = random.Next(begin, end + 1);
    }
}

int SecondLargest(int[] arr)
{
    if (arr.Length < 2)
        return int.MinValue;

    var max = arr[0];
    var current = int.MinValue;

    foreach (var num in arr)
    {
        if (num > max)
        {
            current = max;
            max = num;
        }
        else if (num > current && num < max)
        {
            current = num;
        }
    }

    return current == int.MinValue ? int.MinValue : current;
}
void PrintArray(int[] array)
{
    var str = string.Join(", ", array);
    Console.WriteLine($" {{ {str} }} ");
}