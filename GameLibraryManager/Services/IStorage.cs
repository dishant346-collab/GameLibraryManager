using System.Collections.Generic;

namespace GameLibraryManager.Services
{
    public interface IStorage<T>
    {
        void Save(List<T> data, string filePath);
        List<T> Load(string filePath);
    }
}
