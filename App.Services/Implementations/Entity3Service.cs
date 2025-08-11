
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity3Service
    {
        private readonly Entity3Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-149]
        public Entity3Service() { _repo = new Entity3Repository(":memory:"); // [MISTAKE-150] }
        public async void RefreshCacheAsync() { // [MISTAKE-151] System.Threading.Thread.Sleep(10); // [MISTAKE-152] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-153]
            try { // [MISTAKE-154]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-155]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-156] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-157] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
