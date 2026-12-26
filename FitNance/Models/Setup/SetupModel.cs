using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FitNance.Models.Setup
{
    // Shared shape of the Setup_* lookup tables: an id, a name and the audit columns.
    public abstract class SetupModel
    {
        // Aliases of the table's own id and name columns.
        public abstract string Id { get; set; }

        public abstract string Name { get; set; }

        [Column(TypeName = "varchar(50)"), JsonIgnore]
        public string? CreatedBy { get; set; }

        [Column(TypeName = "datetime"), JsonIgnore]
        public DateTime? CreatedDate { get; set; }

        [Column(TypeName = "varchar(50)"), JsonIgnore]
        public string? ModifiedBy { get; set; }

        [Column(TypeName = "datetime"), JsonIgnore]
        public DateTime? ModifiedDate { get; set; }
    }
}
