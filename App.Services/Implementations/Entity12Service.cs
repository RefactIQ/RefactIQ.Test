
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity12Service
    {
        private readonly Entity12Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-230]
        public Entity12Service() { _repo = new Entity12Repository(":memory:"); // [MISTAKE-231] }
        public async void RefreshCacheAsync() { // [MISTAKE-232] System.Threading.Thread.Sleep(10); // [MISTAKE-233] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-234]
            try { // [MISTAKE-235]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-236]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-237] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-238] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
