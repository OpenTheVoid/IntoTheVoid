// Decompiled with JetBrains decompiler
// Type: FileTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
public class FileTool
{
  public static void CreatFilePath(string filepath)
  {
    FileTool.CreatPath(Path.GetDirectoryName(filepath));
  }

  public static void CreatPath(string path)
  {
    if (Directory.Exists(path))
      return;
    Directory.CreateDirectory(path);
  }

  public static void DeleteDirectory(string path)
  {
    foreach (string directory in Directory.GetDirectories(path))
    {
      if (Directory.Exists(directory))
        Directory.Delete(directory, true);
    }
    foreach (string file in Directory.GetFiles(path))
    {
      if (File.Exists(file))
        File.Delete(file);
    }
  }

  public static void CopyDirectory(string sourcePath, string destinationPath)
  {
    DirectoryInfo directoryInfo = new DirectoryInfo(sourcePath);
    Directory.CreateDirectory(destinationPath);
    foreach (FileSystemInfo fileSystemInfo in directoryInfo.GetFileSystemInfos())
    {
      string str = Path.Combine(destinationPath, fileSystemInfo.Name);
      if (fileSystemInfo is FileInfo)
      {
        File.Copy(fileSystemInfo.FullName, str);
      }
      else
      {
        Directory.CreateDirectory(str);
        FileTool.CopyDirectory(fileSystemInfo.FullName, str);
      }
    }
  }

  public static void SafeDeleteDirectory(string path)
  {
    foreach (string directory in Directory.GetDirectories(path))
    {
      if (Directory.Exists(directory))
      {
        FileTool.SafeDeleteDirectory(directory);
        try
        {
          Directory.Delete(directory, false);
        }
        catch
        {
        }
      }
    }
    foreach (string file in Directory.GetFiles(path))
    {
      if (File.Exists(file))
      {
        try
        {
          File.Delete(file);
        }
        catch
        {
        }
      }
    }
  }

  public static void SafeCopyDirectory(string sourcePath, string destinationPath)
  {
    DirectoryInfo directoryInfo = new DirectoryInfo(sourcePath);
    Directory.CreateDirectory(destinationPath);
    foreach (FileSystemInfo fileSystemInfo in directoryInfo.GetFileSystemInfos())
    {
      string str = Path.Combine(destinationPath, fileSystemInfo.Name);
      if (fileSystemInfo is FileInfo)
      {
        try
        {
          File.Copy(fileSystemInfo.FullName, str);
        }
        catch
        {
        }
      }
      else
      {
        Directory.CreateDirectory(str);
        FileTool.SafeCopyDirectory(fileSystemInfo.FullName, str);
      }
    }
  }

  public static string RemoveExpandName(string name)
  {
    if (Path.HasExtension(name))
      name = Path.ChangeExtension(name, (string) null);
    return name;
  }

  public static string GetExpandName(string name) => Path.GetExtension(name);

  public static string GetFileNameByPath(string path) => new FileInfo(path).Name;

  public static string GetFileNameBySring(string path)
  {
    string[] strArray = path.Split('/', StringSplitOptions.None);
    return strArray[strArray.Length - 1];
  }

  public static string GetUpperPath(string path)
  {
    int length = path.LastIndexOf('/');
    return length != -1 ? path.Substring(0, length) : "";
  }

  public static void ChangeFileName(string path, string newName)
  {
    if (!File.Exists(path))
      return;
    File.Move(path, newName);
  }

  public static void ConvertFileEncoding(
    string sourceFile,
    string destFile,
    Encoding targetEncoding)
  {
    destFile = string.IsNullOrEmpty(destFile) ? sourceFile : destFile;
    Encoding encodingType = FileTool.GetEncodingType(sourceFile);
    File.WriteAllText(destFile, File.ReadAllText(sourceFile, encodingType), targetEncoding);
  }

  public static Encoding GetEncodingType(string FILE_NAME)
  {
    FileStream fs = new FileStream(FILE_NAME, FileMode.Open, FileAccess.Read);
    Encoding encodingType = FileTool.GetEncodingType(fs);
    fs.Close();
    return encodingType;
  }

  public static Encoding GetEncodingType(FileStream fs)
  {
    Encoding encodingType = Encoding.Default;
    BinaryReader binaryReader = new BinaryReader((Stream) fs, Encoding.Default);
    int result;
    int.TryParse(fs.Length.ToString(), out result);
    byte[] data = binaryReader.ReadBytes(result);
    if (FileTool.IsUTF8Bytes(data) || data[0] == (byte) 239 && data[1] == (byte) 187 && data[2] == (byte) 191)
      encodingType = Encoding.UTF8;
    else if (data[0] == (byte) 254 && data[1] == byte.MaxValue && data[2] == (byte) 0)
      encodingType = Encoding.BigEndianUnicode;
    else if (data[0] == byte.MaxValue && data[1] == (byte) 254 && data[2] == (byte) 65)
      encodingType = Encoding.Unicode;
    binaryReader.Close();
    return encodingType;
  }

  private static bool IsUTF8Bytes(byte[] data)
  {
    int num1 = 1;
    for (int index = 0; index < data.Length; ++index)
    {
      byte num2 = data[index];
      if (num1 == 1)
      {
        if (num2 >= (byte) 128 /*0x80*/)
        {
          while (((int) (num2 <<= 1) & 128 /*0x80*/) != 0)
            ++num1;
          if (num1 == 1 || num1 > 6)
            return false;
        }
      }
      else
      {
        if (((int) num2 & 192 /*0xC0*/) != 128 /*0x80*/)
          return false;
        --num1;
      }
    }
    if (num1 > 1)
      throw new Exception("非预期的byte格式");
    return true;
  }

  public static void RecursionFileExecute(string path, string expandName, FileExecuteHandle handle)
  {
    foreach (string file in Directory.GetFiles(path))
    {
      try
      {
        if (expandName != null)
        {
          if (file.EndsWith("." + expandName))
            handle(file);
        }
        else
          handle(file);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"RecursionFileExecute Error :{file} Exception:{ex.ToString()}");
      }
    }
    foreach (string directory in Directory.GetDirectories(path))
      FileTool.RecursionFileExecute(directory, expandName, handle);
  }

  public static List<string> GetAllFileNamesByPath(string path, string[] expandNames = null)
  {
    List<string> list = new List<string>();
    FileTool.RecursionFind(list, path, expandNames);
    return list;
  }

  private static void RecursionFind(List<string> list, string path, string[] expandNames)
  {
    foreach (string file in Directory.GetFiles(path))
    {
      if (FileTool.ExpandFilter(file, expandNames))
        list.Add(file);
    }
    foreach (string directory in Directory.GetDirectories(path))
      FileTool.RecursionFind(list, directory, expandNames);
  }

  private static bool ExpandFilter(string name, string[] expandNames)
  {
    if (expandNames == null)
      return true;
    if (expandNames.Length == 0)
      return !name.Contains(".");
    for (int index = 0; index < expandNames.Length; ++index)
    {
      if (name.EndsWith("." + expandNames[index]))
        return true;
    }
    return false;
  }
}
