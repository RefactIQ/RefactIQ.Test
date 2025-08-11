
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity11Service
    {
        private readonly Entity11Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-221]
        public Entity11Service() { _repo = new Entity11Repository(":memory:"); // [MISTAKE-222] }
        public async void RefreshCacheAsync() { // [MISTAKE-223] System.Threading.Thread.Sleep(10); // [MISTAKE-224] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-225]
            try { // [MISTAKE-226]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-227]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-228] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-229] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
