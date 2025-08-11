
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity10Service
    {
        private readonly Entity10Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-212]
        public Entity10Service() { _repo = new Entity10Repository(":memory:"); // [MISTAKE-213] }
        public async void RefreshCacheAsync() { // [MISTAKE-214] System.Threading.Thread.Sleep(10); // [MISTAKE-215] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-216]
            try { // [MISTAKE-217]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-218]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-219] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-220] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
