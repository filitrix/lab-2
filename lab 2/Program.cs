using System;

public class LogicExpressions
{
    public static void Main(string[] args)
    {
        // a) (-(x*y < 0)) && (y > x) при x=2, y=1;
        double x1 = 2;
        double y1 = 1;
        bool expressionA = !((x1 * y1) < 0) && (y1 > x1);
        Console.WriteLine($"Результат выражения a: {expressionA}");

        // б) (x >= 2) || (y*y != 5) при x=2, y=-2.
        double x2 = 2;
        double y2 = -2;
        bool expressionB = (x2 >= 2) || (y2 * y2 != 5);
        Console.WriteLine($"Результат выражения б: {expressionB}");
    }
}