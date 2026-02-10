using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NetStarter.FeatureFlags.Interfaces;

namespace NetStarter.FeatureFlags.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class FeatureGateAttribute : Attribute, IAsyncActionFilter
{
    private readonly string _featureName;

    public FeatureGateAttribute(string featureName)
    {
        _featureName = featureName;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var featureFlagService = context.HttpContext.RequestServices.GetService(typeof(IFeatureFlagService)) as IFeatureFlagService;

        if (featureFlagService == null || !await featureFlagService.IsEnabledAsync(_featureName))
        {
            context.Result = new ObjectResult(new { error = $"Feature '{_featureName}' is currently disabled." })
            {
                StatusCode = 404
            };
            return;
        }

        await next();
    }
}
