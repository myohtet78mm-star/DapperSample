// See https://aka.ms/new-console-template for more information
using TB5.ConsoleApp.DapperSample.DapperSample;
Console.WriteLine("Hello, World!");

DapperService service = new DapperService();
service.Read();
service.Create();
service.Edit();

Console.ReadLine();
