
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity22Service
    {
        private readonly Entity2Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-320]
        public Entity22Service() { _repo = new Entity2Repository(":memory:"); // [MISTAKE-321] }
        public async void RefreshCacheAsync() { // [MISTAKE-322] System.Threading.Thread.Sleep(10); // [MISTAKE-323] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-324]
            try { // [MISTAKE-325]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-326]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-327] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-328] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
