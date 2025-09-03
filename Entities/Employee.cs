namespace SalariosFuncionarios.Entities
{
  public class Employee(int id, string name, double salary)
  {
    private readonly int _id = id;
    private string _name = name ;
    private double _salary = salary;

    public int Id => _id;

    public string Name
    {
      get => _name;
      set => _name = value;
    }
    public double Salary
    {
      get { return _salary; }
      private set { _salary = value; }
    }

    public void IncreaseSalary(double percentage)
    {
      Salary *= (1.00 + percentage / 100);
    }

    public override string ToString()
    {
      return $"{Id}, {Name}, {Salary: 0.00}";
    }
  }
}