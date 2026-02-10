using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelFirstDemo
{
    public class class1
    {
        Model1Container ob = new Model1Container();
    public void Addpizza()
    {

            Pizzas p = new Pizzas()
            {
                Pname = "cheese veg",
                Price = 2020,
                Type = "veg",
                Description = "made with cheese"
            };


            ob.Pizzas.Add(p);
        int i = ob.SaveChanges();
        Console.WriteLine("total record inserted is " + i);

        foreach (var item in ob.Pizzas)
        {
            Console.WriteLine($"{item.Id}  {item.Pname}  {item.Description}  {item.Price}  {item.Type}");
        }

    }


    // extenstion methods

    public void EvenODD()
    {
        int x = 11;
        Console.WriteLine(x.IsEven());


    }

}


static class myclass
{
    public static bool IsEven(this int i)
    {
        return i % 2 == 0;
    }

}
}