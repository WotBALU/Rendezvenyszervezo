public class Event
{
    public int Id { get; set; }
    public string Nev { get; set; } = string.Empty;
    public string Helyszin { get; set; } = string.Empty;
    public DateTime KezdesIdopont { get; set; }
    public int MaxResztvevo { get; set; }
}
