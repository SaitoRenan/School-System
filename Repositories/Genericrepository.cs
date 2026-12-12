namespace Academico.Repositories
{
    public class GenericRepository<T>
    {
        private readonly List<T> _items;

        public GenericRepository(List<T> items)
        {
            _items = items;
        }

        public GenericRepository() : this(new List<T>())
        {
        }

        public void Adicionar(T item)
        {
            _items.Add(item);
        }

        public List<T> Find(Func<T, bool> predicate)
        {
            return _items.Where(predicate).ToList();
        }

        public List<T> GetAll()
        {
            return new List<T>(_items);
        }

        public int Count()
        {
            return _items.Count();
        }

        public T FirstOrDefault(Func<T, bool> predicate)
        {
            return _items.FirstOrDefault(predicate);
        }
    }
}