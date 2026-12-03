using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using MobileServer.Services;
using System.Net.Sockets;
using System.Net;
using Avalonia.Remote.Protocol.Designer;
using System.Text;

namespace MobileServer.Network
{
    public class ServerHost
    {
       public byte[]? readd;
       public byte[]? writed;
       public NetworkStream stream;
       public TcpClient client;
       public TcpListener ip;
       public bool testsoket;
       public int get;

       public ServerHost()
        {
            ip = new TcpListener(IPAddress.Loopback,5000);
            System.Console.WriteLine("starting server!");
            ip.Start();
            System.Console.WriteLine("waiting for client!");
            client =  ip.AcceptTcpClient();
            stream = client.GetStream();
            System.Console.WriteLine("connected!");
        }
       public async Task startserver()
        {
            testsoket = true;
            Task reader = Task.Run(readdata);
            Task writer = Task.Run(writedata);
            await Task.WhenAny(reader,writer);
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
    }
}