using Microsoft.AspNetCore.Mvc;
using Saga.WebApi.Infrastructures.Filters;

namespace Saga.WebApi.Infrastructures.Attributes;

public class ApiLoggedInAttribute : TypeFilterAttribute
{
    public ApiLoggedInAttribute() : base(typeof(ApiLoggedInFilter)) { }
}
