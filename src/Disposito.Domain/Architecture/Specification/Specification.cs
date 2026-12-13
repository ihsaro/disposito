using System.Linq.Expressions;

namespace Disposito.Domain.Architecture.Specification;

public class Specification<T> : ISpecification<T>
{
    public Expression<Func<T, bool>>? Criteria { get; set; }
    public List<Expression<Func<T, object>>> Includes { get; set; } = [];
    public List<string> IncludeStrings { get; set; } = [];
}
