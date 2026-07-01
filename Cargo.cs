public class Cargo
{
    public int Id { get; set; }
    private string _receiverName {  get; set; }= null!;
    private double _weight { get; set; }
    public decimal Price {  get; set; }
    public string ReceiverName
    {
        get => _receiverName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentNullException("Alicinin adi bos ola bilmez");
            }
        }
    }
    public double Weight
    {
        get=> _weight;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Kargonun cekisi 0 ve ya menfi ola bilmez");
                _weight = value;
            }
        }
    }
    public Cargo(int id, string receiverName, double weight)
    {
        Id = id;
        ReceiverName = receiverName;
        Weight = weight;
        Price = 0;
    }
}