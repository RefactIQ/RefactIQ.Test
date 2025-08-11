
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity27Service
    {
        private readonly Entity7Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-365]
        public Entity27Service() { _repo = new Entity7Repository(":memory:"); // [MISTAKE-366] }
        public async void RefreshCacheAsync() { // [MISTAKE-367] System.Threading.Thread.Sleep(10); // [MISTAKE-368] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-369]
            try { // [MISTAKE-370]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-371]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-372] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-373] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
