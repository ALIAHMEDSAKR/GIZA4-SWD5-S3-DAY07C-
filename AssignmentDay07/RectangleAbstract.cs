
namespace AssignmentDay07
{
    public class RectangleAbstract
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double w, double h)
        {
            Width = w;
            Height = h;
        }

        // Overriding the virtual method (Optional, but we are doing it here)
        public override void Draw()
        {
            Console.WriteLine($"Drawing a Rectangle of size {Width}x{Height}");
        }

        // Implementing the abstract method (Mandatory)
        public override double CalculateArea()
        {
            return Width * Height;
        }
    }
}
