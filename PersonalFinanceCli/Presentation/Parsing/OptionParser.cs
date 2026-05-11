namespace PersonalFinanceCli.Presentation.Parsing;

public static class TransactionOptionParser
{
    public static TransactionOptions Parse(IReadOnlyList<string> tokens, int startIndex)
    {
        string? cardRaw = null;
        DateOnly? date = null;
        string? note = null;

        var i = startIndex;
        while (i < tokens.Count)
        {
            var option = tokens[i];
            if (option == "--card")
            {
                i++;
                if (i >= tokens.Count || string.IsNullOrWhiteSpace(tokens[i]))
                {
                    return new TransactionOptions(null, null, null, "Invalid --card value.");
                }

                cardRaw = tokens[i];
            }
            else if (option == "--date")
            {
                i++;
                if (i >= tokens.Count || !DateOnly.TryParse(tokens[i], out var parsedDate))
                {
                    return new TransactionOptions(null, null, null, "Invalid --date value. Use YYYY-MM-DD.");
                }

                date = parsedDate;
            }
            else if (option == "--note")
            {
                i++;
                if (i >= tokens.Count)
                {
                    return new TransactionOptions(null, null, null, "Invalid --note value.");
                }

                note = tokens[i];
            }
            else
            {
                return new TransactionOptions(null, null, null, $"Unknown option {option}.");
            }

            i++;
        }

        return new TransactionOptions(cardRaw, date, note, null);
    }
}

public readonly record struct TransactionOptions(string? CardRaw, DateOnly? Date, string? Note, string? Error);