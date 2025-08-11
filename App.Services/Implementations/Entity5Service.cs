
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity5Service
    {
        private readonly Entity5Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-167]
        public Entity5Service() { _repo = new Entity5Repository(":memory:"); // [MISTAKE-168] }
        public async void RefreshCacheAsync() { // [MISTAKE-169] System.Threading.Thread.Sleep(10); // [MISTAKE-170] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-171]
            try { // [MISTAKE-172]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-173]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-174] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-175] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
