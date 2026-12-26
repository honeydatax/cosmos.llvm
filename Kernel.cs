using Cosmos.HAL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Sys = Cosmos.System;


namespace LLVMVirtualMachine
{
    public class Kernel : Sys.Kernel
    {
        Sys.FileSystem.CosmosVFS fs;

        Dictionary<string, int> registers =
            new Dictionary<string, int>();

        Dictionary<string, int> memory =
            new Dictionary<string, int>();

        string[] program;
        int pc;
        bool running;

        protected override void BeforeRun()
        {
            fs = new Sys.FileSystem.CosmosVFS();
            Sys.FileSystem.VFS.VFSManager.RegisterVFS(fs);


            Console.BackgroundColor=ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            

            
        }

        protected override void Run()
        {
            Console.Write("File name: ");
            string filename = "0:\\" + Console.ReadLine();

            if (filename == null || filename.Length == 0)
                filename = "my.asm";

            string[] lines = new string[3000];

            // Load existing file or create an empty document
            string[] lines2 = new string[0];
            if (File.Exists(filename))
            {
                string content = File.ReadAllText(filename);
                content = content.Replace("\r", "");
                string[] parts = content.Split('\n');
                program = new string[parts.Length];
                string s = "";
                int Counters = 0;
                foreach (string line in parts)
                {
                    s = line.Trim();
                    if (s != "")
                    {
                        program[Counters] = s;

                        Counters++;
                    }
                }
            }
                        
             

            registers.Clear();
            memory.Clear();

            pc = 0;
            running = true;

            while (running && pc < program.Length)
            {
                Execute(program[pc]);
                pc++;
            }

            Console.WriteLine();
            Console.WriteLine("VM finished.");
            Console.ReadLine();
            running = false;
        }

        void Execute(string instruction)
        {
            string[] p = instruction.Split(' ');

            if (p.Length == 0)
                return;

            switch (p[0])
            {
                case "alloca":
                    memory[p[1]] = 0;
                    break;

                case "store":
                    memory[p[2]] = GetValue(p[1]);
                    break;

                case "load":
                    registers[p[2]] = memory[p[1]];
                    break;

                case "add":
                    registers[p[3]] =
                        GetValue(p[1]) + GetValue(p[2]);
                    break;

                case "sub":
                    registers[p[3]] =
                        GetValue(p[1]) - GetValue(p[2]);
                    break;

                case "mul":
                    registers[p[3]] =
                        GetValue(p[1]) * GetValue(p[2]);
                    break;

                case "sdiv":
                    int divisor = GetValue(p[2]);

                    if (divisor == 0)
                        throw new Exception("Division by zero");

                    registers[p[3]] =
                        GetValue(p[1]) / divisor;
                    break;

                case "icmp":
                    registers[p[4]] =
                        GetValue(p[2]) == GetValue(p[3]) ? 1 : 0;
                    break;

                case "print":
                    Console.WriteLine(GetValue(p[1]));
                    break;

                case "ret":
                    running = false;
                    break;
            }
        }

        int GetValue(string value)
        {
            int number;

            if (int.TryParse(value, out number))
                return number;

            if (registers.ContainsKey(value))
                return registers[value];

            if (memory.ContainsKey(value))
                return memory[value];

            throw new Exception("Unknown value: " + value);
        }
    }
}
