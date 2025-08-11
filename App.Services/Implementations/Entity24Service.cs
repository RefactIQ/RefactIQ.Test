
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity24Service
    {
        private readonly Entity4Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-338]
        public Entity24Service() { _repo = new Entity4Repository(":memory:"); // [MISTAKE-339] }
        public async void RefreshCacheAsync() { // [MISTAKE-340] System.Threading.Thread.Sleep(10); // [MISTAKE-341] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-342]
            try { // [MISTAKE-343]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-344]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-345] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-346] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
