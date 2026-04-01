using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PersonalWallet1.Infrastructure
{
    public class FileStorage
    {
        private readonly string path;

        public FileStorage(string path)
        {
            this.path = path;
        }
        public WalletStorage Load()
        {
            if (!File.Exists(path))
            {
                return new WalletStorage();
            }
            var json = File.ReadAllText(path);

            var storage = JsonSerializer.Deserialize<WalletStorage>(json);

            return storage;
        }
        public void Save(WalletStorage storage)
        {
            var json = JsonSerializer.Serialize(storage);
            File.WriteAllText(path, json);
        }

    }
}
