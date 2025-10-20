using System.Linq.Expressions;

namespace RestaurantMVC251002.Models;
public class QueryOptions<T> where T : class
{
    public Expression<Func<T, object>> OrderBy { get; set; } = null!;
    public Expression<Func<T, bool>> Where { get; set; } = null!;

    private string[] includes = [];
    public string Includes
    {
        set => includes = value.Replace(" ", "").Split(',');
    }
    public string[] GetIncludes() => includes;

    public bool HasOrderBy => OrderBy != null;
    public bool HasWhere => Where != null;
}