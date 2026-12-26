using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using static Opalo.Common.Constants;

namespace Opalo.Common.Helpers
{
    public static class AppLifeCycleUtil
    {
        public static bool IsAppMutexRunning(string mutexName)
        {
            Mutex mutex = null;
            try
            {
                return Mutex.TryOpenExisting(mutexName, out mutex);
            }
            finally
            {
                mutex?.Dispose();
            }
        }

        public static bool IsAppProcessRunning(string processName) => 
            Process.GetProcessesByName(processName).Count() != 0;

        public static bool IsNamedPipeExists(string pipeName) => 
            Directory.GetFiles("\\\\.\\pipe\\").Any(f => f.Equals("\\\\.\\pipe\\" + pipeName));

        public static OpaloAppVer GetRunningOpaloAppVer()
        {
            if (IsAppMutexRunning(SingleInstance.UniqueAppName))
            {
                return IsNamedPipeExists(SingleInstance.GrpcPipeServerName) ? OpaloAppVer.v2 : OpaloAppVer.v1;
            }
            return OpaloAppVer.nil;
        }

        public enum OpaloAppVer
        {
            nil,
            v1,
            v2
        }
    }
}