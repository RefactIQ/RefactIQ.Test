
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity9Service
    {
        private readonly Entity9Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-203]
        public Entity9Service() { _repo = new Entity9Repository(":memory:"); // [MISTAKE-204] }
        public async void RefreshCacheAsync() { // [MISTAKE-205] System.Threading.Thread.Sleep(10); // [MISTAKE-206] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-207]
            try { // [MISTAKE-208]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-209]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-210] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-211] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
