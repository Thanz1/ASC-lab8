using ASC.Model.BaseTypes;
using ASC.Model.Models;
using System.Linq.Expressions;

namespace ASC.Business;

public static class Queries
{
    public static Expression<Func<ServiceRequest, bool>> BuildDashboardFilter(string userEmail, IList<string> roles)
    {
        var predicate = PredicateBuilder.True<ServiceRequest>();

        if (roles.Contains(Roles.Admin.ToString(), StringComparer.OrdinalIgnoreCase))
        {
            return predicate;
        }

        if (roles.Contains(Roles.Engineer.ToString(), StringComparer.OrdinalIgnoreCase))
        {
            return predicate.And(r => r.ServiceEngineer == userEmail);
        }

        return predicate.And(r => r.PartitionKey == userEmail);
    }
}
