
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity7Service
    {
        private readonly Entity7Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-185]
        public Entity7Service() { _repo = new Entity7Repository(":memory:"); // [MISTAKE-186] }
        public async void RefreshCacheAsync() { // [MISTAKE-187] System.Threading.Thread.Sleep(10); // [MISTAKE-188] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-189]
            try { // [MISTAKE-190]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-191]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-192] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-193] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
