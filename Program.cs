using System;
using System.IO.Ports;

class Program
{
    static SerialPort port;

    static void Main()
    {
        port = new SerialPort("COM3", 9600);

        port.DataReceived += Port_DataReceived;

        try
        {
            port.Open();
            Console.WriteLine("Echo server started on COM3...");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error opening port: " + ex.Message);
            return;
        }

        Console.ReadLine();
    }

    private static void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            string data = port.ReadExisting();

            Console.WriteLine("Received: " + data);

            port.Write(data);

            Console.WriteLine("Sent: " + data);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}