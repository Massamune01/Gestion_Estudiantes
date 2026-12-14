namespace Domain;

public sealed class OperationResult
{
    private OperationResult(string message, bool success, dynamic? data)
    {
        this.message = message;
        this.success = success;
        this.data = data;
    }

    public string message { get; set; }
    public bool success { get; set; }
    public dynamic? data { get; set; }

    public static OperationResult Exito(string message, dynamic? data = null) => new(message, true, data);

    public static OperationResult Error(string message, dynamic? data = null) => new(message, false, data);
}
