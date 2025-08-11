
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity14Service
    {
        private readonly Entity14Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-248]
        public Entity14Service() { _repo = new Entity14Repository(":memory:"); // [MISTAKE-249] }
        public async void RefreshCacheAsync() { // [MISTAKE-250] System.Threading.Thread.Sleep(10); // [MISTAKE-251] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-252]
            try { // [MISTAKE-253]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-254]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-255] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-256] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
