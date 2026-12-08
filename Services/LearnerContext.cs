using AstroBase.API.Interfaces;

namespace AstroBase.API.Services;

public class LearnerContext : ILearnerContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public const string HeaderName = "X-Learner-Id";

    public LearnerContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool TryGetLearnerId(out Guid learnerId)
    {
        learnerId = Guid.Empty;
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return false;

        if (context.Request.Headers.TryGetValue(HeaderName, out var values))
        {
            var headerValue = values.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(headerValue) && Guid.TryParse(headerValue, out var parsedGuid))
            {
                learnerId = parsedGuid;
                return true;
            }
        }

        return false;
    }

    public Guid GetLearnerId()
    {
        if (TryGetLearnerId(out var learnerId))
        {
            return learnerId;
        }

        // If no valid learner header is provided, throw an informative exception
        throw new InvalidOperationException($"Missing or invalid required '{HeaderName}' header. Must be a valid GUID string.");
    }
}

