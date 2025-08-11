
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity28Service
    {
        private readonly Entity8Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-374]
        public Entity28Service() { _repo = new Entity8Repository(":memory:"); // [MISTAKE-375] }
        public async void RefreshCacheAsync() { // [MISTAKE-376] System.Threading.Thread.Sleep(10); // [MISTAKE-377] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-378]
            try { // [MISTAKE-379]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-380]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-381] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-382] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
