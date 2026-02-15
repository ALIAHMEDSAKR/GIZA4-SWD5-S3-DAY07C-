namespace AssignmentDay07
{
    interface IShape 
    {
        public int Area { get; }
        public void Draw();

        // Default implementation of PrintDetails()
        public void PrintDetails()
        {
            Console.WriteLine($"Shape Area: {Area}");
        }
    }
}
