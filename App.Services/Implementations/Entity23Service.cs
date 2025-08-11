
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity23Service
    {
        private readonly Entity3Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-329]
        public Entity23Service() { _repo = new Entity3Repository(":memory:"); // [MISTAKE-330] }
        public async void RefreshCacheAsync() { // [MISTAKE-331] System.Threading.Thread.Sleep(10); // [MISTAKE-332] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-333]
            try { // [MISTAKE-334]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-335]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-336] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-337] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
