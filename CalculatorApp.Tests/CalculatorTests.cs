using Xunit;
using CalculatorApp;

namespace CalculatorApp.Tests;

public class CalculatorTests
{
    private readonly SimpleCalculator _calc = new SimpleCalculator();

    [Fact] // Một test case đơn lẻ
    public void Add_TwoNumbers_ReturnsSum()
    {
        // 1. Arrange (Chuẩn bị dữ liệu)
        double a = 10;
        double b = 20;

        // 2. Act (Thực hiện hành động)
        double result = _calc.Add(a, b);

        // 3. Assert (Kiểm tra kết quả)
        Assert.Equal(30, result);
    }

    [Theory] // Kiểm thử với nhiều bộ dữ liệu
    [InlineData(10, 2, 5)]
    [InlineData(9, 3, 3)]
    [InlineData(0, 5, 0)]
    public void Divide_ValidNumbers_ReturnsCorrectQuotient(double a, double b, double expected)
    {
        // Act
        double result = _calc.Divide(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Divide_ByZero_ThrowsException()
    {
        // Act & Assert (Kiểm tra xem có ném ra lỗi đúng kỳ vọng không)
        Assert.Throws<DivideByZeroException>(() => _calc.Divide(10, 0));
    }
}
