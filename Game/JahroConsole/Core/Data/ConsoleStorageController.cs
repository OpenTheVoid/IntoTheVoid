// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.ConsoleStorageController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Logging;
using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Data;

public class ConsoleStorageController
{
  private static ConsoleStorageController _instance;
  private ConsoleStorage _storage;
  internal Action<ConsoleStorage> OnStorageLoad = (Action<ConsoleStorage>) (_param1 => { });
  internal Action<ConsoleStorage> OnStorageSave = (Action<ConsoleStorage>) (_param1 => { });

  internal ConsoleStorage ConsoleStorage => this._storage;

  internal static ConsoleStorageController Instance
  {
    private set => ConsoleStorageController._instance = value;
    get
    {
      if (ConsoleStorageController._instance == null)
        ConsoleStorageController._instance = new ConsoleStorageController();
      return ConsoleStorageController._instance;
    }
  }

  private ConsoleStorageController()
  {
  }

  private void ReadLocalSaves()
  {
    bool dataLoaded;
    string json = FileManager.ReadLocalSaveFromFile(out dataLoaded);
    if (dataLoaded)
    {
      try
      {
        this._storage = JsonUtility.FromJson<ConsoleStorage>(json);
      }
      catch
      {
        Jahro.LogError(MessagesResource.LogSavesParsingError);
        this._storage = new ConsoleStorage();
      }
    }
    else
    {
      Jahro.LogDebug(MessagesResource.LogSavesLoadingError);
      this._storage = new ConsoleStorage();
    }
    this._storage.ProjectSettings = ConsoleStorageController.ReadOrCreateProjectSettings();
    this.OnStorageLoad(this._storage);
  }

  private void WriteLocalSaves()
  {
    this.OnStorageSave(this._storage);
    FileManager.SaveToLocalSavesFile(JsonUtility.ToJson((object) this._storage, true));
  }

  public static ProjectSettings ReadOrCreateProjectSettings()
  {
    ProjectSettings settings = (ProjectSettings) null;
    if ((UnityEngine.Object) settings == (UnityEngine.Object) null)
      settings = ProjectSettings.CreateDefault();
    FileManager.ValidateSettingsFile(settings);
    return settings;
  }

  internal static void LoadState() => ConsoleStorageController.Instance.ReadLocalSaves();

  internal static void SaveState() => ConsoleStorageController.Instance.WriteLocalSaves();

  internal static void Release()
  {
    ConsoleStorageController.Instance = (ConsoleStorageController) null;
  }
}
