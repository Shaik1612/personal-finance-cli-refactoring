namespace PersonalFinanceCli.Presentation.Parsing;

public sealed class WizardOptionCollector
{
    public WizardOptions Collect(IReadOnlyList<string> tokens, int startIndex)
    {
        var result = TransactionOptionParser.Parse(tokens, startIndex);
        if (result.Error != null)
        {
            return new WizardOptions(null, null, null, result.Error);
        }

        return new WizardOptions(result.CardRaw, result.Date, result.Note, null);
    }
}

public readonly record struct WizardOptions(string? CardRaw, DateOnly? Date, string? Note, string? Error);

