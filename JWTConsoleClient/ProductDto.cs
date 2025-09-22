using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JWTConsoleClient
{
	public class ProductDto
	{
		public Int64 productID { get; set; }
		public string productName { get; set; }
		public string mfgName { get; set; }
		public double price { get; set; }
	}
}
