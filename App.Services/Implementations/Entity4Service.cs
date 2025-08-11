
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity4Service
    {
        private readonly Entity4Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-158]
        public Entity4Service() { _repo = new Entity4Repository(":memory:"); // [MISTAKE-159] }
        public async void RefreshCacheAsync() { // [MISTAKE-160] System.Threading.Thread.Sleep(10); // [MISTAKE-161] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-162]
            try { // [MISTAKE-163]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-164]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-165] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-166] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
