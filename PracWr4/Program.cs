using System;

namespace PracWr4
{
    // Узагальнений інтерфейс
    interface IFigure<T>
    {
        void Input();                     // введення даних
        void Output();                    // виведення даних
        double Area();                    // площа
        double Perimeter();               // периметр
        bool IsEqual(IFigure<T> other);   // порівняння
    }

    // Узагальнений клас квадрат
    class TSquare<T> : IFigure<T> where T : struct, IConvertible
    {
        private T side;

        public TSquare() { side = default(T); }
        public TSquare(T s) { side = s; }

        public void Input()
        {
            Console.Write("Введіть довжину сторони квадрата: ");
            string str = Console.ReadLine();
            side = (T)Convert.ChangeType(str, typeof(T));
        }

        public void Output()
        {
            Console.WriteLine($"Сторона квадрата = {side}");
        }

        public double Area()
        {
            double s = Convert.ToDouble(side);
            return s * s;
        }

        public double Perimeter()
        {
            double s = Convert.ToDouble(side);
            return 4 * s;
        }

        public bool IsEqual(IFigure<T> other)
        {
            TSquare<T> sq = (TSquare<T>)other;
            return side.Equals(sq.side);
        }

        // Оператор +
        public static TSquare<T> operator +(TSquare<T> a, TSquare<T> b)
        {
            double sum = Convert.ToDouble(a.side) + Convert.ToDouble(b.side);
            return new TSquare<T>((T)Convert.ChangeType(sum, typeof(T)));
        }

        // Оператор -
        public static TSquare<T> operator -(TSquare<T> a, TSquare<T> b)
        {
            double diff = Convert.ToDouble(a.side) - Convert.ToDouble(b.side);
            return new TSquare<T>((T)Convert.ChangeType(diff, typeof(T)));
        }

        // Оператор *
        public static TSquare<T> operator *(TSquare<T> a, double k)
        {
            double res = Convert.ToDouble(a.side) * k;
            return new TSquare<T>((T)Convert.ChangeType(res, typeof(T)));
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            IFigure<double> q1 = new TSquare<double>();
            IFigure<double> q2 = new TSquare<double>();

            Console.WriteLine("Введення даних для квадратів:");
            q1.Input();
            q2.Input();

            Console.WriteLine("\n--- Результати ---");
            Console.Write("Квадрат 1: ");
            q1.Output();
            Console.WriteLine($"Площа = {q1.Area():F2}, Периметр = {q1.Perimeter():F2}");

            Console.Write("Квадрат 2: ");
            q2.Output();
            Console.WriteLine($"Площа = {q2.Area():F2}, Периметр = {q2.Perimeter():F2}");

            Console.WriteLine($"\nЧи рівні квадрати? {q1.IsEqual(q2)}");

            TSquare<double> s1 = (TSquare<double>)q1;
            TSquare<double> s2 = (TSquare<double>)q2;

            TSquare<double> s3 = s1 + s2;
            TSquare<double> s4 = s1 - s2;
            TSquare<double> s5 = s1 * 2;

            Console.WriteLine("\n--- Результати операцій ---");
            Console.Write("q1 + q2: "); s3.Output();
            Console.Write("q1 - q2: "); s4.Output();
            Console.Write("q1 * 2: "); s5.Output();

            Console.ReadKey();
        }
    }
}
