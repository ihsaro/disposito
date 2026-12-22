using System.Linq.Expressions;
using Disposito.Domain.Architecture.Specification.Interfaces;

namespace Disposito.Domain.Architecture.Specification;

public class Specification<T> : ISpecification<T>
{
    public Expression<Func<T, bool>>? Criteria { get; set; }
    public List<Expression<Func<T, object>>> Includes { get; set; } = [];
    public List<string> IncludeStrings { get; set; } = [];
}
