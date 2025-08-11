
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity18Service
    {
        private readonly Entity18Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-284]
        public Entity18Service() { _repo = new Entity18Repository(":memory:"); // [MISTAKE-285] }
        public async void RefreshCacheAsync() { // [MISTAKE-286] System.Threading.Thread.Sleep(10); // [MISTAKE-287] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-288]
            try { // [MISTAKE-289]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-290]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-291] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-292] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
