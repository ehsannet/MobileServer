using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MobileServer.Services;
using System.Net.Sockets;
using System.Net;
using Avalonia.Remote.Protocol.Designer;
using System.Text;
using System.IO;
using Tmds.DBus.Protocol;
using System.Runtime.Serialization;
using Avalonia.Media;
using Avalonia.Controls.Embedding.Offscreen;
using MobileServer.Models;

namespace MobileServer.Network
{
    public class ServerHost
    {
       public byte[]? readd;
       public byte[]? writed;
       public NetworkStream stream = null!;
       public TcpClient client = null!;
       public TcpListener ip;
       public bool testsoket;
       public int get;
       public byte[]? fileN;

       public ServerHost()
        {
            ip = new TcpListener(IPAddress.Loopback,5000);
            System.Console.WriteLine("starting server!");
            ip.Start();
        }
        public async Task MethodManager()
        {
            System.Console.WriteLine("waiting for client!");
            while (true)
            {
                client = await ip.AcceptTcpClientAsync();
                stream = client.GetStream();
                System.Console.WriteLine("connected!");
                await StartingServerMethods();
                client.Close();
            }
            
        }
       public async Task StartingServerMethods()
        {
            testsoket = true;
            Task reader = Task.Run(readdata);
            Task writer = Task.Run(writedata);
            Task fileget = Task.Run(getfile);
            await Task.WhenAny(reader,writer,fileget);
        }
        public void writedata()
        {
            byte[] readd = Encoding.UTF8.GetBytes("you connected to server! hello!:");
             stream.Write(readd,0,readd.Length);
             while (testsoket == true)
             {
                string? txt = Console.ReadLine();
                readd = Encoding.UTF8.GetBytes(txt);
                stream.Write(readd,0,readd.Length);
             }
        }
        public void readdata()
        {
            while(testsoket == true)
            {
            byte[] b = new byte[256];
             get = stream.Read(b,0,b.Length);
            string text = Encoding.UTF8.GetString(b,0,b.Length);
            System.Console.WriteLine(text);
            }
        }
        public void stopserver()
        {
            ip.Stop();
            testsoket = false;
            System.Console.WriteLine("server is closed");
        }
        public async Task getfile()
        {   // کلاس binaryreader یک کلاس برای خواندن بایت های فایل هنگام ارسال توسط کلاینت است
            BinaryReader reader = new BinaryReader(stream);
            int file = reader.ReadInt32();
            string filename = Encoding.UTF8.GetString(fileN = reader.ReadBytes(file));
            long file2 = reader.ReadInt64();
            string p = Directory.GetCurrentDirectory();
            string Tpath = Path.Combine(p,filename);
            var orginalfile = new FileInfo(Tpath);
            using var of = orginalfile.Create();
            for (long i = file2; i >= 0; i--)
            {
                int mmm = (int)file2 - 2;
                fileN = reader.ReadBytes(Math.Min(2,mmm));
                of.Write(fileN,0,fileN.Length);
            }
            FileManager.SendFileToOrginalPath(filename,p);
        }
    }
}