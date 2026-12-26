using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FitNance.Models.Setup
{
    [Table("Setup_NutritionGoals")]
    public class NutritionGoalsModel : SetupModel
    {
        [Key, Column(TypeName = "varchar(30)")]
        public string GoalId { get; set; } = string.Empty;

        [Column(TypeName = "varchar(100)")]
        public string GoalName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal? CalorieAdjustment { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? ProteinPerKg { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? FatPercentage { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? CarbPercentage { get; set; }

        [Column(TypeName = "varchar(500)")]
        public string? Description { get; set; }

        [NotMapped, JsonIgnore]
        public override string Id { get => GoalId; set => GoalId = value; }

        [NotMapped, JsonIgnore]
        public override string Name { get => GoalName; set => GoalName = value; }
    }
}
