
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity19Service
    {
        private readonly Entity19Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-293]
        public Entity19Service() { _repo = new Entity19Repository(":memory:"); // [MISTAKE-294] }
        public async void RefreshCacheAsync() { // [MISTAKE-295] System.Threading.Thread.Sleep(10); // [MISTAKE-296] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-297]
            try { // [MISTAKE-298]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-299]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-300] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-301] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
