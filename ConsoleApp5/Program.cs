using System;
using ConsoleApp5.Models;
using ConsoleApp5.Services;

namespace ConsoleApp5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("計算アプリへようこそ！");

            while (true)
            {
                int op1 = ReadInt("1つ目の数字を入力してください:");
                int op2 = ReadInt("2つ目の数字を入力してください:");

                var request = new CalculationRequest(op1, op2);
                var service = new CalculatorService();

                Console.WriteLine($"{op1} + {op2} = {service.Add(request)}");
                Console.WriteLine($"{op1} - {op2} = {service.Subtract(request)}");
                Console.WriteLine($"{op1} * {op2} = {service.Multiply(request)}");

                try
                {
                    Console.WriteLine($"{op1} / {op2} = {service.Divide(request)}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine(ex.Message);
                }


                Console.WriteLine("終了するには Space、次の計算には Enter を押してください。");

                // キー入力を1つだけ受け取る（引数trueで画面に文字を表示させない）
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine("Enterキーが押されました！");
                    continue;
                }
                else if (keyInfo.Key == ConsoleKey.Spacebar)
                {
                    Console.WriteLine("スペースキーが押されました！");
                    break;
                }
                else
                {
                    Console.WriteLine($"その他のキー（{keyInfo.Key}）が押されました。");
                    break;
                }
            }
        }

        static int ReadInt(string message)
        {
            int result;
            string? input;

            do
            {
                Console.WriteLine(message);
                input = Console.ReadLine();

                if (!int.TryParse(input, out result))
                {
                    Console.WriteLine("数字を正しく入力してください。");
                }
            } while (!int.TryParse(input, out result));

            return result;
        }
    }
}
