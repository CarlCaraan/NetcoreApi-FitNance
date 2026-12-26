using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FitNance.Models.Setup
{
    [Table("Setup_ServingUnit")]
    public class ServingUnitModel : SetupModel
    {
        [Key, Column(TypeName = "varchar(30)")]
        public string ServingUnitId { get; set; } = string.Empty;

        [Column(TypeName = "varchar(50)")]
        public string ServingUnitName { get; set; } = string.Empty;

        [Column(TypeName = "varchar(150)")]
        public string? Description { get; set; }

        [NotMapped, JsonIgnore]
        public override string Id { get => ServingUnitId; set => ServingUnitId = value; }

        [NotMapped, JsonIgnore]
        public override string Name { get => ServingUnitName; set => ServingUnitName = value; }
    }
}
