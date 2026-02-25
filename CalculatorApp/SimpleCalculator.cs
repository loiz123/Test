namespace CalculatorApp;

public class SimpleCalculator
{
    public double Add(double a, double b) => a + b;

    public double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Không thể chia cho số 0.");
        return a / b;
    }
}
