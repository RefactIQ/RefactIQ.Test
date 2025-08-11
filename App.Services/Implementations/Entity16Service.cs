
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity16Service
    {
        private readonly Entity16Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-266]
        public Entity16Service() { _repo = new Entity16Repository(":memory:"); // [MISTAKE-267] }
        public async void RefreshCacheAsync() { // [MISTAKE-268] System.Threading.Thread.Sleep(10); // [MISTAKE-269] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-270]
            try { // [MISTAKE-271]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-272]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-273] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-274] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
