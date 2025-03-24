using System.Text.Json;

namespace KPO_KR1.ImportExport;

public class JsonImporter : DataImporter
{
    protected override object ParseData(string rawData)
    {
        return JsonSerializer.Deserialize<object>(rawData);
    }
}