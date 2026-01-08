using System.Net;
using System.Net.Quic;
using Dapper;
using Microsoft.AspNetCore.Mvc.Routing;
using Npgsql;
using WebApi.Data;
using WebApi.Enities;
using WebApi.Interfaces;
using WebApi.Responses;

namespace WebApi.Services;

public class CategoryService(ApplicationDbContext applicationDbContext): ICategoryService
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    public async Task<Response<string>> AddCategoryAsync(Category category)
    {
        using var conn = _dbContext.Connection();
        var query = "insert into categories(name, parentcategoryid) values(@name, @parentcategoryid)";
        var res = await conn.ExecuteAsync(query, new {name = category.Name, parentcategoryid=category.ParentCategoryId});
        return res==0
        ? new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong!")
        : new Response<string>(HttpStatusCode.OK, "Category added successfully!");
    }

    public Task<Response<string>> DeleteAsync(int categoryId)
    {
        throw new NotImplementedException();
    }

    public async Task<Response<Category>> GetCategoryByIdAsync(int categoryId)
    {
        using var conn = _dbContext.Connection();
        var query = "select * from categories where parentcategoryid=@parentcategoryid";
        var res = await conn.QueryAsync<Category>(query, new{parentcategoryid=categoryId});
        return new Response<Category>(HttpStatusCode.OK, "The data: ", res.ToList());
    }

    public async Task<List<Category>> GetCategorysAsync()
    {
        using var conn = _dbContext.Connection();
        var query = "select * from categories";
        var res = await conn.QueryAsync<Category>(query);
        return res.ToList();
    }

    public Task<Response<string>> UpdateAsync(Category category)
    {
        throw new NotImplementedException();
    }

}
