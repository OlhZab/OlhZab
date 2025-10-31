using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            TriangleChecker a = new TriangleChecker();
            a.vvod();

            a.is_triangle();

            Console.ReadKey();

        }
    }
}
class TriangleChecker
{
    public float cuta;
    public float cutb;
    public float cutc;

    public void vvod()
    {
        Console.WriteLine("Введите 1-ый отрезок ");
        cuta = Convert.ToSingle(Console.ReadLine());
        Console.WriteLine("Введите 2-ый отрезок  ");
        cutb = Convert.ToSingle(Console.ReadLine());
        Console.WriteLine("Введите 3-ый отрезок  ");
        cutc = Convert.ToSingle(Console.ReadLine());
    }
    public void is_triangle()
    {
        if (cuta > 0 && cutb > 0 && cutc > 0)
        {
            if (cuta + cutb > cutc && cuta + cutc > cutb && cutb + cutc > cuta)
                Console.WriteLine("Ура, можно построить треугольник! И это уже новые изменение в программе, соответственно шаг 9");
            else 
                 Console.WriteLine("Жаль, но из этого треугольник не сделать И это уже новые изменение в программе, соответственно шаг 9"); }
            else 
            {
                Console.WriteLine("С отрицательными числами ничего не выйдет. Нужно вводить только положительные числа! И это уже новые изменение в программе, соответственно шаг 6");

            }
        }
    }



