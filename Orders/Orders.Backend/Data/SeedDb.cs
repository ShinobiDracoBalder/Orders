using Microsoft.EntityFrameworkCore;
using Orders.Backend.Services;
using Orders.Shared.Entites;
using Orders.Shared.Responses;

namespace Orders.Backend.Data
{
    public class SeedDb
    {
        private readonly DataContext _dataContext;
        //private readonly IApiService _apiService;
        //private readonly IApiVerificationService _apiVerificationService;

        public SeedDb(DataContext dataContext/*, IApiService apiService, IApiVerificationService apiVerificationService*/)
        {
            _dataContext = dataContext;
            //_apiService = apiService;
            //_apiVerificationService = apiVerificationService;
        }
        public async Task SeedAsync()
        {
            await _dataContext.Database.EnsureCreatedAsync();
            await CheckCountriesFullAsync();
            await CheckCategoriesAsync();
        }
        private async Task CheckCountriesFullAsync()
        {
            if (!_dataContext.Countries.Any())
            {
                var countriesSQLScript = File.ReadAllText("Data\\CountriesStatesCitiesFull.sql");
                await _dataContext.Database.ExecuteSqlRawAsync(countriesSQLScript);
            }
        }
        private async Task CheckCategoriesAsync()
        {
            if (!_dataContext.Categories.Any())
            {
                _dataContext.Categories.Add(new Category { Name = "Apple" });
                _dataContext.Categories.Add(new Category { Name = "Autos" });
                _dataContext.Categories.Add(new Category { Name = "Belleza" });
                _dataContext.Categories.Add(new Category { Name = "Calzado" });
                _dataContext.Categories.Add(new Category { Name = "Comida" });
                _dataContext.Categories.Add(new Category { Name = "Cosmeticos" });
                _dataContext.Categories.Add(new Category { Name = "Deportes" });
                _dataContext.Categories.Add(new Category { Name = "Erótica" });
                _dataContext.Categories.Add(new Category { Name = "Ferreteria" });
                _dataContext.Categories.Add(new Category { Name = "Gamer" });
                _dataContext.Categories.Add(new Category { Name = "Hogar" });
                _dataContext.Categories.Add(new Category { Name = "Jardín" });
                _dataContext.Categories.Add(new Category { Name = "Jugetes" });
                _dataContext.Categories.Add(new Category { Name = "Lenceria" });
                _dataContext.Categories.Add(new Category { Name = "Mascotas" });
                _dataContext.Categories.Add(new Category { Name = "Nutrición" });
                _dataContext.Categories.Add(new Category { Name = "Ropa" });
                _dataContext.Categories.Add(new Category { Name = "Tecnología" });
                await _dataContext.SaveChangesAsync();
            }
        }

    //private async Task CheckCountriesAsync()
    //    {
    //        if (await _apiVerificationService.IsApiActiveAsync())
    //        {
    //            if (!_dataContext.Countries.Any())
    //            {
    //                GenericResponse responseCountries = await _apiService.GetListAsync<CountryResponse>("/v1", "/countries");
    //                if (responseCountries.IsSuccess)
    //                {
    //                    List<CountryResponse> countries = (List<CountryResponse>)responseCountries.Result!;
    //                    foreach (CountryResponse countryResponse in countries)
    //                    {
    //                        Country? country = await _dataContext.Countries!.FirstOrDefaultAsync(c => c.Name == countryResponse.Name!)!;
    //                        if (country == null)
    //                        {
    //                            country = new() { Name = countryResponse.Name!, Iso2 = countryResponse.Iso2!, PhoneCode = countryResponse.PhoneCode!, States = new List<State>() };
    //                            GenericResponse responseStates = await _apiService.GetListAsync<StateResponse>("/v1", $"/countries/{countryResponse.Iso2}/states");
    //                            if (responseStates.IsSuccess)
    //                            {
    //                                List<StateResponse> states = (List<StateResponse>)responseStates.Result!;
    //                                foreach (StateResponse stateResponse in states!)
    //                                {
    //                                    State state = country.States!.FirstOrDefault(s => s.Name == stateResponse.Name!)!;
    //                                    if (state == null)
    //                                    {
    //                                        state = new() { Name = stateResponse.Name!, Cities = new List<City>() };
    //                                        GenericResponse responseCities = await _apiService.GetListAsync<CityResponse>("/v1", $"/countries/{countryResponse.Iso2}/states/{stateResponse.Iso2}/cities");
    //                                        if (responseCities.IsSuccess)
    //                                        {
    //                                            List<CityResponse> cities = (List<CityResponse>)responseCities.Result!;
    //                                            foreach (CityResponse cityResponse in cities)
    //                                            {
    //                                                if (cityResponse.Name == "Mosfellsbær" || cityResponse.Name == "Șăulița")
    //                                                {
    //                                                    continue;
    //                                                }
    //                                                City city = state.Cities!.FirstOrDefault(c => c.Name == cityResponse.Name!)!;
    //                                                if (city == null)
    //                                                {
    //                                                    state.Cities.Add(new City() { Name = cityResponse.Name! });
    //                                                }
    //                                            }
    //                                        }
    //                                        if (state.CitiesNumber > 0)
    //                                        {
    //                                            country.States.Add(state);
    //                                        }
    //                                    }
    //                                }
    //                            }
    //                            if (country.StatesNumber > 0)
    //                            {
    //                                _dataContext.Countries.Add(country);
    //                                await _dataContext.SaveChangesAsync();
    //                            }
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //    }
    }
}
