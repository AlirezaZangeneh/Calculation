using ResultPattern.InOut.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc;
using ResultPattern.InOut.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc;
using ResultPattern.InOut.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc;
using ResultPattern.InOut.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc.MathValidatorCalc;
using System;
using System.Linq;

namespace ResultPattern;

public struct Result<T>
{
    public T Value { get; }
    public bool IsSuccess { get; }
    public bool IsFailure { get => !IsSuccess; }

    private Result(T value, bool isSuccess)
    {
        Value = value;
        IsSuccess = isSuccess;
    }
    public static Result<T> Success(T value) => new Result<T>(value, true);
    public static Result<T> Failure() => new Result<T>(default(T)!, false);
}
using ResultPattern;
namespace InOut;

public static class InPutOutPut
{
    public static int GetIntegerNumber()
    {
        bool isValid = false;
        int number = 0;
        do
        {
            string? input = Console.ReadLine();
            isValid = int.TryParse(input, out number);
        }
        while (!isValid);
        return number;

    }
    private static Result<int> GetUnsignedIntegerNumber()
    {
        bool isValid = false;
        int number = 0;

        string? input = Console.ReadLine();
        isValid = input?.All(char.IsDigit) ?? false;
        number = isValid ? int.Parse(input ?? "0") : 0;
        if (isValid)
        {
            return Result<int>.Success(number);
        }
        else
        {
            return Result<int>.Failure();
        }
    }
    private static int GetUnsignedIntegerNumberWithException()
    {
        bool isValid = false;
        int number = 0;

        string? input = Console.ReadLine();
        isValid = input?.All(char.IsDigit) ?? false;
        number = isValid ? int.Parse(input ?? "0") : 0;
        if (isValid)
        {
            return number;
        }
        else
        {
            throw new ArgumentException("Enter a number");
        }
    }
    public static int ForceGetUnsignedIntegerNumber()
    {
        Result<int> result = Result<int>.Failure();
        do
        {
            result = GetUnsignedIntegerNumber();
            if (result.IsFailure)
            {
                Console.WriteLine("Wrong number! Try again");
            }
        }
        while (result.IsFailure);
        return result.Value;
    }
    public static int ForceGetUnsignedIntegerNumberWithException()
    {
        int result = 0;
        bool isValid = false;
        do
        {
            try
            {
                isValid = false;
                result = GetUnsignedIntegerNumberWithException();
            }
            catch (ArgumentException)
            {
                isValid = true;
                Console.WriteLine("Wrong number! Try again");
            }
            catch (Exception ex)
            {
                isValid = true;
                Console.WriteLine("Exception occured " + ex);
            }

        }
        while (isValid);
        return result;
    }

    public static void PrintByValue<T>(T value, string message, bool condition = true)
    {
        Console.Write($"{value}: {message} " + (condition ? "- " : ""));
    }
    public static void PrintByCondition(bool isValid, string message, bool condition = true)
    {
        Console.Write("Is " + (isValid ? " " : "not ") + message + (condition ? " - " : " "));
    }
}
namespace MathValidatorCalc;

public static class AgreeGetCalculator
{
    public static bool IsOdd(int number) => number % 2 != 0;
    public static bool IsEven(int number) => !IsOdd(number);
    public static bool IsPrime(int number)
    {
        if (number < 1000)
            return PrimeCalculator.IsValid(number);
        else
            return PrimeCalculatorPro.IsValid(number);
    }
    public static bool IsPalindrom(int number) =>
        PalindromCalculator.IsValid(number);
    public static bool IsCompleteNumber(int number) =>
        CompleteNumberCalculator.IsValid(number);

}
namespace MathValidatorCalc;

public interface CalculationValidity
{
    static abstract bool IsValid(int number);

}
namespace MathValidatorCalc;

internal class CompleteNumberCalculator : CalculationValidity
{
    public static bool IsValid(int number)
    {
        if (number <= 1) return false;
        int sum = 0;
        for (int i = 1; i <= number / 2; i++)
        {
            if (number % i == 0)
                sum += i;
        }
        return sum == number;
    }
}
namespace MathValidatorCalc;

internal class OddCalculator : CalculationValidity
{
    public static bool IsValid(int number) => number % 2 != 0;
}
namespace MathValidatorCalc;

internal class PalindromCalculator : CalculationValidity
{
    public static bool IsValid(int number)
    {
        string s = number.ToString();
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        string rev = new string(arr);

        return s == rev;
    }
}
namespace MathValidatorCalc;

internal class PrimeCalculator : CalculationValidity
{
    public static bool IsValid(int number)
    {
        if (number <= 1) return false;

        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
                return false;
        }
        return true;
    }
}
namespace MathValidatorCalc;

internal class PrimeCalculatorPro : CalculationValidity
{
    public static bool IsValid(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        int i = 3;
        while (i * i <= number)
        {
            if (number % i == 0)
            {
                return false;
            }
            i += 2;
        }
        return true;
    }
}
