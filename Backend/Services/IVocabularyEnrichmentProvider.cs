using Backend.DTOs;

namespace Backend.Services;

public interface IVocabularyEnrichmentProvider
{
    Task<VocabularyEnrichmentDto> EnrichAsync(VocabularyEnrichmentRequestDto request, CancellationToken cancellationToken);
}
