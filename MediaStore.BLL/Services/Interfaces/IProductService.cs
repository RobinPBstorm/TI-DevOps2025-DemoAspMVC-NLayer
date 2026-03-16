using MediaStore.BLL.DTO;
using MediaStore.BLL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaStore.BLL.Services.Interfaces
{
	public interface IProductService: IService<int, ProductDTO>
	{
		public List<ProductDTO> GetByFilter(ProductFilterDTO filter);
	}
}
