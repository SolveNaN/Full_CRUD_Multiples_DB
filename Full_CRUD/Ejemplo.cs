using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Full_CRUD
{
    public class Ejemplo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int Id { get; set; }

        [Column("NOMBRE")]
        [StringLength(100)]
        public string? Nombre { get; set; }

        [Column("VALOR")]
        public double? Valor { get; set; }
    }


}
