namespace Task1;

public class Circle : Figure
{
    public double Radius { get; }

    public Circle(double radius)
    {
        if (double.IsNaN(radius) || radius <= 0)
        {
            throw new ArgumentException("Radius must be positive.");
        }

        Radius = radius;
    }

    public override double Area()
    {
        return Math.PI * Radius * Radius;
    }
}
