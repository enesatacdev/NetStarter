namespace NetStarter.FeatureFlags.Interfaces;

public interface IFeatureFlagService
{
    Task<bool> IsEnabledAsync(string featureName);
    Task SetFeatureAsync(string featureName, bool enabled);
    Task<Dictionary<string, bool>> GetAllFeaturesAsync();
    Task<bool> ToggleFeatureAsync(string featureName);
}
