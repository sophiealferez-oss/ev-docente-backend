
using System.Linq.Expressions;

namespace Domain.Specifications;

public class BaseSpecification<T> : ISpecification<T>
{
    public BaseSpecification(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }

    public Expression<Func<T, bool>> Criteria { get; }
    public List<Expression<Func<T, object>>> Includes { get; } = new List<Expression<Func<T, object>>>();
    public Expression<Func<T, object>>? OrderBy { get; private set; }
    public Expression<Func<T, object>>? OrderByDescending { get; private set; }
    public int Take { get; private set; }
    public int Skip { get; private set; }
    public bool IsPagingEnabled { get; private set; }

    public void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    public void AddOrderBy(Expression<Func<T, object>> orderByExpression)
    {
        OrderBy = orderByExpression;
    }

    public void AddOrderByDescending(Expression<Func<T, object>> orderByDescendingExpression)
    {
        OrderByDescending = orderByDescendingExpression;
    }

    public void ApplyPaging(int skip, int take)
    {
        Skip = skip;
        Take = take;
        IsPagingEnabled = true;
    }

    public void ApplyOrderBy<TKey>(Expression<Func<T, TKey>> orderByExpression)
    {
        OrderBy = orderByExpression as Expression<Func<T, object>>;
    }

    public Expression<Func<T, object>>? OrderByExpression => OrderBy;

    public IOrderedQueryable<T> OrderDirection(IQueryable<T> query)
    {
        if (OrderBy != null)
        {
            return query.OrderBy(OrderBy);
        }
        else if (OrderByDescending != null)
        {
            return query.OrderByDescending(OrderByDescending);
        }

        return query.OrderBy(x => x);
    }
}
