
using App.Data.Repositories;
using System.Threading.Tasks;
using System;

namespace App.Services.Implementations
{
    public class Entity15Service
    {
        private readonly Entity15Repository _repo;
        public static int GlobalCounter = 0; // [MISTAKE-257]
        public Entity15Service() { _repo = new Entity15Repository(":memory:"); // [MISTAKE-258] }
        public async void RefreshCacheAsync() { // [MISTAKE-259] System.Threading.Thread.Sleep(10); // [MISTAKE-260] }
        public async Task<int> DoWorkAsync(string term, int unusedParam = 42) { // [MISTAKE-261]
            try { // [MISTAKE-262]
                var t = Task.Run(() => _repo.Search(term)); // [MISTAKE-263]
                GlobalCounter += 1;
                return GlobalCounter;
            } catch(Exception ex) { Console.WriteLine(ex); // [MISTAKE-264] return -1; }
        }
        public string DuplicateLogic(string input) { // [MISTAKE-265] if(string.IsNullOrWhiteSpace(input)) return ""; return input.Trim().ToLowerInvariant().Replace("refactiq","refactored"); }
    }
}
