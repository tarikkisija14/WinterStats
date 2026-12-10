using Microsoft.AspNetCore.Mvc;
using WinterStats.Controllers.Base;
using WinterStats.Model.Requests;
using WinterStats.Model.Responses;
using WinterStats.Services.Services;

namespace WinterStats.Controllers;

[Route("api/countries")]
public class CountriesController
    : BaseController<CountryResponse, CountrySearchObject, CountryInsertRequest, CountryUpdateRequest>
{
    public CountriesController(ICountryService service) : base(service) { }
}
