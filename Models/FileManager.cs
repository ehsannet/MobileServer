using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MobileServer.Network;

namespace MobileServer.Models
{
    public class FileManager
    {
        
        public static void SendFileToOriginalPath(string filename,string filepath,long filesize)
        {
            string tempath = Path.Combine(filepath,filename);
            string orginalpath = Path.Combine("/home/ehsan/Documents/",filename);
            File.Move(tempath,orginalpath);
        }
        


    }
}