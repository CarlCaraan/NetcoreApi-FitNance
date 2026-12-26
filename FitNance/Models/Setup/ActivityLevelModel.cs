using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FitNance.Models.Setup
{
    [Table("Setup_ActivityLevel")]
    public class ActivityLevelModel : SetupModel
    {
        [Key, Column(TypeName = "varchar(30)")]
        public string ActivityLevelId { get; set; } = string.Empty;

        [Column(TypeName = "varchar(100)")]
        public string ActivityLevelName { get; set; } = string.Empty;

        public double ActivityFactor { get; set; }

        [Column(TypeName = "varchar(250)")]
        public string? Description { get; set; }

        [NotMapped, JsonIgnore]
        public override string Id { get => ActivityLevelId; set => ActivityLevelId = value; }

        [NotMapped, JsonIgnore]
        public override string Name { get => ActivityLevelName; set => ActivityLevelName = value; }
    }
}
