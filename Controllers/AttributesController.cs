using Microsoft.AspNetCore.Mvc;
using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttributesController(IAttributeService attributeService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Attribut>> GetCategoriesAsync()
    {
        return await attributeService.GetAttributesAsync();
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(Attribut Attribut)
    {
        return await attributeService.AddAttributeAsync(Attribut);
    }
}
