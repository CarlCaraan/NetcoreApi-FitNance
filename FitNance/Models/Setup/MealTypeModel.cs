using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FitNance.Models.Setup
{
    [Table("Setup_MealType")]
    public class MealTypeModel : SetupModel
    {
        [Key, Column(TypeName = "varchar(30)")]
        public string MealTypeId { get; set; } = string.Empty;

        [Column(TypeName = "varchar(100)")]
        public string MealTypeName { get; set; } = string.Empty;

        public int SortOrder { get; set; }

        [Column(TypeName = "varchar(250)")]
        public string? Description { get; set; }

        [NotMapped, JsonIgnore]
        public override string Id { get => MealTypeId; set => MealTypeId = value; }

        [NotMapped, JsonIgnore]
        public override string Name { get => MealTypeName; set => MealTypeName = value; }
    }
}
