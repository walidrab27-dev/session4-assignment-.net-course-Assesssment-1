namespace Assessment_1;

class Program
{
    struct Point
    {
        public int x;
        public int y;
    }
    static void CalculateDistance()
    {
        Point p1, p2;
        p1.x = 4;
        p1.y = 2;
        p2.x = 5;
        p2.y = 6;
        double distance = Math.Sqrt(Math.Pow((p2.x - p1.x), 2) + Math.Pow((p2.y - p1.y), 2));
        Console.WriteLine(distance);
    }
    static void Main(string[] args)
    {
        CalculateDistance();
    }
}
