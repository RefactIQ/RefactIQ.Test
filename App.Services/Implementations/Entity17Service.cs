
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity17Service
    {
        private readonly Entity17Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-275]
        public Entity17Service() { _repo = new Entity17Repository(":memory:"); // [MISTAKE-276] }
        public async void RefreshCacheAsync() { // [MISTAKE-277] System.Threading.Thread.Sleep(10); // [MISTAKE-278] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-279]
            try { // [MISTAKE-280]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-281]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-282] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-283] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
