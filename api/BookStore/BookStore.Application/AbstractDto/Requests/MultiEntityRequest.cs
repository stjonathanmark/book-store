using BookStore.Application.Data;
using BookStore.Domain.Books.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Collections;
using System.Text;

namespace BookStore.Application.AbstractDto.Requests;

//TODO: Remove all unused members when all application requirements have been met.
public abstract class MultiEntityRequest<TResponse> : BaseRequest<TResponse>
{
    protected List<string> includes = [];
    protected Dictionary<string, OrderByDirection> orderBys = [];
    protected List<string> filters = [];
    protected bool allParenthesisClosed = true;
    protected int numberOfOpenParenthesis = 0;
    protected int maximumNumberOfPageLinks = 9;

    public IEnumerable<string> Includes => includes;

    public string OrderBy => orderBys.Count > 0 ? string.Join(", ", orderBys.Select(o => $"{o.Key} {o.Value}")) : string.Empty;

    public Dictionary<string, OrderByDirection> OrderBys { get => orderBys; set => orderBys = value; }

    public Dictionary<string, string> FilterOperators { get; set; } = [];

    public List<string> Filters { get => filters; set => filters = value; }

    public string Filter => GetFilterString();

    public int? PageNumber { get; set; }

    public int? PageSize { get; set; }

    public bool IsPagingEnabled => PageNumber.HasValue && PageSize.HasValue && MaximumNumberOfPageLinks > 0;

    public int? Skip => IsPagingEnabled ? (PageNumber!.Value - 1) * PageSize!.Value : null;

    public int? Take => IsPagingEnabled ? PageSize : null;

    public int MaximumNumberOfPageLinks { get => maximumNumberOfPageLinks; set => maximumNumberOfPageLinks = (value % 2 == 0) ? value - 1 : value; }

    public int MedianPage
    {
        get
        {
            if (maximumNumberOfPageLinks == 0)
                return 0;

            return (int)Math.Ceiling(maximumNumberOfPageLinks / 2.0);
        }
    }

    #region Loading Related Data

    public void AddInclude(string include)
    {
        if (!includes.Contains(include))
        {
            includes.Add(include);
        }
    }

    public void RemoveInclude(string include)
    {
        includes.Remove(include);
    }

    public void ClearIncludes()
    {
        includes.Clear();
    }

    #endregion

    #region Ordering Data

    public void AddOrderBy(string field, OrderByDirection direction)
    {
        orderBys.TryAdd(field, direction);
    }

    public void RemoveOrderBy(string field)
    {
        orderBys.Remove(field);
    }

    public void ClearOrderBys()
    {
        orderBys.Clear();
    }

    #endregion

    #region Filtering Data

    public void AddFilter<T>(LogicalOperator logicalOperator, string columnName, ComparisonOperator comparisonOperator, T value)
    {
        AddFilter(columnName, comparisonOperator, value, logicalOperator);
    }

    public void AddFilter<T>(LogicalOperator logicalOperator, Parenthesis parenthesis, string columnName, ComparisonOperator comparisonOperator, T value)
    {
        AddFilter(columnName, comparisonOperator, value, logicalOperator, parenthesis);
    }

    public void AddFilter<T>(LogicalOperator logicalOperator, string columnName, ComparisonOperator comparisonOperator, T value, Parenthesis parenthesis)
    {
        AddFilter(columnName, comparisonOperator, value, logicalOperator, parenthesis);
    }

    public void AddFilter<T>(string columnName, ComparisonOperator comparisonOperator, T value, LogicalOperator logicalOperator = LogicalOperator.None, Parenthesis parenthesis = Parenthesis.None)
    {
        var filterBuilder = new StringBuilder(filters.Count > 0 ? " " : string.Empty);

        // Append logical operator if needed
        if (logicalOperator != LogicalOperator.None)
        {
            var logicalOp = logicalOperator switch
            {
                LogicalOperator.AND => SearchOperators.And,
                LogicalOperator.AND_NOT => SearchOperators.AndNot,
                LogicalOperator.OR => SearchOperators.Or,
                LogicalOperator.NOT => SearchOperators.Not,
                _ => throw new NotSupportedException($"Logical operator '{logicalOperator}' is not supported.")
            };

            filterBuilder.Append($"{logicalOp} ");
        }

        // Append parenthesis if needed
        if (parenthesis == Parenthesis.Open)
        {
            filterBuilder.Append('(');
            allParenthesisClosed = false;
            numberOfOpenParenthesis++;
        }

        // Append column name and comparison operator
        var comparisonOp = comparisonOperator switch
        {
            ComparisonOperator.Equal => SearchOperators.Equal,
            ComparisonOperator.NotEqual => SearchOperators.NotEqual,
            ComparisonOperator.GreaterThan => SearchOperators.GreaterThan,
            ComparisonOperator.LessThan => SearchOperators.LessThan,
            ComparisonOperator.GreaterThanOrEqual => SearchOperators.GreaterThanOrEqual,
            ComparisonOperator.LessThanOrEqual => SearchOperators.LessThanOrEqual,
            ComparisonOperator.Like => SearchOperators.Like,
            ComparisonOperator.In => SearchOperators.In,
            ComparisonOperator.Is => SearchOperators.Is,
            ComparisonOperator.Between => SearchOperators.Between,
            ComparisonOperator.StarsWith => SearchOperators.StartsWith,
            ComparisonOperator.EndsWith => SearchOperators.EndsWith,
            _ => throw new NotSupportedException($"Comparison operator '{comparisonOperator}' is not supported.")
        };

        bool isWildCardOpt = comparisonOperator == ComparisonOperator.Like 
            || comparisonOperator == ComparisonOperator.EndsWith 
            || comparisonOperator == ComparisonOperator.StarsWith;

        if (!isWildCardOpt)
            filterBuilder.Append($"{columnName} {comparisonOp} ");
        else if (value is not string)
            throw new InvalidOperationException("LIKE, StartsWith, and EndsWith operators are only valid for string values.");
        

        // Append value based on its type
        if (value is string stringValue)
        {
            if (isWildCardOpt)
                filterBuilder.Append($"{columnName}{string.Format(comparisonOp, stringValue.ToLower())}");
            else
                filterBuilder.Append($"\"{stringValue}\"");
        }
        else if (value is DateTime dateTimeValue)
        {
            filterBuilder.Append($"\"{dateTimeValue:yyyy-MM-dd HH:mm:ss.fff}\"");
        }
        else if (value is bool boolValue)
        {
            filterBuilder.Append(boolValue ? "1" : "0");
        }
        else if (value is IEnumerable values)
        {
            if (comparisonOperator != ComparisonOperator.In && comparisonOperator != ComparisonOperator.Between)
            {
                throw new InvalidOperationException($"The comparison operator '{comparisonOperator}' is not valid for enumerable values.");
            }

            if (comparisonOp == SearchOperators.In)
            {
                var valueList = new List<string>();
                foreach (var item in values)
                {
                    if (item is string strItem)
                    {
                        valueList.Add($"'{strItem}'");
                    }
                    else if (item is DateTime dtItem)
                    {
                        valueList.Add($"\"{dtItem:yyyy-MM-dd HH:mm:ss.fff}\"");
                    }
                    else if (item is bool bItem)
                    {
                        valueList.Add(bItem ? "1" : "0");
                    }
                    else
                    {
                        valueList.Add(item.ToString() ?? string.Empty);
                    }
                }
                filterBuilder.Append($"({string.Join(", ", valueList)})");
            }
            else if (comparisonOp == SearchOperators.Between)
            {
                var enumerator = values.GetEnumerator();
                if (enumerator.MoveNext())
                {
                    var startValue = enumerator.Current;
                    if (!enumerator.MoveNext())
                    {
                        throw new InvalidOperationException("Between operator requires two values.");
                    }
                    var endValue = enumerator.Current;
                    filterBuilder.Append($"{startValue} AND {endValue}");
                }
            }
        }
        else if (value is null)
        {
            filterBuilder.Append("NULL");
        }
        else
        {
            filterBuilder.Append(value);
        }

        // Append closing parenthesis if needed
        if (parenthesis == Parenthesis.Close)
        {
            if (!allParenthesisClosed && numberOfOpenParenthesis > 0)
            {
                filterBuilder.Append(')');
                numberOfOpenParenthesis--;
                if (numberOfOpenParenthesis == 0)
                {
                    allParenthesisClosed = true;
                }
            }
            else
            {
                throw new InvalidOperationException("Cannot close parenthesis that was not opened.");
            }
        }

        filters.Add(filterBuilder.ToString());
    }

    protected string GetFilterString()
    {
        ClearFilters();
        UpdateFilters();
        if (filters.Count != 0 && allParenthesisClosed)
        {
            return string.Join(" ", filters);
        }

        return string.Empty;
    }

    protected virtual void UpdateFilters()
    {

    }

    public void ClearFilters()
    {
        filters.Clear();
        allParenthesisClosed = true;
        numberOfOpenParenthesis = 0;
    }

    #endregion

    protected ComparisonOperator GetComparisonOperator(string operatorName)
    {
        return operatorName switch
        {
            "startsWith" => ComparisonOperator.StarsWith,
            "contains" => ComparisonOperator.Like,
            "endsWith" => ComparisonOperator.EndsWith,
            "equals" => ComparisonOperator.Equal,
            "notEquals" => ComparisonOperator.NotEqual,
            "notContains" => ComparisonOperator.Like,
            _ => ComparisonOperator.Like
        };
    }

    public virtual string GetQueryString()
    {
        var sb = new StringBuilder("?");
        var first = true;

        foreach (var orderBy in orderBys)
        {
            sb.Append($"{Ampersand(first)}OrderBys[{orderBy.Key}]={orderBy.Value}");
            first = false;
        }

        for (var i = 0; i < includes.Count; i++)
        {
            sb.Append($"{Ampersand(first)}Includes[{i}]={includes[i]}");
            first = false;
        }

        sb.Append(IsPagingEnabled ? $"{Ampersand(first)}PageNumber={PageNumber}&PageSize={PageSize}&MaximumNumberOfPageLinks={maximumNumberOfPageLinks}" : string.Empty);

        return sb.Length > 1  ? sb.ToString() : string.Empty;
    }

    protected string Ampersand(bool first)
    {
        return first ? string.Empty : "&";
    }
}
