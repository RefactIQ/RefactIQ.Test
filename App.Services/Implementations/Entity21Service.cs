
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity21Service
    {
        private readonly Entity1Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-311]
        public Entity21Service() { _repo = new Entity1Repository(":memory:"); // [MISTAKE-312] }
        public async void RefreshCacheAsync() { // [MISTAKE-313] System.Threading.Thread.Sleep(10); // [MISTAKE-314] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-315]
            try { // [MISTAKE-316]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-317]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-318] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-319] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
