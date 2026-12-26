using System;
using System.Collections.Generic;
using System.Text;
using Sys = Cosmos.System;


using System;
using System.Collections.Generic;
//using Cosmos.System;

namespace LLVMVirtualMachine
{
    public class Kernel : Sys.Kernel
    {
        Dictionary<string, int> registers =
            new Dictionary<string, int>();

        Dictionary<string, int> memory =
            new Dictionary<string, int>();

        string[] program;
        int pc;
        bool running;

        protected override void BeforeRun()
        {
            Console.BackgroundColor=ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            

            program = new string[]
            {
                "alloca a",
                "alloca b",
                "store 10 a",
                "store 20 b",
                "load a r1",
                "load b r2",
                "add r1 r2 r3",
                "mul r3 2 r4",
                "print r4",
                "ret"
            };

            Console.WriteLine("Program loaded.");
        }

        protected override void Run()
        {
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
