using System.Linq.Expressions;

namespace Domain.Extensions;

public static class ExpressionExtensions
{
    public static Expression<Func<T, bool>> Not<T>(
        this Expression<Func<T, bool>> expression)
    {
        var parameter = Expression.Parameter(typeof(T));
        var visitor = new ReplaceParameterVisitor(expression.Parameters[0], parameter);
        var body = visitor.Visit(expression.Body)!;

        return Expression.Lambda<Func<T, bool>>(Expression.Not(body), parameter);
    }

    public static Expression<Func<T, bool>> And<T>(
        this Expression<Func<T, bool>> left,
        Expression<Func<T, bool>> right)
    {
        var parameter = Expression.Parameter(typeof(T));
        var leftVisitor = new ReplaceParameterVisitor(left.Parameters[0], parameter);
        var rightVisitor = new ReplaceParameterVisitor(right.Parameters[0], parameter);

        var leftBody = leftVisitor.Visit(left.Body)!;
        var rightBody = rightVisitor.Visit(right.Body)!;

        return Expression.Lambda<Func<T, bool>>(
            Expression.AndAlso(leftBody, rightBody),
            parameter);
    }

    public static Expression<Func<T, bool>> Or<T>(
        this Expression<Func<T, bool>> left,
        Expression<Func<T, bool>> right)
    {
        var parameter = Expression.Parameter(typeof(T));
        var leftVisitor = new ReplaceParameterVisitor(left.Parameters[0], parameter);
        var rightVisitor = new ReplaceParameterVisitor(right.Parameters[0], parameter);

        var leftBody = leftVisitor.Visit(left.Body)!;
        var rightBody = rightVisitor.Visit(right.Body)!;

        return Expression.Lambda<Func<T, bool>>(
            Expression.OrElse(leftBody, rightBody),
            parameter);
    }

    public static Expression<Func<T, bool>> ApplyStateFilter<T>(
        this Expression<Func<T, bool>> predicate,
        string? state,
        Expression<Func<T, bool>> isDeletedExpression)
    {
        var normalizedState = state?.Trim().ToLowerInvariant();

        return normalizedState switch
        {
            "deleted" => predicate.And(isDeletedExpression),
            "all" => predicate,
            _ => predicate.And(isDeletedExpression.Not())
        };
    }

    private sealed class ReplaceParameterVisitor : ExpressionVisitor
    {
        private readonly ParameterExpression _source;
        private readonly ParameterExpression _target;

        public ReplaceParameterVisitor(ParameterExpression source, ParameterExpression target)
        {
            _source = source;
            _target = target;
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            return node == _source ? _target : base.VisitParameter(node);
        }
    }
}

