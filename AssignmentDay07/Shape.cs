
namespace AssignmentDay07
{
    public abstract class Shape
    {
        // Virtual method: Has a default implementation, can be overridden
        public virtual void Draw()
        {
            Console.WriteLine("Drawing Shape");
        }

        // Abstract method: No implementation, MUST be overridden
        public abstract double CalculateArea();
    }
}
