using Backend.Data;
using Backend.DTOs.Analysis;
using Backend.Models;
using Backend.Utils;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class TranslationAnalysisService : ITranslationAnalysisService
    {
        private readonly AppDbContext _context;

        public TranslationAnalysisService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AnalyzeResult>> AnalyzeAsync(int userId, AnalyzeRequest request)
        {
            var translations = await _context.Translations
                .Where(t => request.TranslationIds.Contains(t.Id))
                .ToListAsync();

            translations = translations
                .Where(t => t.UserId == userId)
                .ToList();

            if (translations.Count == 0)
                throw new UnauthorizedAccessException("Csak a saját fordításaidat elemezheted.");

            var translators = await _context.Translators.ToListAsync();
            var referenceTranslator = translators.FirstOrDefault(t => t.Name == request.ReferenceTranslatorName)
                ?? throw new ArgumentException("A megadott referencia fordító nem található.");

            var results = new List<AnalyzeResult>();

            foreach (var t in translations)
            {
                var baseRef = GetTranslationText(t, referenceTranslator.Name);
                if (IsValidTranslation(baseRef) == false) continue;

                foreach (var translator in translators)
                {
                    var current = GetTranslationText(t, translator.Name);
                    if (IsValidTranslation(current) == false) continue;

                    double sim = translator.Id == referenceTranslator.Id ? 1.0 : TextSimilarity.Similarity(current!, baseRef!);
                    double bleu = translator.Id == referenceTranslator.Id ? 1.0 : TextSimilarity.BleuScore(current!, baseRef!);
                    double lenRatio = translator.Id == referenceTranslator.Id ? 1.0 : TextSimilarity.LengthRatio(current!, baseRef!);
                    double wordRatio = translator.Id == referenceTranslator.Id ? 1.0 : TextSimilarity.WordRatio(current!, baseRef!);

                    var existingAnalysis = await _context.Analyses
                        .FirstOrDefaultAsync(a => a.TranslationId == t.Id && a.ReferenceTranslatorId == referenceTranslator.Id);

                    Analysis analysis;
                    if (existingAnalysis != null)
                    {
                        existingAnalysis.SimilarityToOthers = sim;
                        existingAnalysis.BleuScore = bleu;
                        existingAnalysis.LengthRatio = lenRatio;
                        existingAnalysis.WordRatio = wordRatio;
                        existingAnalysis.CreatedAt = DateTime.UtcNow;

                        analysis = existingAnalysis;
                    }
                    else
                    {
                        analysis = new Analysis
                        {
                            TranslationId = t.Id,
                            SourceTranslatorId = translator.Id,
                            ReferenceTranslatorId = referenceTranslator.Id,
                            SimilarityToOthers = sim,
                            BleuScore = bleu,
                            LengthRatio = lenRatio,
                            WordRatio = wordRatio,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.Analyses.Add(analysis);
                    }

                    results.Add(new AnalyzeResult
                    {
                        TranslationId = t.Id,
                        SourceTranslatorName = translator.Name,
                        ReferenceTranslatorName = referenceTranslator.Name,
                        SimilarityToReference = sim,
                        BleuScoreToReference = bleu,
                        LengthRatioToReference = lenRatio,
                        WordRatioToReference = wordRatio,
                        OriginalText = t.OriginalText,
                        TranslatedText = current,
                        CreatedAt = analysis.CreatedAt
                    });
                }
            }

            await _context.SaveChangesAsync();
            return results;
        }

        private bool IsValidTranslation(string? text)
        {
            return !string.IsNullOrWhiteSpace(text) && text.Trim().ToLower() != "(nem futtatva)";
        }

        public async Task<IEnumerable<AnalyzeResultAdminDto>> GetAllAnalysesAsync()
        {
            var analyses = await _context.Analyses
                .Include(a => a.Translation!)
                .ThenInclude(t => t.User!)
                .Include(a => a.SourceTranslator)
                .Include(a => a.ReferenceTranslator)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return analyses.Select(a => new AnalyzeResultAdminDto
            {
                AnalysisId = a.Id,
                TranslationId = a.TranslationId,
                SourceTranslatorName = a.SourceTranslator?.Name ?? "Ismeretlen fordító",
                ReferenceTranslatorName = a.ReferenceTranslator?.Name ?? "Ismeretlen fordító",
                SourceLanguage = a.Translation?.SourceLanguage,
                TargetLanguage = a.Translation?.TargetLanguage,
                OriginalText = a.Translation?.OriginalText,
                TranslatedText = GetTranslationText(a.Translation, a.SourceTranslator?.Name ?? ""),
                SimilarityToReference = a.SimilarityToOthers ?? 0,
                BleuScoreToReference = a.BleuScore ?? 0,
                LengthRatioToReference = a.LengthRatio ?? 0,
                WordRatioToReference = a.WordRatio ?? 0,
                CreatedAt = a.CreatedAt,
                UserId = a.Translation?.UserId ?? 0,
                UserEmail = a.Translation?.User?.Email
            });
        }

        public async Task<IEnumerable<AnalyzeResult>> GetUserAnalysesAsync(int userId)
        {
            var myTranslationIds = await _context.Translations
                .Where(t => t.UserId == userId)
                .Select(t => t.Id)
                .ToListAsync();

            var analyses = await _context.Analyses
                .Include(a => a.Translation)
                .Include(a => a.SourceTranslator)
                .Include(a => a.ReferenceTranslator)
                .Where(a => myTranslationIds.Contains(a.TranslationId))
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return analyses.Select(a => new AnalyzeResult
            {
                TranslationId = a.TranslationId,
                SourceTranslatorName = a.SourceTranslator?.Name ?? "Ismeretlen fordító",
                ReferenceTranslatorName = a.ReferenceTranslator?.Name ?? "Ismeretlen fordító",
                SimilarityToReference = a.SimilarityToOthers ?? 0,
                BleuScoreToReference = a.BleuScore ?? 0,
                LengthRatioToReference = a.LengthRatio ?? 0,
                WordRatioToReference = a.WordRatio ?? 0,
                CreatedAt = a.CreatedAt,
                OriginalText = a.Translation?.OriginalText,
                TranslatedText = GetTranslationText(a.Translation, a.SourceTranslator?.Name ?? "")
            });
        }

        private string? GetTranslationText(Translation? translation, string? translatorName)
        {
            return translatorName switch
            {
                "ChatGpt" => translation?.ChatGptTranslation,
                "Google Translate" => translation?.GoogleTranslation,
                "Microsoft Translator" => translation?.MicrosoftTranslation,
                "DeepL" => translation?.DeepLTranslation,
                _ => null
            };
        }

        public async Task DeleteAnalysesByTranslationIdAsync(int translationId, string referenceTranslator, int userId)
        {
            var translation = await _context.Translations
                .FirstOrDefaultAsync(t => t.Id == translationId);

            if (translation == null)
                throw new ArgumentException("A megadott fordítás nem található.");

            if (translation.UserId != userId)
                throw new UnauthorizedAccessException("Csak a saját fordításaidhoz tartozó elemzéseket törölheted.");

            var translator = await _context.Translators
                .FirstOrDefaultAsync(t => t.Name == referenceTranslator);

            if (translator == null)
                throw new ArgumentException("A megadott referencia fordító nem található.");

            var analyses = await _context.Analyses
            .Where(a => a.TranslationId == translationId &&
                        a.ReferenceTranslatorId == translator.Id)
            .ToListAsync();

            if (!analyses.Any())
                throw new ArgumentException("Nem található ilyen elemzés ezzel a referencia fordítóval.");

            _context.Analyses.RemoveRange(analyses);
            await _context.SaveChangesAsync();
        }
    }
}
