using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaStore.BLL.DTO
{
	public class ProductFilterDTO
	{

		public string? Name { get; set; }
		public int? MinPrice { get; set; }
		public int? MaxPrice { get; set; }
		public int? CategoryId { get; set; }
	}
}
