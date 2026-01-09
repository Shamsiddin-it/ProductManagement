using Dapper;
using WebApi.Data;
using WebApi.Interfaces;
using WebApi.Responses;
using WebApi.Enities;
using System.Net;
using System.Net.Quic;

namespace WebApi.Services;

public class AttributeService(ApplicationDbContext applicationDbContext): IAttributeService
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    public async Task<Response<string>> AddAttributeAsync(Attribut attribute)
    {
        using var conn = _dbContext.Connection();
        var query = "insert into attributes(name) values(@name)";
        var res = await conn.ExecuteAsync(query, new{name=attribute.Name});
        return res==0
        ? new Response<string>(HttpStatusCode.InternalServerError, "something went wrong")
        : new Response<string>(HttpStatusCode.OK, "added successfully");
    }

    public async Task<Response<string>> DeleteAsync(int attributeId)
    {
        using var conn = _dbContext.Connection();
        var query = "delete from attributes where id=@attrid";
        var res = await conn.ExecuteAsync(query, new {attrid = attributeId});
        return res == 0
        ? new Response<string>(HttpStatusCode.InternalServerError, "something went wrong")
        : new Response<string>(HttpStatusCode.OK, "Deleted successfully!");
    }

    public async Task<Response<Attribut>> GetAttributeByIdAsync(int attributeId)
    {
        using var conn = _dbContext.Connection();
        var query = "select * from attributes where id = @attrid";
        var res = await conn.QueryFirstOrDefaultAsync<Attribut>(query);
        return res==null
        ? new Response<Attribut>(HttpStatusCode.InternalServerError, "not found")
        : new Response<Attribut>(HttpStatusCode.OK, "Found", res);
    }

    public async Task<List<Attribut>> GetAttributesAsync()
    {
        using var conn = _dbContext.Connection();
        var query = "select * from attributes";
        var res = await conn.QueryAsync<Attribut>(query);
        return res.ToList();
    }

    public async Task<Response<string>> UpdateAsync(Attribut attribute)
    {
        using var conn = _dbContext.Connection();
        var query = "update attributes set name=@name where id=@attrid";
        var res = await conn.ExecuteAsync(query, new {name = attribute.Name, attrid = attribute.Id});
        return res == 0
        ? new Response<string>(HttpStatusCode.InternalServerError, "something went wrong")
        : new Response<string>(HttpStatusCode.OK, "Updated successfully!");
    }

}
