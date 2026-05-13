namespace Scutum.Data.Dtos;

public partial class RecipeProcedureDto
{
    public int RecipeProcedureId { get; set; }

    public int ProcedureId { get; set; }

    public string ProcedureName { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string RecipeName { get; set; }

    public int RecipeStatus { get; set; }

    public string RecipeVersion { get; set; }
}
