using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

public static class Logger
{
    public static void Log(string message)
    {
        File.AppendAllText("log.txt", message + "\n");
    }
}