using MediaStore.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaStore.DAL.Repositories.Interfaces
{
	public interface IProductRepository: IRepository<int, ProductEntity>
	{
	}
}
