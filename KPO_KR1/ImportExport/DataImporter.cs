namespace KPO_KR1.ImportExport;

public abstract class DataImporter
{
    public object ImportData(string filePath)
    {
        var rawData = File.ReadAllText(filePath);
        return ParseData(rawData);
    }
        
    protected abstract object ParseData(string rawData);
}