// selectMany in linq

var orders = new List<Order>
{
    new Order() { Id=1, products= new List<string>(){"Product1","Product2"} },
    new Order() { Id=2, products= new List<string>(){"Product3","Product4"} }
};

var productList = orders.SelectMany(x=>x.products).ToList();

Console.ReadKey();

class Order
{
    public int Id { get; set; }
    public List<string> products { get; set; }
}