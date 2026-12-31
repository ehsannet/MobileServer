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
       public NetworkStream stream = null!;
       public TcpClient client = null!;
       public TcpListener ip;
       public byte[]? filenamebyte;
       public enum MessageType : byte
        {
            File = 1,
            Text = 2
        }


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
            try
            {
                int type = stream.ReadByte();
            if (type == -1) return;
            switch ((MessageType)type)
            {
                case MessageType.File:
                await GetFileFromClient();
                break;
                default:
                return;
            }
            }
            catch (Exception ex) 
            {
                System.Console.WriteLine(ex);
                System.Console.WriteLine("dont worry client just disconnected no problem!!");
                throw;
            }
        }
        public void writedata()
        {
            byte[] buffer = Encoding.UTF8.GetBytes("you connected to server! hello!:");
            stream.Write(buffer,0,buffer.Length);
            while (true)
            {
               string? txt = Console.ReadLine();
               buffer = Encoding.UTF8.GetBytes(txt);
               stream.Write(buffer,0,buffer.Length);
            }
        }
        public void readdata()
        {
            while(true)
            {
            byte[] buffer = new byte[256];
            int get = stream.Read(buffer,0,buffer.Length);
            string text = Encoding.UTF8.GetString(buffer,0,buffer.Length);
            System.Console.WriteLine(text);
            }
        }
        public void stopserver()
        {
            ip.Stop();
            System.Console.WriteLine("server is closed");
        }
        public async Task GetFileFromClient()
        {   // کلاس binaryreader یک کلاس برای خواندن بایت های فایل هنگام ارسال توسط کلاینت است
           try
           {
            BinaryReader streamreader = new BinaryReader(stream);
            int fnamelength = streamreader.ReadInt32();
            filenamebyte = streamreader.ReadBytes(fnamelength);
            string filename = Encoding.UTF8.GetString(filenamebyte);
            long fsizelength = streamreader.ReadInt64();
            byte[] buffer = new byte[80000];
            if ( fnamelength <= 0 || fnamelength > 255)
            {
                byte[] readd = Encoding.UTF8.GetBytes("your file name size is Illegal!!");
                stream.Write(readd,0,readd.Length);
                System.Console.WriteLine("client file name size is Illegal!!");
                return;
            }
            else
            {
                string currentdir = Directory.GetCurrentDirectory();
                string tempath = Path.Combine(currentdir,filename);
                var originalfile = new FileInfo(tempath);
                using var of = originalfile.Create();
                long wfile = fsizelength;
               while (wfile != 0)
               {
                    int count = (int)Math.Min(buffer.Length,wfile);
                    int read = streamreader.Read(buffer,0,count);
                if (read == 0)
                {
                    System.Console.WriteLine("connection from client is closed!!");
                    of.Close();
                    originalfile.Delete();
                    return;
                }
                else
                {
                    of.Write(buffer,0,read);
                    wfile -= read;
                }
               }
            of.Close();
            FileManager.SendFileToOriginalPath(filename,currentdir,fsizelength);
            }
           }
           catch (Exception ex)
           {
            System.Console.WriteLine(ex);
           }
        }
    }
}