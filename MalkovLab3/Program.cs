using System;
using System.Diagnostics;

namespace Name
{
    class Program
    {
        static void SafeClear()
        {
            try
            {
                Console.Clear();
            }
            catch (Exception)
            {
                for (int j = 0; j < 50; j++)
                {
                    Console.WriteLine();
                }
            }
        }

        static double VvodDouble(string soobshenie)
        {
            Console.Write(soobshenie);
            double chislo;
            while (!double.TryParse(Console.ReadLine(), out chislo))
            {
                SafeClear();
                Console.WriteLine("Неверный ввод, введите число: ");
                Console.Write(soobshenie);
            }
            return chislo;
        }

        static int VvodInt(string soobshenie)
        {
            Console.Write(soobshenie);
            int chislo;
            while (!int.TryParse(Console.ReadLine(), out chislo))
            {
                SafeClear();
                Console.WriteLine("Неверный ввод, введите целое число: ");
                Console.Write(soobshenie);
            }
            return chislo;
        }

        static int VvodDliny()
        {
            Console.Write("Введите размер массива n: ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                SafeClear();
                Console.WriteLine("Неверный ввод, размер массива должен быть целым числом больше 0.");
                Console.Write("Введите размер массива n: ");
            }
            return n;
        }

        static double Vichislenie(double a, double b)
        {
            const double pi = Math.PI;
            double g = a * (pi / 180);
            double i = b * (pi / 180);
            double Y = Math.Pow(g, 3);
            double O = Math.Pow(i, 5);
            double sin = Math.Sin((Y + O) / 2 * pi);
            double cos = Math.Cos(g + a);
            double coren = Math.Cbrt(cos);
            double otv = coren + sin;
            return otv;
        }

        static void Ugadayka(double otv)
        {
            bool otgadano = false;
            int Popitka = 1;
            int maxPopitok = 3;

            while (Popitka <= maxPopitok && !otgadano)
            {
                SafeClear();
                double OtvPol = VvodDouble("Введите ваш ответ №" + Popitka + ": ");

                SafeClear();

                if (Math.Abs(otv - OtvPol) < 0.01)
                {
                    Console.WriteLine("Поздравляю, вы угадали ответ ({0})!", otv);
                    otgadano = true;
                }
                else
                {
                    Console.WriteLine("Вы не угадали =(");
                    Popitka++;
                }

                Console.WriteLine("Нажмите любую клавишу, чтобы продолжить...");
                Console.ReadKey();
            }

            if (!otgadano)
            {
                SafeClear();
                Console.WriteLine("Вы не угадали, попытки закончились. Правильный ответ: {0:F2}", otv);
            }
        }

        static void OtgadayOtvet()
        {
            SafeClear();
            Console.WriteLine("Вы выбрали 1 вариант");
            double a = VvodDouble("Введите переменную a: ");

            SafeClear();
            double b = VvodDouble("Введите переменную b: ");

            double otv = Vichislenie(a, b);
            Ugadayka(otv);
        }

        static void ObAvtore()
        {
            SafeClear();
            Console.WriteLine("=+=+=+=+=+=+=+=+=+ ОБ АВТОРЕ +=+=+=+=+=+=+=+=+=");
            Console.WriteLine("Автор программы: Мальков Илья Максимович");
            Console.WriteLine("Группа: 6103-09.03.01D");
            Console.WriteLine("=+=+=+=+=+=+=+=+=+ ОБ АВТОРЕ +=+=+=+=+=+=+=+=+=");
        }

        static int[] SozdanieMassiva(int n)
        {
            Random random = new Random();
            int[] massiv = new int[n];
            for (int i = 0; i < n; i++)
            {
                massiv[i] = random.Next(-100, 101);
            }
            return massiv;
        }

        static int[] KopiyaMassiva(int[] massiv)
        {
            int[] kopiya = new int[massiv.Length];
            for (int i = 0; i < massiv.Length; i++)
            {
                kopiya[i] = massiv[i];
            }
            return kopiya;
        }

        static void VivodMassiva(int[] massiv)
        {
            if (massiv.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                for (int i = 0; i < massiv.Length; i++)
                {
                    Console.Write(massiv[i] + " ");
                }
                Console.WriteLine();
            }
        }

        static int[] GnomyaSortirovka(int[] massiv)
        {
            int i = 0;
            while (i < massiv.Length)
            {
                if (i == 0 || massiv[i] >= massiv[i - 1])
                {
                    i++;
                }
                else
                {
                    int temp = massiv[i];
                    massiv[i] = massiv[i - 1];
                    massiv[i - 1] = temp;
                    i--;
                }
            }
            return massiv;
        }

        static int[] SortirovkaShella(int[] massiv)
        {
            int n = massiv.Length;
            for (int shag = n / 2; shag > 0; shag /= 2)
            {
                for (int i = shag; i < n; i++)
                {
                    int temp = massiv[i];
                    int j = i;
                    while (j >= shag && massiv[j - shag] > temp)
                    {
                        massiv[j] = massiv[j - shag];
                        j -= shag;
                    }
                    massiv[j] = temp;
                }
            }
            return massiv;
        }

        static void SortirovkaMassiva()
        {
            SafeClear();
            Console.WriteLine("Вы выбрали 3 вариант");
            int n = VvodDliny();

            int[] ishodniy = SozdanieMassiva(n);
            int[] massivGnomya = KopiyaMassiva(ishodniy);
            int[] massivShella = KopiyaMassiva(ishodniy);

            SafeClear();
            Console.WriteLine("Исходный массив:");
            VivodMassiva(ishodniy);
            Console.WriteLine();

            Stopwatch taymer = new Stopwatch();

            taymer.Start();
            massivGnomya = GnomyaSortirovka(massivGnomya);
            taymer.Stop();
            double vremyaGnomya = taymer.Elapsed.TotalMilliseconds;

            taymer.Reset();

            taymer.Start();
            massivShella = SortirovkaShella(massivShella);
            taymer.Stop();
            double vremyaShella = taymer.Elapsed.TotalMilliseconds;

            Console.WriteLine("Массив после гномьей сортировки:");
            VivodMassiva(massivGnomya);
            Console.WriteLine("Время выполнения: {0:F4} мс", vremyaGnomya);
            Console.WriteLine();

            Console.WriteLine("Массив после сортировки Шелла:");
            VivodMassiva(massivShella);
            Console.WriteLine("Время выполнения: {0:F4} мс", vremyaShella);
            Console.WriteLine();

            if (vremyaGnomya < vremyaShella)
            {
                Console.WriteLine("Гномья сортировка оказалась быстрее.");
            }
            else if (vremyaShella < vremyaGnomya)
            {
                Console.WriteLine("Сортировка Шелла оказалась быстрее.");
            }
            else
            {
                Console.WriteLine("Время выполнения сортировок одинаковое.");
            }
        }

        static bool Vihod()
        {
            SafeClear();
            bool korrektniyVvod = false;
            bool vihoda = false;

            while (!korrektniyVvod)
            {
                Console.Write("Вы уверены, что хотите выйти? (д/н): ");
                string potverjdenie = Console.ReadLine();

                if (potverjdenie == "д")
                {
                    korrektniyVvod = true;
                    vihoda = true;
                    SafeClear();
                    Console.WriteLine("Выход из программы...");
                }
                else if (potverjdenie == "н")
                {
                    korrektniyVvod = true;
                    SafeClear();
                    Console.WriteLine("Вы остались в программе.");
                }
                else
                {
                    SafeClear();
                    Console.WriteLine("Неверный ввод. Введите 'д' для выхода или 'н' для отмены.");
                }
            }

            return vihoda;
        }

        static void Main()
        {
            bool vihoda = false;

            while (!vihoda)
            {
                SafeClear();

                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                int number = VvodInt("Выберите № команды: ");

                switch (number)
                {
                    case 1:
                        OtgadayOtvet();
                        break;

                    case 2:
                        ObAvtore();
                        break;

                    case 3:
                        SortirovkaMassiva();
                        break;

                    case 4:
                        vihoda = Vihod();
                        break;

                    default:
                        SafeClear();
                        Console.WriteLine("Неизвестная команда, попробуйте ещё раз");
                        break;
                }

                if (!vihoda)
                {
                    Console.WriteLine("Нажмите любую клавишу, чтобы вернуться в меню...");
                    Console.ReadKey();
                }
            }

            SafeClear();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}