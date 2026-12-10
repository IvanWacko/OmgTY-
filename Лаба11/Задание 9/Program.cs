using System;
class Program
{
    static List<List<int>> GetAllSubsets(int[] arr, int index)
    {
        if (index == arr.Length)
        {
            var result = new List<List<int>>();
            result.Add(new List<int>());
            return result;
        }

        var subsets = GetAllSubsets(arr, index + 1);

        var newSubsets = new List<List<int>>();
        foreach (var subset in subsets)
        {
            var newSubset = new List<int>(subset);
            newSubset.Add(arr[index]);
            newSubsets.Add(newSubset);
        }

        subsets.AddRange(newSubsets);
        return subsets;
    }
    static void Main()
    {
        int[] arr = { 1, 2, 3 };
        var subsets = GetAllSubsets(arr, 0);

        Console.WriteLine("Все подмножества:");
        foreach (var subset in subsets)
        {
            Console.WriteLine("{" + string.Join(", ", subset) + "}");
        }
    }
}