using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.FeatureFlags.Interfaces;

namespace NetStarter.Identity.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FeatureFlagsController : ControllerBase
{
    private readonly IFeatureFlagService _featureFlagService;

    public FeatureFlagsController(IFeatureFlagService featureFlagService)
    {
        _featureFlagService = featureFlagService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var flags = await _featureFlagService.GetAllFeaturesAsync();
        return Ok(flags);
    }

    [HttpGet("{name}")]
    public async Task<IActionResult> Get(string name)
    {
        var isEnabled = await _featureFlagService.IsEnabledAsync(name);
        return Ok(new { feature = name, enabled = isEnabled });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{name}")]
    public async Task<IActionResult> SetFeature(string name, [FromBody] FeatureFlagUpdateRequest request)
    {
        await _featureFlagService.SetFeatureAsync(name, request.Enabled);
        return Ok(new { feature = name, enabled = request.Enabled });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{name}/toggle")]
    public async Task<IActionResult> Toggle(string name)
    {
        var newValue = await _featureFlagService.ToggleFeatureAsync(name);
        return Ok(new { feature = name, enabled = newValue });
    }
}

public record FeatureFlagUpdateRequest
{
    public bool Enabled { get; init; }
}
