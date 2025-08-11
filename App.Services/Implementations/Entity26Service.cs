
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity26Service
    {
        private readonly Entity6Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-356]
        public Entity26Service() { _repo = new Entity6Repository(":memory:"); // [MISTAKE-357] }
        public async void RefreshCacheAsync() { // [MISTAKE-358] System.Threading.Thread.Sleep(10); // [MISTAKE-359] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-360]
            try { // [MISTAKE-361]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-362]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-363] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-364] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
