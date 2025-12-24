namespace WpfApp1
{
    public class Phone
    {
        public string Model { get; set; } = "";
        public string Manufacturer { get; set; } = "";
        public int Price { get; set; }

        public override string ToString() => $"{Model} {Manufacturer} {Price}";
    }
}
