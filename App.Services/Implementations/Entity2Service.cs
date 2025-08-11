
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity2Service
    {
        private readonly Entity2Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-140]
        public Entity2Service() { _repo = new Entity2Repository(":memory:"); // [MISTAKE-141] }
        public async void RefreshCacheAsync() { // [MISTAKE-142] System.Threading.Thread.Sleep(10); // [MISTAKE-143] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-144]
            try { // [MISTAKE-145]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-146]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-147] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-148] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
