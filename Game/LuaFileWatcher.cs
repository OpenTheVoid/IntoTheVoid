// Decompiled with JetBrains decompiler
// Type: LuaFileWatcher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;
using XLua;

#nullable disable
public class LuaFileWatcher
{
  private static HotUpdateDelegate hotUpdateDel;
  private static DirectoryWatcher directoryWatcher;
  private static HashSet<string> _changedFiles = new HashSet<string>();

  public static void CreateLuaFileWatcher(LuaEnv luaEnv)
  {
  }

  private static void LuaFileOnChanged(object obj, FileSystemEventArgs args)
  {
    string str1 = args.FullPath.Replace(".lua.txt", "");
    if (str1.Contains("HotUpdate"))
      return;
    string str2 = str1.Substring(str1.LastIndexOf("\\") + 1);
    LuaFileWatcher._changedFiles.Add(str2);
  }

  private static void Reload()
  {
    if (LuaFileWatcher._changedFiles.Count == 0)
      return;
    LuaFileWatcher.WriteChangeFiles();
    LuaFileWatcher._changedFiles.Clear();
  }

  private static void WriteChangeFiles()
  {
    string path = Application.dataPath + "\\ABResources\\Lua\\HotUpdate\\hotupdatelist.lua.txt";
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append("local FileNameList = {\n");
    foreach (string changedFile in LuaFileWatcher._changedFiles)
    {
      if (!changedFile.Contains("HotUpdate"))
        stringBuilder.AppendLine($"    \"{changedFile}\",");
    }
    stringBuilder.AppendLine("}");
    stringBuilder.AppendLine("return FileNameList");
    File.WriteAllText(path, stringBuilder.ToString());
    using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
      fileStream.Flush(true);
    Thread.Sleep(100);
    HotUpdateDelegate hotUpdateDel = LuaFileWatcher.hotUpdateDel;
    if (hotUpdateDel == null)
      return;
    hotUpdateDel();
  }

  public static void Dispose()
  {
  }
}
