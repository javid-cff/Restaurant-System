Category kabab = new Category(1, "Kabablar");
Category drinks = new Category(2, "Ickiler");

Dish d1 = new Dish(1, "Toyuq Kababi", 7);
Dish d2 = new Dish(2, "Quzu Kababi", 11);
Dish d3 = new Dish(3, "Cola", 3);

Restaurant res = new Restaurant("Nus olsun!");

res.AddDish(d1);
res.AddDish(d2);
res.AddDish(d3);

Order o1 = new Order(10);
o1.AddDish(d1);
o1.AddDish(d3);

res.PlaceOrder(o1);

Console.WriteLine("Ordered Dishes:");
for (int i = 0; i < o1.Dishes.Length; i++)
{
    Console.WriteLine($"{o1.Dishes[i].Name} - {o1.Dishes[i].Price} AZN");
}

Console.WriteLine("Total: " + o1.TotalAmount + " AZN");

public class Dish
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public Category Category { get; set; }

    public Dish(int id, string name, double price)
    {
        if (id > 0 && name != null && price > 0)
        {
            Id = id;
            Name = name;
            Price = price;
        }
    }

    public static Dish[] FindDishesByCategory(Dish[] dishes, Category category)
    {
        Dish[] result = new Dish[0];

        for (int i = 0; i < dishes.Length; i++)
        {
            if (dishes[i].Category == category)
            {
                Array.Resize(ref result, result.Length + 1);
                result[result.Length - 1] = dishes[i];
            }
        }

        return result;
    }
}
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Dish[] Dishes;

    public Category(int id, string name)
    {
        if (id > 0 && name != null)
        {
            Id = id;
            Name = name;
        }

        Dishes = new Dish[0];
    }

    public void AddDish(Dish dish)
    {
        Array.Resize(ref Dishes, Dishes.Length + 1);
        Dishes[Dishes.Length - 1] = dish;
    }
}
public class Order
{
    public int Id { get; set; }
    public Dish[] Dishes;
    public double TotalAmount { get; set; }

    public Order(int id)
    {
            Id = id;

        Dishes = new Dish[0];
    }

    public void AddDish(Dish dish)
    {
        Array.Resize(ref Dishes, Dishes.Length + 1);
        Dishes[Dishes.Length - 1] = dish;
        TotalAmount += dish.Price;
    }
}
public class Restaurant
{
    public string Name { get; set; }
    public string Address { get; set; }
    public Dish[] Menu;
    public Order[] Orders;

    public Restaurant(string name)
    {
        if (name != null)
        {
            Name = name;
        }
        Menu = new Dish[0];
        Orders = new Order[0];
    }

    public void AddDish(Dish dish)
    {
        Array.Resize(ref Menu, Menu.Length + 1);
        Menu[Menu.Length - 1] = dish;
    }
    public void PlaceOrder(Order order)
    {
        Array.Resize(ref Orders, Orders.Length + 1);
        Orders[Orders.Length - 1] = order;
    }
    public Order GetOrderById(int id) 
    {
        for (int i = 0; i < Orders.Length; i++)
        { 
            if (Orders[i].Id == id)
                return Orders[i];
        }
        return null; 
    }

}