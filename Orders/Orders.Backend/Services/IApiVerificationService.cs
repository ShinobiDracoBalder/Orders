namespace Orders.Backend.Services
{
    public interface IApiVerificationService
    {
        Task<bool> IsApiActiveAsync();
    }
}
