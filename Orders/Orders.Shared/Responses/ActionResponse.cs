namespace Orders.Shared.Responses;

public class ActionResponse<T>
{
    public bool WasSuccess { get; set; }
    public string? Message { get; set; }
    /// <summary>
    /// Código de estado HTTP (por ejemplo, 200, 400, 404). int statusCode = (int)response.StatusCode;
    /// </summary>
    public int StatusCode { get; set; }
    public T? Result { get; set; }
    public int? TotalPages { get; set; } = 0; // 👈 nuevo campo
}
