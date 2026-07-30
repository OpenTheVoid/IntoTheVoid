// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.FileManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.IO;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Data;

internal static class FileManager
{
  internal const string ProjectSettingFile = "jahro-settings";
  private const string ProjectSettingPath = "Assets/JahroConsole/Resources";
  private const string AssetsFolder = "Assets";
  private const string JahroConsoleAssetsFolder = "JahroConsole";

  internal static void SaveToLocalSavesFile(string data)
  {
    FileStream fileStream = File.Open(FileManager.GetLocalSavesFilePath(), FileMode.Create, FileAccess.Write);
    using (StreamWriter streamWriter = new StreamWriter((Stream) fileStream))
      streamWriter.Write(data);
    fileStream.Close();
  }

  internal static string ReadLocalSaveFromFile(out bool dataLoaded)
  {
    string str = string.Empty;
    string localSavesFilePath = FileManager.GetLocalSavesFilePath();
    if (!File.Exists(localSavesFilePath))
    {
      dataLoaded = false;
      return (string) null;
    }
    FileStream fileStream = File.Open(localSavesFilePath, FileMode.Open);
    using (StreamReader streamReader = new StreamReader((Stream) fileStream))
      str = streamReader.ReadToEnd();
    fileStream.Close();
    dataLoaded = !string.IsNullOrEmpty(str);
    return str;
  }

  internal static void ValidateSettingsFile(ProjectSettings settings)
  {
  }

  private static string GetLocalSavesFilePath()
  {
    string persistentDataPath = Application.persistentDataPath;
    string str1 = "state-save.dat";
    string str2 = Path.DirectorySeparatorChar.ToString();
    string str3 = str1;
    return persistentDataPath + str2 + str3;
  }
}
