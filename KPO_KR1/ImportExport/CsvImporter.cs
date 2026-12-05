namespace KPO_KR1.ImportExport;

public class CsvImporter : DataImporter
{
    protected override object ParseData(string rawData)
    {
        var lines = rawData.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length < 2)
            return null;
        var headers = lines[0].Split(',');
        var data = new List<Dictionary<string, string>>();
        for (var i = 1; i < lines.Length; i++)
        {
            var values = lines[i].Split(',');
            var dict = new Dictionary<string, string>();
            for (var j = 0; j < headers.Length; j++)
            {
                dict[headers[j]] = j < values.Length ? values[j] : "";
            }
            data.Add(dict);
        }
        return data;
    }
}