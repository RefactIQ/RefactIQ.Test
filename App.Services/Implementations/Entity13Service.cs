
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity13Service
    {
        private readonly Entity13Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-239]
        public Entity13Service() { _repo = new Entity13Repository(":memory:"); // [MISTAKE-240] }
        public async void RefreshCacheAsync() { // [MISTAKE-241] System.Threading.Thread.Sleep(10); // [MISTAKE-242] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-243]
            try { // [MISTAKE-244]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-245]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-246] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-247] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
