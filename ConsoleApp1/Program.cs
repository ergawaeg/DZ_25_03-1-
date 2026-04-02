namespace Sp
{
    class Abc
    {
        public void Exercise(string mode)
        {
            if (mode == "1")
            {
                UInt32 A = 0;
                UInt32 B = 0;
                UInt32 C = 0;
                Console.WriteLine("напишите целые положительные числа, ширину и высоту прямоугольника");
                A = Convert.ToUInt32(Console.ReadLine());
                B = Convert.ToUInt32(Console.ReadLine());
                Console.WriteLine("напишите целое положительное числo, сторону квадрата");
                C = Convert.ToUInt32(Console.ReadLine());
                if ((A * B) / (C * C) == 0)
                {
                    Console.WriteLine("ошибка, в прямоугольник не помещаеться ни одного квадрата");
                }
                else
                {
                    Console.Write("количество квадратов, размещенных на прямоугольнике - ");
                    Console.WriteLine((A * B) / (C * C));
                    Console.Write("не занятая площадь - ");
                    Console.WriteLine((A * B) - ((C * C) * ((A * B) / (C * C))));
                }
            }
            else if (mode == "2")
            {
                double P = 0.0;
                double S = 10000.0;
                int K = 0;
                Console.Write("введите месячный процент процент по вкладу - ");
                P = Convert.ToDouble(Console.ReadLine());
                for (; S <= 11000; K++)
                {
                    S += (S / 100) * P;
                }
                Console.Write("количество месяцев - ");
                Console.WriteLine(K);
                Console.Write("итоговый размер вклада - ");
                Console.WriteLine(Math.Round(S, 2));
            }
            else if (mode == "3")
            {
                UInt32 A = 0;
                UInt32 B = 0;
                Console.WriteLine("введите целые положительные числа A и B (A < B)");
                A = Convert.ToUInt32(Console.ReadLine());
                B = Convert.ToUInt32(Console.ReadLine());
                for (; A <= B; A++)
                {
                    for (int i = 0; i < A; i++)
                    {
                        Console.Write(A);
                        Console.Write(" ");
                    }
                    Console.WriteLine();
                }
            }
            else
            {
                UInt32 N = 0;
                Console.WriteLine("введите целое число большее 0");
                N = Convert.ToUInt32(Console.ReadLine());
                while (N > 0)
                {
                    Console.Write(N % 10);
                    N /= 10;
                }
                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            var abc = new Abc();
            string choose = "0";
            while (true)
            {
                Console.WriteLine("выбирите номер задачи 1 - 4, или 0 чтобы выйти");
                choose = Console.ReadLine();
                if (choose == "1" || choose == "2" || choose == "3" || choose == "4")
                {
                    abc.Exercise(choose);
                }
                else if (choose == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("неверный ввод");
                }
            }
        }
    }
}