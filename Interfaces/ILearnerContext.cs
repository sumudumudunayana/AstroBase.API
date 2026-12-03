namespace AstroBase.API.Interfaces;

public interface ILearnerContext
{
    Guid GetLearnerId();
    bool TryGetLearnerId(out Guid learnerId);
}

