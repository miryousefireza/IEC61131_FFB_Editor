using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace   DXS.PCE.DataTypes
{
    public static class Utils
    {
        public static void CopyDirectory(string srcDirectory, string destDirectory)
        {
            try
            {

                if (!Directory.Exists(destDirectory))
                    Directory.CreateDirectory(destDirectory);
                foreach (string file in Directory.GetFiles(srcDirectory))
                {
                    try
                    {
                        string[] tokens = file.Split('\\');
                        string fileName = tokens[tokens.Length - 1];
                        File.Copy(file, Path.Combine(destDirectory, fileName));
                    }
                    catch (Exception e)
                    {
                        Main.Migrate.MainManager.WriteError(e);
                    }
                }
                foreach (string dir in Directory.GetDirectories(srcDirectory))
                {
                    try
                    {
                        string[] tokens = dir.Split('\\');
                        string dirName = tokens[tokens.Length - 1];
                        if (!Directory.Exists(Path.Combine(destDirectory, dirName)))
                        {
                            Directory.CreateDirectory(Path.Combine(destDirectory, dirName));
                        }
                        CopyDirectory(dir + "\\", Path.Combine(destDirectory, dirName));
                    }
                    catch (Exception e)
                    {
                        Main.Migrate.MainManager.WriteError(e);
                    }
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }
        public static string IP2IPString(uint ip)
        {
            var bytes = IPAddress2Bytes(ip);
            var res = IPBytes2IPString(bytes);
            return res;

        }

        public static string IPBytes2IPString(List<byte> ipBytes)
        {
            var s = int.Parse(ipBytes[0].ToString()).ToString() + "." +
                int.Parse(ipBytes[1].ToString()).ToString() + "." +
            int.Parse(ipBytes[2].ToString()).ToString() + "." +
            int.Parse(ipBytes[3].ToString()).ToString();
            return s;
        }

        public static uint IPString2IP(string ipString)
        {
            var bytesIp = IPString2IPBytes(ipString);
            var ip = Bytes2IPAddress(bytesIp);
            return ip;

        }
        public static List<byte> IPString2IPBytes(string ipString)
        {
            var ipBytes = ipString.Split('.');
            int w = 0;
            var res = new List<byte>();
            foreach (string ipByte in ipBytes)
            {
                var b = byte.Parse(ipByte);
                res.Add(b);
                w++;
            }
            return res;
        }
        public static uint Bytes2IPAddress(List<byte> ipBytes)
        {
            var res = (((uint)ipBytes[0]) << 24) +
                      (((uint)ipBytes[1]) << 16) +
                      (((uint)ipBytes[2]) << 8) +
                      (((uint)ipBytes[3]));

            return res;
        }
        public static byte[] ToByteArray(BitArray bits)
        {
            int numBytes = bits.Count / 8;
            if (bits.Count % 8 != 0) numBytes++;

            byte[] bytes = new byte[numBytes];
            int byteIndex = 0, bitIndex = 0;

            for (int i = 0; i < bits.Count; i++)
            {
                if (bits[i])
                    bytes[byteIndex] |= (byte)(1 << (7 - bitIndex));

                bitIndex++;
                if (bitIndex == 8)
                {
                    bitIndex = 0;
                    byteIndex++;
                }
            }

            return bytes;
        }
        public static List<byte> IPAddress2Bytes(uint ipAddress)
        {

            var devIp1 = (byte)((ipAddress & 0xFF000000) >> 24);
            var devIp2 = (byte)((ipAddress & 0x00FF0000) >> 16);
            var devIp3 = (byte)((ipAddress & 0x0000FF00) >> 8);
            var devIp4 = (byte)((ipAddress & 0x000000FF));

            var res = new List<byte>();
            res.Add(devIp1);
            res.Add(devIp2);
            res.Add(devIp3);
            res.Add(devIp4);

            return res;
        }

        public static void ChangeToNotReadonly(string fileAdrs)
        {
            if (IsReadonly(fileAdrs))
                File.SetAttributes(fileAdrs, FileAttributes.Normal);
        }

        private static bool IsReadonly(string fileAdrs)
        {
            FileAttributes attrs = File.GetAttributes(fileAdrs);

            return ((attrs & FileAttributes.ReadOnly) == FileAttributes.ReadOnly);
        }

        public static bool DeleteFile(string fileName)
        {
            try
            {
                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
            return false;
        }

        public static bool DeleteContentOfFolder(string folderName)
        {

            try
            {
                System.IO.DirectoryInfo folderInfo = new DirectoryInfo(folderName);

                foreach (FileInfo file in folderInfo.GetFiles())
                {
                    file.Delete();
                }
                foreach (DirectoryInfo dir in folderInfo.GetDirectories())
                {
                    dir.Delete(true);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }

            return false;

        }

    }
}
