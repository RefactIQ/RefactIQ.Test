
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity8Service
    {
        private readonly Entity8Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-194]
        public Entity8Service() { _repo = new Entity8Repository(":memory:"); // [MISTAKE-195] }
        public async void RefreshCacheAsync() { // [MISTAKE-196] System.Threading.Thread.Sleep(10); // [MISTAKE-197] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-198]
            try { // [MISTAKE-199]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-200]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-201] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-202] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
