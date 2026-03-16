namespace MediaStore.BLL.Services.Interfaces
{
	public interface IService<Key, T>
	{
		public List<T> GetAll();
		public T? GetOneById(Key key);
		public T Create(T dto);
		public bool Update(Key key,T dto);
		public bool Delete(Key key);
	}
}
