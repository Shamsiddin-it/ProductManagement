using WebApi.Enities;
using WebApi.Responses;

namespace WebApi.Interfaces;

public interface IAttributeService
{
    Task<Response<string>> AddAttributeAsync(Attribut attribute);
    Task<List<Attribut>> GetAttributesAsync();
    Task<Response<Attribut>> GetAttributeByIdAsync(int attributeId);
    Task<Response<string>> UpdateAsync(Attribut attribute);
    Task<Response<string>> DeleteAsync(int attributeId);
}
