namespace Exercicio3;

public class Sales
{
    public int Id { get; set;}
    public string? Name{ get; set;}
    public decimal Value { get; set;}
    public DateTime Date { get; set;}
    public Sales(int id, string name, decimal value, DateTime date)
    {
       Id = id;
       Name = name;
       Value = value;
       Date = date;   
    }
}