namespace KPO_KR1.ImportExport;

public interface IExportVisitor
{
    string Export(object data);
}