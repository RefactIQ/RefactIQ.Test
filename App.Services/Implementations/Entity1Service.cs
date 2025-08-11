
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity1Service
    {
        private readonly Entity1Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-131]
        public Entity1Service() { _repo = new Entity1Repository(":memory:"); // [MISTAKE-132] }
        public async void RefreshCacheAsync() { // [MISTAKE-133] System.Threading.Thread.Sleep(10); // [MISTAKE-134] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-135]
            try { // [MISTAKE-136]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-137]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-138] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-139] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
