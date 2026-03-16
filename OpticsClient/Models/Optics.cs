namespace OpticsClient.Models
{
    public class Optics
    {
        public int ID { get; set; }
        public string Left_Lens { get; set; }
        public string Right_Lens { get; set; }
        public double Price { get; set; }
        public string Coating { get; set; }
        public string Frame_Material { get; set; }
        public bool In_Installments { get; set; }
    }
}