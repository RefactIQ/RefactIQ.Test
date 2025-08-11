
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity25Service
    {
        private readonly Entity5Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-347]
        public Entity25Service() { _repo = new Entity5Repository(":memory:"); // [MISTAKE-348] }
        public async void RefreshCacheAsync() { // [MISTAKE-349] System.Threading.Thread.Sleep(10); // [MISTAKE-350] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-351]
            try { // [MISTAKE-352]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-353]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-354] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-355] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
