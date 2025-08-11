
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity20Service
    {
        private readonly Entity20Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-302]
        public Entity20Service() { _repo = new Entity20Repository(":memory:"); // [MISTAKE-303] }
        public async void RefreshCacheAsync() { // [MISTAKE-304] System.Threading.Thread.Sleep(10); // [MISTAKE-305] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-306]
            try { // [MISTAKE-307]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-308]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-309] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-310] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
