using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

public class Order
{
    public int Id { get; set; }                 
    public Customer Customer { get; set; }      
    public List<OrderItem> Items { get; set; }  
    public bool IsPaid { get; set; }           

    public double TotalAmount
    {
        get
        {
            double sum = 0;
            foreach (var item in Items)
            {
                sum += item.TotalPrice;
            }
            return sum;
        }
    }
}
