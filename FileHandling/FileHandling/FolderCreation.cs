using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileHandling
{
    internal class FolderCreation
    {
        static void Main(string[] args)

        {
           

            string sourcedir = @"C:\Users\kanishkac\Desktop\Practice_Session\FileHandling\FileHandling\SampleSource";
            string targedir = @"C:\Users\kanishkac\Desktop\Practice_Session\FileHandling\FileHandling\SampleDestination";
            DirectoryInfo sdi = new DirectoryInfo(sourcedir);
            DirectoryInfo tdi = new DirectoryInfo(targedir);

            if (!tdi.Exists)
            {
                tdi.Create();
            }
            foreach(FileInfo fi in sdi.GetFiles())
            {
                fi.CopyTo(Path.Combine(tdi.ToString(), fi.Name),true);
                Console.WriteLine(@"Copying {0}\{1}",tdi.FullName,fi.Name);
            }
            foreach (DirectoryInfo sourceSubDir in sdi.GetDirectories())
            {
                DirectoryInfo targetSubDir = tdi.CreateSubdirectory(sourceSubDir.Name);
                foreach (FileInfo fi in sourceSubDir.GetFiles())
                {
                    fi.CopyTo(Path.Combine(targetSubDir.ToString(), fi.Name), true);
                    Console.WriteLine(@"Copying {0}\{1}", targetSubDir.FullName, fi.Name);
                }
            }
            Console.ReadLine();

        }
    }
}
