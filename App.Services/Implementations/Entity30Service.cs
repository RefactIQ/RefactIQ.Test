
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity30Service
    {
        private readonly Entity10Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-392]
        public Entity30Service() { _repo = new Entity10Repository(":memory:"); // [MISTAKE-393] }
        public async void RefreshCacheAsync() { // [MISTAKE-394] System.Threading.Thread.Sleep(10); // [MISTAKE-395] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-396]
            try { // [MISTAKE-397]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-398]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-399] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-400] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
