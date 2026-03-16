namespace MediaStore.DAL.Repositories.Interfaces
{
	public interface IRepository<Key, T>
	{
		public List<T> GetAll();
		public T? GetById(Key id);
		public T Create(T  entity);
		public bool Update(T entity);
		public bool Delete(Key id);
	}
}
