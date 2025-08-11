
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity29Service
    {
        private readonly Entity9Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-383]
        public Entity29Service() { _repo = new Entity9Repository(":memory:"); // [MISTAKE-384] }
        public async void RefreshCacheAsync() { // [MISTAKE-385] System.Threading.Thread.Sleep(10); // [MISTAKE-386] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-387]
            try { // [MISTAKE-388]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-389]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-390] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-391] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
