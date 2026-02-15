
namespace AssignmentDay07
{

    // Question: What are the benefits of default implementations in interfaces introduced in C# 8.0?  
    
    public class Circle : IShape
    {
        public int R { get; set; }
        public Circle(int r)
        {
            R = r;
        }
        public int Area => (int)3.14 * (R * R) ;

        public void Draw()
        {
            Console.WriteLine("Draw Circle Wiht R " + R);
        }

        public static void Implment()
        {
            IShape cr = new Circle(8);
            cr.PrintDetails();
        }
    }
}
