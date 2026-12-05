using System.Text.Json;

namespace KPO_KR1.ImportExport;

public class JsonExportVisitor : IExportVisitor
{
    public string Export(object data)
    {
        return JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
    }
}