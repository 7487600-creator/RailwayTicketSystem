using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;
using System.Linq.Expressions;

namespace DAL
{
    public class JsonRepository<T> : IRepository<T> where T : class, new()
    {
        private readonly string _filePath;
        private List<T> _data = new();

        public JsonRepository(string fileName)
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", fileName);
            Load();
        }

        private void Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    _data = JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
                }
            }
            catch { _data = new List<T>(); }
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath) ?? "");
            var json = JsonConvert.SerializeObject(_data, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }

        public List<T> GetAll() => new List<T>(_data);

        public T? GetById(int id)
        {
            return _data.FirstOrDefault(x =>
            {
                var prop = x.GetType().GetProperty("Id");
                return prop != null && (int?)prop.GetValue(x) == id;
            });
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _data.AsQueryable().Where(predicate);
        }

        public void Add(T entity)
        {
            var idProp = entity.GetType().GetProperty("Id");
            if (idProp != null)
            {
                int maxId = _data.Any()
                    ? _data.Max(x => (int)(x.GetType().GetProperty("Id")?.GetValue(x) ?? 0))
                    : 0;
                idProp.SetValue(entity, maxId + 1);
            }
            _data.Add(entity);
            Save();
        }

        public void Update(T entity)
        {
            var idProp = entity.GetType().GetProperty("Id");
            if (idProp == null) return;
            var id = (int)idProp.GetValue(entity)!;
            var index = _data.FindIndex(x => (int)(x.GetType().GetProperty("Id")?.GetValue(x) ?? 0) == id);
            if (index >= 0)
            {
                _data[index] = entity;
                Save();
            }
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            if (entity != null)
            {
                _data.Remove(entity);
                Save();
            }
        }
    }
}
