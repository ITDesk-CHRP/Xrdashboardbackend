namespace Vrms.Common.Error.Result;

public class Error
{
    public string Code { get; }
    public string Message { get; }
    public static readonly Error None = new Error(string.Empty, string.Empty);

    public Error(string code, string message)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Message = message ?? throw new ArgumentNullException(nameof(message));
    }


}



