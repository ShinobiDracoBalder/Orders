using Orders.Shared.Responses;

namespace Orders.Backend.Services
{
    public interface IApiService
    {
        Task<GenericResponse> GetListAsync<T>(string servicePrefix, string controller);
    }
}
