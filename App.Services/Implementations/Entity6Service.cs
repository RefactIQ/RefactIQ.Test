
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity6Service
    {
        private readonly Entity6Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-176]
        public Entity6Service() { _repo = new Entity6Repository(":memory:"); // [MISTAKE-177] }
        public async void RefreshCacheAsync() { // [MISTAKE-178] System.Threading.Thread.Sleep(10); // [MISTAKE-179] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-180]
            try { // [MISTAKE-181]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-182]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-183] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-184] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
