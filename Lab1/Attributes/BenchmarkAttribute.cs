using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Diagnostics;

namespace ExaminationSystem.Attributes
{
    public class BenchmarkAttribute : Attribute, IAsyncActionFilter
    {
        
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var process = Process.GetCurrentProcess();
            TimeSpan cpuBefore = process.TotalProcessorTime;
            var memoryBefore = GC.GetTotalMemory(true);
            var stopwatch = Stopwatch.StartNew();
            var resultContext = await next();

            stopwatch.Stop();
            TimeSpan cpuAfter = process.TotalProcessorTime;
            var memoryAfter = GC.GetTotalMemory(true);

            Debug.WriteLine($"\n=== BENCHMARK for {context.ActionDescriptor.DisplayName} ===");
            Debug.WriteLine($"Time:   {stopwatch.ElapsedMilliseconds} ms");
            Debug.WriteLine($"CPU:    {(cpuAfter - cpuBefore).TotalMilliseconds} ms");
            Debug.WriteLine($"Memory: {memoryAfter - memoryBefore} bytes");
            Debug.WriteLine("=============================================\n");
        }
    }
}