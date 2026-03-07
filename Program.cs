using GraphObject;
namespace lab9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle circle = new Circle("red");
            Line line = new Line("blue");
            Point point = new Point("yellow");

            circle.Scale(20);

            Shape[] shapes = [line, point, circle];

            Scene scene = new Scene(shapes);

            foreach (Shape shape in shapes)
            {
                if (shape is Line l)
                {
                    shape.Draw();
                    l.MoveBy(5);
                }
                shape.Draw();
            }
        }
    }
}
