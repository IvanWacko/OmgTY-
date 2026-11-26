using System;
using System.IO;

class Program
{
    static void Main()
    {
        string[] lines = File.ReadAllLines("/Users/ivan/Desktop/VsCode/PracForm/App1/Input.txt");
        int N = int.Parse(lines[0]);
        int idx = 1;

        int[][] details = new int[N][];
        for (int i = 0; i < N; i++)
            details[i] = ParseLine(lines[idx++], 20);

        int[][] halves = new int[2 * N][];
        for (int i = 0; i < 2 * N; i++)
            halves[i] = ParseLine(lines[idx++], 15);

        using (StreamWriter writer = new StreamWriter("/Users/ivan/Desktop/VsCode/PracForm/App1/Output.txt"))
        {
            for (int i = 0; i < N; i++)
            {
                int first = -1, second = -1;
                bool found = false;

                for (int a = 0; a < 2 * N && !found; a++)
                {
                    for (int b = a + 1; b < 2 * N && !found; b++)
                    {
                        if (CanAssemble(details[i], halves[a], halves[b]))
                        {
                            first = a + 1;
                            second = b + 1;
                            found = true;
                        }
                    }
                }

                writer.WriteLine($"{first} {second}");
            }
        }
    }

    static int[] ParseLine(string line, int expected)
    {
        string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int[] result = new int[expected];
        for (int i = 0; i < expected; i++)
            result[i] = int.Parse(parts[i]);
        return result;
    }

    static bool CanAssemble(int[] detail, int[] h1, int[] h2)
    {
        for (int rotD = 0; rotD < 4; rotD++)
        {
            int[] d = RotateDetail(detail, rotD);
            for (int rotH1 = 0; rotH1 < 2; rotH1++)
            {
                int[] a = RotateHalf(h1, rotH1);
                for (int rotH2 = 0; rotH2 < 2; rotH2++)
                {
                    int[] b = RotateHalf(h2, rotH2);
                    if (Match(d, a, b))
                        return true;
                }
            }
        }
        return false;
    }

    static int[] RotateDetail(int[] detail, int rot)
    {
        int[] result = new int[20];
        for (int g = 0; g < 4; g++)
        {
            int src = (g + rot) % 4;
            for (int k = 0; k < 5; k++)
                result[g * 5 + k] = detail[src * 5 + k];
        }
        return result;
    }

    static int[] RotateHalf(int[] half, int rot)
    {
        int[] result = new int[15];
        for (int g = 0; g < 3; g++)
        {
            int src = g;
            bool reverse = false;

            if (rot == 1)
            {
                if (g == 0) src = 2;
                else if (g == 2) src = 0;
                else if (g == 1) reverse = true;
            }

            for (int k = 0; k < 5; k++)
            {
                int pos = reverse ? (4 - k) : k;
                result[g * 5 + k] = half[src * 5 + pos];
            }
        }
        return result;
    }

    static bool Match(int[] d, int[] a, int[] b)
    {
        for (int x = 0; x < 4; x++)
        {
            int opposite = (x + 2) % 4;

            if (!GroupEquals(d, x, a, 1)) continue;
            if (!GroupEquals(d, opposite, b, 1)) continue;

            for (int orient = 0; orient < 2; orient++)
            {
                int g1 = (x + 1) % 4;
                int g3 = (x + 3) % 4;

                int aTop = orient == 0 ? 0 : 2;
                int aBot = orient == 0 ? 2 : 0;

                if (!GroupEquals(d, g1, a, aTop)) continue;
                if (!GroupEquals(d, g3, a, aBot)) continue;

                for (int orient2 = 0; orient2 < 2; orient2++)
                {
                    int bTop = orient2 == 0 ? 0 : 2;
                    int bBot = orient2 == 0 ? 2 : 0;

                    if (!GroupEquals(d, g1, b, bTop)) continue;
                    if (!GroupEquals(d, g3, b, bBot)) continue;

                    return true;
                }
            }
        }
        return false;
    }

    static bool GroupEquals(int[] d, int dg, int[] h, int hg)
    {
        for (int k = 0; k < 5; k++)
            if (d[dg * 5 + k] != h[hg * 5 + k])
                return false;
        return true;
    }
}