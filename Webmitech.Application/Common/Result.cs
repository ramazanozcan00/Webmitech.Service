namespace Webmitech.Application.Common;

// Tüm cevaplarımızı saracağımız standart paket
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? ErrorMessage { get; }

    private Result(bool isSuccess, T? value, string? errorMessage)
    {
        IsSuccess = isSuccess;
        Value = value;
        ErrorMessage = errorMessage;
    }

    // Başarılı durumlar için
    public static Result<T> Success(T value) => new(true, value, null);

    // Hatalı durumlar için
    public static Result<T> Failure(string errorMessage) => new(false, default, errorMessage);
}