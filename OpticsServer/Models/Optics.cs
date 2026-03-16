using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpticsServer.Models
{
    public class Optics
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Column("Left Lens")]
        public string Left_Lens { get; set; }

        [Column("Right Lens")]
        public string Right_Lens { get; set; }

        public double Price { get; set; }
        public string Coating { get; set; }

        [Column("Frame Material")]
        public string Frame_Material { get; set; }

        [Column("In Installments")]
        public bool In_Installments { get; set; }
    }
}