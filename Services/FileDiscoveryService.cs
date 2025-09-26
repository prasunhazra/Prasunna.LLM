using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Prasunna.LLM.Services
{
    public class FileDiscoveryService
    {
        public IEnumerable<string> FindFiles(string[] drives)
        {
            var files = new ConcurrentBag<string>();
            var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };

            Parallel.ForEach(drives, parallelOptions, drive =>
            {
                var dirs = new Stack<string>();
                dirs.Push(drive);

                while (dirs.Count > 0)
                {
                    string currentDir = dirs.Pop();

                    string[] subDirs;
                    try
                    {
                        subDirs = Directory.GetDirectories(currentDir);
                    }
                    catch
                    {
                        continue;
                    }

                    foreach (var subDir in subDirs)
                    {
                        dirs.Push(subDir);
                    }

                    string[] currentFiles;
                    try
                    {
                        currentFiles = Directory.GetFiles(currentDir);
                    }
                    catch
                    {
                        continue;
                    }

                    foreach (var file in currentFiles)
                    {
                        try
                        {
                            files.Add(file);
                        }
                        catch { /* Skip problematic file */ }
                    }
                }
            });

            return files;
        }

    }
}