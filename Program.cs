using SalariosFuncionarios.Entities;

Console.Write("How many employees will be registered? ");
int numeroFuncionarios = int.Parse(Console.ReadLine());

List<Employee> employees = [];

for (int i = 0; i < numeroFuncionarios; i++)
{
  Console.WriteLine($"Emplyoee #{i + 1}:");
  Console.Write("Id: ");
  int id = int.Parse(Console.ReadLine());
  Console.Write("Name: ");
  string name = Console.ReadLine();
  Console.Write("Salary: ");
  double salary = double.Parse(Console.ReadLine());
  Console.WriteLine();

  Employee employee = new(id, name, salary);

  employees.Add(employee);
}

Console.Write("Enter the employee id that will have salary increase : ");
int idIncreaseSalary = int.Parse(Console.ReadLine());

Employee employee1 = employees.Find(x => x.Id == idIncreaseSalary);
if (employee1 != null)
{
  Console.Write("Enter the percentage: ");
  double percentage = double.Parse(Console.ReadLine());
  Console.WriteLine();

  employee1.IncreaseSalary(percentage);
}
else
{
  Console.WriteLine("This id does not exist!\n");
}

Console.WriteLine("Updated list of employees: ");
foreach (Employee employee in employees)
{
  Console.WriteLine(employee);
}