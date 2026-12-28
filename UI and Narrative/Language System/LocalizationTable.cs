using System.Collections.Generic;
using System.Text;

/// <summary>Localized texts read from a CSV. The first column is the key and every other column is a language.</summary>
public class LocalizationTable
{
    public IReadOnlyList<string> Languages => languages;

    private readonly List<string> languages = new List<string>();
    private readonly Dictionary<string, string[]> entries = new Dictionary<string, string[]>();


    public LocalizationTable(string csvText)
    {
        // Removes the BOM that some editors add at the start of UTF-8 files
        csvText = csvText.TrimStart('\uFEFF');

        List<List<string>> rows = ParseCsv(csvText, DetectDelimiter(csvText));

        if (rows.Count == 0)
            return;

        // The first row has the names of the languages. Its first cell (the key column) is ignored
        for (int i = 1; i < rows[0].Count; i++)
            languages.Add(rows[0][i].Trim());

        for (int rowIndex = 1; rowIndex < rows.Count; rowIndex++)
        {
            List<string> row = rows[rowIndex];
            string key = row[0].Trim();

            if (key.Length == 0)
                continue;

            string[] texts = new string[languages.Count];

            for (int i = 0; i < texts.Length; i++)
                texts[i] = i + 1 < row.Count ? row[i + 1].Replace("\\n", "\n") : "";

            entries[key] = texts;
        }
    }

    /// <summary>Gets a text. It returns false if the key does not exist or the text is empty in that language.</summary>
    public bool TryGetText(string key, int languageIndex, out string text)
    {
        text = null;

        if (key == null || !entries.TryGetValue(key, out string[] texts))
            return false;

        if (languageIndex < 0 || languageIndex >= texts.Length || texts[languageIndex].Length == 0)
            return false;

        text = texts[languageIndex];
        return true;
    }

    // Excel uses a semicolon instead of a comma in some regions, so the delimiter is taken from the first line
    private static char DetectDelimiter(string csvText)
    {
        int commas = 0;
        int semicolons = 0;
        bool inQuotes = false;

        foreach (char character in csvText)
        {
            if (character == '"')
                inQuotes = !inQuotes;
            else if (!inQuotes && (character == '\n' || character == '\r'))
                break;
            else if (!inQuotes && character == ',')
                commas++;
            else if (!inQuotes && character == ';')
                semicolons++;
        }

        return semicolons > commas ? ';' : ',';
    }

    // Supports quoted cells, escaped quotes ("") and line breaks inside quotes
    private static List<List<string>> ParseCsv(string csvText, char delimiter)
    {
        List<List<string>> rows = new List<List<string>>();
        List<string> row = new List<string>();
        StringBuilder cell = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < csvText.Length; i++)
        {
            char character = csvText[i];

            if (inQuotes)
            {
                if (character != '"')
                    cell.Append(character);
                else if (i + 1 < csvText.Length && csvText[i + 1] == '"')
                {
                    cell.Append('"');
                    i++;
                }
                else
                    inQuotes = false;
            }
            else if (character == '"')
                inQuotes = true;
            else if (character == delimiter)
            {
                row.Add(cell.ToString());
                cell.Clear();
            }
            else if (character == '\n' || character == '\r')
            {
                // \r\n counts as a single line break
                if (character == '\r' && i + 1 < csvText.Length && csvText[i + 1] == '\n')
                    i++;

                row.Add(cell.ToString());
                cell.Clear();
                rows.Add(row);
                row = new List<string>();
            }
            else
                cell.Append(character);
        }

        // Last row, if the file does not end with a line break
        if (cell.Length > 0 || row.Count > 0)
        {
            row.Add(cell.ToString());
            rows.Add(row);
        }

        return rows;
    }
}
