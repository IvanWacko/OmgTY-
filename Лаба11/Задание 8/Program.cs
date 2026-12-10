using System;
class Program
{
    static int BinarySearch(int[] arr, int left, int right, int target)
    {
        if (left > right) return -1;  // не найден

        int mid = (left + right) / 2;

        if (arr[mid] == target) return mid;
        if (arr[mid] < target) return BinarySearch(arr, mid + 1, right, target);
        return BinarySearch(arr, left, mid - 1, target);
    }
    static void Main()
    {
        int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17, 19 };
        Console.Write("Введите искомое значение: ");
        int target = Convert.ToInt32(Console.ReadLine());

        int index = BinarySearch(arr, 0, arr.Length - 1, target);

        if (index >= 0)
            Console.WriteLine($"Элемент найден на индексе: {index}");
        else
            Console.WriteLine("Элемент не найден");
    }
}