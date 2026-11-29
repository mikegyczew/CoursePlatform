using Backend.DTOs;

namespace Backend.Services;

public class NoOpVocabularyEnrichmentProvider : IVocabularyEnrichmentProvider
{
    public Task<VocabularyEnrichmentDto> EnrichAsync(
        VocabularyEnrichmentRequestDto request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(new VocabularyEnrichmentDto
        {
            Categories = []
        });
    }
}
