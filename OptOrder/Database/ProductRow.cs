using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptOrder
{
    public class ProductRow
    {
        public string Article { set; get; }
        public string Name { set; get; }
        public string Category { set; get; }
        public string Unit { set; get; }
        public decimal SmallOptPrice { set; get; }
        public decimal BigOptPrice { set; get; }
        public int StockQty { set; get; }


    }
}
