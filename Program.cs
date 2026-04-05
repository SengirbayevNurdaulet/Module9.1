using System;
using System.Collections.Generic;

class RoomBookingSystem
{
    public void BookRoom(string guest) => Console.WriteLine("Номер забронирован для " + guest);
    public void CancelRoom(string guest) => Console.WriteLine("Бронь номера отменена для " + guest);
}

class RestaurantSystem
{
    public void BookTable(string guest) => Console.WriteLine("Столик забронирован для " + guest);
    public void OrderFood(string guest, string food) => Console.WriteLine(guest + " заказал: " + food);
    public void CancelTable(string guest) => Console.WriteLine("Бронь столика отменена для " + guest);
}

class EventManagementSystem
{
    public void OrganizeEvent(string name) => Console.WriteLine("Мероприятие организовано: " + name);
    public void OrderEquipment(string eq) => Console.WriteLine("Оборудование заказано: " + eq);
    public void CancelEvent(string name) => Console.WriteLine("Мероприятие отменено: " + name);
}

class CleaningService
{
    public void ScheduleCleaning(string guest) => Console.WriteLine("Уборка запланирована для " + guest);
    public void RequestCleaning(string guest) => Console.WriteLine("Срочная уборка для " + guest);
}

class TaxiService
{
    public void CallTaxi(string guest) => Console.WriteLine("Такси вызвано для " + guest);
}

class HotelFacade
{
    private RoomBookingSystem room = new RoomBookingSystem();
    private RestaurantSystem restaurant = new RestaurantSystem();
    private EventManagementSystem eventSystem = new EventManagementSystem();
    private CleaningService cleaning = new CleaningService();
    private TaxiService taxi = new TaxiService();

    public void BookRoomWithFoodAndCleaning(string guest, string food)
    {
        room.BookRoom(guest);
        restaurant.OrderFood(guest, food);
        cleaning.ScheduleCleaning(guest);
    }

    public void OrganizeEventWithRoom(string eventName, string guest, string equipment)
    {
        eventSystem.OrganizeEvent(eventName);
        room.BookRoom(guest);
        eventSystem.OrderEquipment(equipment);
    }

    public void BookRestaurantWithTaxi(string guest)
    {
        restaurant.BookTable(guest);
        taxi.CallTaxi(guest);
    }

    public void CancelAll(string guest, string eventName)
    {
        room.CancelRoom(guest);
        restaurant.CancelTable(guest);
        eventSystem.CancelEvent(eventName);
    }

    public void CleaningNow(string guest)
    {
        cleaning.RequestCleaning(guest);
    }
}

abstract class OrganizationComponent
{
    public string Name;
    public OrganizationComponent(string name) { Name = name; }

    public virtual void Add(OrganizationComponent c) { }
    public abstract void Show(int level);
    public abstract double GetBudget();
    public abstract int GetEmployeeCount();
    public virtual Employee FindEmployee(string name) { return null; }
}

class Employee : OrganizationComponent
{
    public string Position;
    public double Salary;

    public Employee(string name, string position, double salary) : base(name)
    {
        Position = position;
        Salary = salary;
    }

    public void ChangeSalary(double salary) { Salary = salary; }

    public override void Show(int level)
    {
        Console.WriteLine(new string(' ', level) + "Сотрудник: " + Name + ", " + Position + ", ЗП: " + Salary);
    }

    public override double GetBudget() => Salary;
    public override int GetEmployeeCount() => 1;

    public override Employee FindEmployee(string name)
    {
        if (Name.ToLower() == name.ToLower()) return this;
        return null;
    }
}

class Contractor : OrganizationComponent
{
    public string Position;
    public double Payment;

    public Contractor(string name, string position, double payment) : base(name)
    {
        Position = position;
        Payment = payment;
    }

    public override void Show(int level)
    {
        Console.WriteLine(new string(' ', level) + "Контрактор: " + Name + ", " + Position + ", Оплата: " + Payment);
    }

    public override double GetBudget() => 0;
    public override int GetEmployeeCount() => 1;
}

class Department : OrganizationComponent
{
    private List<OrganizationComponent> list = new List<OrganizationComponent>();

    public Department(string name) : base(name) { }

    public override void Add(OrganizationComponent c) => list.Add(c);

    public override void Show(int level)
    {
        Console.WriteLine(new string(' ', level) + "Отдел: " + Name);
        foreach (var c in list) c.Show(level + 4);
    }

    public override double GetBudget()
    {
        double total = 0;
        foreach (var c in list) total += c.GetBudget();
        return total;
    }

    public override int GetEmployeeCount()
    {
        int total = 0;
        foreach (var c in list) total += c.GetEmployeeCount();
        return total;
    }

    public override Employee FindEmployee(string name)
    {
        foreach (var c in list)
        {
            Employee e = c.FindEmployee(name);
            if (e != null) return e;
        }
        return null;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("ФАСАД");
        HotelFacade hotel = new HotelFacade();
        hotel.BookRoomWithFoodAndCleaning("Нурда", "Пицца");
        hotel.OrganizeEventWithRoom("Конференция", "Айбек", "Проектор");
        hotel.BookRestaurantWithTaxi("Алия");
        hotel.CleaningNow("Нурда");
        hotel.CancelAll("Алия", "Конференция");

        Console.WriteLine("\nКомпозиция");
        Department company = new Department("Компания");
        Department it = new Department("IT отдел");
        Department hr = new Department("HR отдел");

        Employee e1 = new Employee("Нурда", "Backend", 300000);
        Employee e2 = new Employee("Айбек", "Frontend", 280000);
        Employee e3 = new Employee("Алия", "HR", 200000);
        Contractor c1 = new Contractor("Руслан", "Тестировщик", 100000);

        it.Add(e1);
        it.Add(e2);
        it.Add(c1);
        hr.Add(e3);

        company.Add(it);
        company.Add(hr);

        company.Show(0);
        Console.WriteLine("Бюджет: " + company.GetBudget());
        Console.WriteLine("Количество сотрудников: " + company.GetEmployeeCount());

        Employee found = company.FindEmployee("Нурда");
        if (found != null)
        {
            Console.WriteLine("Найден: " + found.Name + ", зарплата: " + found.Salary);
            found.ChangeSalary(350000);
            Console.WriteLine("Новая зарплата: " + found.Salary);
        }

        Console.WriteLine("Новый бюджет: " + company.GetBudget());
    }
}