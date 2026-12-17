namespace ExceptionHandling;

public class Calculator
{
    public double Add(double number1, double number2)
    {
        return number1 + number2;
    }

    /// <summary>
    /// Subtracts a number from another.
    /// </summary>
    /// <param name="number1">The Subtrahend.</param>
    /// <param name="number2">The Minuend (oder so)</param>
    /// <returns>The difference</returns>
    public double Subtract(double number1, double number2)
    {
        return number1 - number2;
    }

    public double Multiply(double number1, double number2)
    {
        return number1 * number2;
    }

    /// <summary>
    /// Divides one number by another.
    /// </summary>
    /// <param name="number1">The dividend.</param>
    /// <param name="number2">The divisor.</param>
    /// <returns>The quotient of number1 divided by number2.</returns>
    /// <exception cref="DivideByZeroException">number2 is zero.</exception>
    public double Divide(double number1, double number2)
    {
        if (number2 == 0)
        {
            throw new DivideByZeroException("Division durch null ist nicht erlaubt.");
        }

        return number1 / number2;
    }

    public double Sqr(double number)
    {
        return Math.Sqrt(number);
    }
}
