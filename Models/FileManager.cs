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
        
        public static void SendFileToOrginalPath(string fname,string fpath)
        {
            string tempath = Path.Combine(fpath,fname);
            string orginalpath = Path.Combine("/home/ehsan/Documents/",fname);
            File.Move(tempath,orginalpath);
        }
        


    }
}