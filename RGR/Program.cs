using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace RGR_Variant7_Davydov
{
    class Program
    {
        // =====================================================
        // ЗАДАНИЕ 1. Табулирование и графики двух функций
        // Вариант 7: a=-1, b=3, n=20
        // F1(x) = 2 - x/100
        // F2(x) = 20/(1+x^2)
        // =====================================================
        static void Task1()
        {
            Console.WriteLine("\n=== ЗАДАНИЕ 1 (Вариант 7): Табулирование и графики ===");
            Console.WriteLine("a = -1, b = 3, n = 20");
            Console.WriteLine("F1(x) = 2 - x/100");
            Console.WriteLine("F2(x) = 20/(1 + x^2)\n");

            double a = -1.0, b = 3.0;
            int n = 20;

            double[] x = new double[n];
            double[] f1 = new double[n];
            double[] f2 = new double[n];

            double h = (b - a) / (n - 1);
            for (int i = 0; i < n; i++)
            {
                x[i] = a + i * h;
                f1[i] = 2.0 - x[i] / 100.0;
                f2[i] = 20.0 / (1.0 + x[i] * x[i]);
            }
            Console.WriteLine(new string('-', 52));
            Console.WriteLine($"{"i",3} | {"x",12} | {"F1(x)",12} | {"F2(x)",12}");
            Console.WriteLine(new string('-', 52));
            for (int i = 0; i < n; i++)
                Console.WriteLine($"{i + 1,3} | {x[i],12:F5} | {f1[i],12:F5} | {f2[i],12:F5}");
            Console.WriteLine(new string('-', 52));

            string path = "task1_data.csv";
            using (var sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                sw.WriteLine("x;F1(x);F2(x)");
                for (int i = 0; i < n; i++)
                    sw.WriteLine($"{x[i].ToString("F5", CultureInfo.InvariantCulture)};" +
                                 $"{f1[i].ToString("F5", CultureInfo.InvariantCulture)};" +
                                 $"{f2[i].ToString("F5", CultureInfo.InvariantCulture)}");
            }
            Console.WriteLine($"\nДанные сохранены в файл: {Path.GetFullPath(path)}");
            Console.WriteLine("Откройте его в Excel/Numbers, чтобы построить графики F1(x) и F2(x).");
        }

        // =====================================================
        // ЗАДАНИЕ 2. Корень уравнения методом бисекции
        // Вариант 7: sin(x) + x - 3 = 0
        // Интервал [2, 3] (f(2)≈-0.09<0, f(3)≈0.14>0)
        // =====================================================
        static double FTask2(double x)
        {
            return Math.Sin(x) + x - 3.0;
        }

        static (double root, int iters) Bisection(Func<double, double> func,
                                                   double a, double b, double eps)
        {
            double fa = func(a), fb = func(b);
            if (fa * fb > 0)
                throw new ArgumentException("На концах интервала функция имеет одинаковые знаки!");

            int iters = 0;
            while ((b - a) / 2.0 > eps)
            {
                double c = (a + b) / 2.0;
                double fc = func(c);

                if (fa * fc < 0) { b = c; fb = fc; }
                else { a = c; fa = fc; }

                iters++;
            }
            return ((a + b) / 2.0, iters);
        }

        static void Task2()
        {
            Console.WriteLine("\n=== ЗАДАНИЕ 2 (Вариант 7): Корень уравнения ===");
            Console.WriteLine("Уравнение: sin(x) + x - 3 = 0");
            Console.WriteLine("Интервал: [2, 3], точность e = 0.001\n");

            double a = 2.0, b = 3.0, eps = 1e-3;

            Console.WriteLine($"f({a}) = {FTask2(a):F6}");
            Console.WriteLine($"f({b}) = {FTask2(b):F6}");

            var (root, iters) = Bisection(FTask2, a, b, eps);
            Console.WriteLine($"\nКорень: x ≈ {root:F6}");
            Console.WriteLine($"Проверка f(x) = {FTask2(root):E3}");
            Console.WriteLine($"Итераций: {iters}");
            Console.WriteLine("\nТаблица приближений (метод половинного деления):");
            Console.WriteLine(new string('-', 62));
            Console.WriteLine($"{"k",3} | {"a",10} | {"b",10} | {"c",10} | {"f(c)",12}");
            Console.WriteLine(new string('-', 62));

            double lo = a, hi = b;
            int k = 0;
            while ((hi - lo) / 2.0 > eps)
            {
                double c = (lo + hi) / 2.0;
                double fc = FTask2(c);
                Console.WriteLine($"{k + 1,3} | {lo,10:F5} | {hi,10:F5} | {c,10:F5} | {fc,12:E3}");

                if (FTask2(lo) * fc < 0) hi = c;
                else lo = c;

                k++;
            }
            Console.WriteLine(new string('-', 62));

            string path = "task2_data.csv";
            using (var sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                sw.WriteLine("x;f(x)");
                for (int i = 0; i <= 200; i++)
                {
                    double xv = a + (b - a) * i / 200.0;
                    sw.WriteLine($"{xv.ToString("F6", CultureInfo.InvariantCulture)};" +
                                 $"{FTask2(xv).ToString("F6", CultureInfo.InvariantCulture)}");
                }
            }
            Console.WriteLine($"\nТочки графика сохранены в файл: {Path.GetFullPath(path)}");
        }

        // =====================================================
        // ЗАДАНИЕ 3. Определённый интеграл: прямоугольники и трапеции
        // Вариант 7: ∫ e^(-x)·ln(x+1) dx на [0, 2], N = 100 (>50)
        // =====================================================
        static double Integrand(double x)
        {
            return Math.Exp(-x) * Math.Log(x + 1.0);
        }

        static double RectangleMethod(Func<double, double> func, double a, double b, int N)
        {
            double h = (b - a) / N;
            double s = 0.0;
            for (int i = 0; i < N; i++)
            {
                double xm = a + (i + 0.5) * h;
                s += func(xm);
            }
            return s * h;
        }

        static double TrapezoidMethod(Func<double, double> func, double a, double b, int N)
        {
            double h = (b - a) / N;
            double s = 0.5 * (func(a) + func(b));
            for (int i = 1; i < N; i++)
                s += func(a + i * h);
            return s * h;
        }

        static void Task3()
        {
            Console.WriteLine("\n=== ЗАДАНИЕ 3 (Вариант 7): Определённый интеграл ===");
            Console.WriteLine("f(x) = e^(-x)·ln(x+1)");
            Console.WriteLine("Интервал: [0, 2], N = 100 (N > 50)\n");

            double a = 0.0, b = 2.0;
            int N = 100;

            double iRect = RectangleMethod(Integrand, a, b, N);
            double iTrap = TrapezoidMethod(Integrand, a, b, N);

            double exact = TrapezoidMethod(Integrand, a, b, 1_000_000);

            Console.WriteLine(new string('-', 62));
            Console.WriteLine($"{"Метод",-25} | {"Значение",12} | {"Погрешность",12}");
            Console.WriteLine(new string('-', 62));
            Console.WriteLine($"{"Прямоугольников (сред.)",-25} | {iRect,12:F6} | {Math.Abs(iRect - exact),12:E2}");
            Console.WriteLine($"{"Трапеций",-25} | {iTrap,12:F6} | {Math.Abs(iTrap - exact),12:E2}");
            Console.WriteLine($"{"Эталон (N=1e6)",-25} | {exact,12:F6} | {"—",12}");
            Console.WriteLine(new string('-', 62));
            Console.WriteLine("\nЗависимость от N:");
            Console.WriteLine(new string('-', 52));
            Console.WriteLine($"{"N",6} | {"Прямоуг.",12} | {"Трапеции",12}");
            Console.WriteLine(new string('-', 52));
            int[] ns = { 10, 20, 50, 100, 200 };
            foreach (int nn in ns)
            {
                double r = RectangleMethod(Integrand, a, b, nn);
                double t = TrapezoidMethod(Integrand, a, b, nn);
                Console.WriteLine($"{nn,6} | {r,12:F6} | {t,12:F6}");
            }
            Console.WriteLine(new string('-', 52));

            string path = "task3_data.csv";
            using (var sw = new StreamWriter(path, false, Encoding.UTF8))
            {
                sw.WriteLine("x;f(x)");
                for (int i = 0; i <= 200; i++)
                {
                    double xv = a + (b - a) * i / 200.0;
                    sw.WriteLine($"{xv.ToString("F6", CultureInfo.InvariantCulture)};" +
                                 $"{Integrand(xv).ToString("F6", CultureInfo.InvariantCulture)}");
                }
            }
            Console.WriteLine($"\nТочки графика сохранены в файл: {Path.GetFullPath(path)}");
        }

        // =====================================================
        // МЕНЮ
        // =====================================================
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n" + new string('=', 52));
                Console.WriteLine("        РАСЧЁТНО-ГРАФИЧЕСКАЯ РАБОТА (Вариант 7)");
                Console.WriteLine(new string('=', 52));
                Console.WriteLine("1 — Задание 1: Табулирование и графики двух функций");
                Console.WriteLine("2 — Задание 2: Корень уравнения (метод бисекции)");
                Console.WriteLine("3 — Задание 3: Определённый интеграл (прямоуг./трапеции)");
                Console.WriteLine("0 — Выход");
                Console.WriteLine(new string('=', 52));
                Console.Write("Выберите пункт меню: ");

                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1": Task1(); break;
                        case "2": Task2(); break;
                        case "3": Task3(); break;
                        case "0":
                            Console.WriteLine("\nВыход из программы. До свидания!");
                            return;
                        default:
                            Console.WriteLine("\n[!] Неверный пункт меню. Попробуйте снова.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Ошибка] {ex.Message}");
                }
            }
        }
    }
}