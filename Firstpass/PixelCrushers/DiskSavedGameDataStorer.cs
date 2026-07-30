// Decompiled with JetBrains decompiler
// Type: PixelCrushers.DiskSavedGameDataStorer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class DiskSavedGameDataStorer : SavedGameDataStorer
{
  [Tooltip("Encrypt saved game files.")]
  public bool encrypt = true;
  [Tooltip("If encrypting, use this password.")]
  public string encryptionPassword = "My Password";
  [Tooltip("Log debug info.")]
  [SerializeField]
  private bool m_debug;
  private List<DiskSavedGameDataStorer.SavedGameInfo> m_savedGameInfo = new List<DiskSavedGameDataStorer.SavedGameInfo>();

  public bool debug
  {
    get => this.m_debug && Debug.isDebugBuild;
    set => this.m_debug = value;
  }

  public virtual void Start() => this.LoadSavedGameInfoFromFile();

  public virtual string GetSaveGameFilename(int slotNumber)
  {
    return $"{Application.persistentDataPath}/save_{slotNumber.ToString()}.dat";
  }

  public virtual string GetSavedGameInfoFilename()
  {
    return Application.persistentDataPath + "/saveinfo.dat";
  }

  public virtual void LoadSavedGameInfoFromFile()
  {
    string gameInfoFilename = this.GetSavedGameInfoFilename();
    if (string.IsNullOrEmpty(gameInfoFilename) || !File.Exists(gameInfoFilename))
      return;
    if (this.debug)
      Debug.Log((object) ("Save System: DiskSavedGameDataStorer loading " + gameInfoFilename));
    try
    {
      using (StreamReader streamReader = new StreamReader(gameInfoFilename))
      {
        this.m_savedGameInfo.Clear();
        for (int index = 0; !streamReader.EndOfStream && index < 999; ++index)
          this.m_savedGameInfo.Add(new DiskSavedGameDataStorer.SavedGameInfo(streamReader.ReadLine().Replace("<cr>", "\n")));
      }
    }
    catch (Exception ex)
    {
      Debug.Log((object) ("Save System: DiskSavedGameDataStorer - Error reading file: " + gameInfoFilename));
    }
  }

  public virtual void UpdateSavedGameInfoToFile(int slotNumber, SavedGameData savedGameData)
  {
    int index1 = slotNumber;
    for (int count = this.m_savedGameInfo.Count; count <= index1; ++count)
      this.m_savedGameInfo.Add(new DiskSavedGameDataStorer.SavedGameInfo(string.Empty));
    this.m_savedGameInfo[index1].sceneName = savedGameData != null ? savedGameData.sceneName : string.Empty;
    string gameInfoFilename = this.GetSavedGameInfoFilename();
    if (this.debug)
      Debug.Log((object) ("Save System: DiskSavedGameDataStorer updating " + gameInfoFilename));
    try
    {
      using (StreamWriter streamWriter = new StreamWriter(gameInfoFilename))
      {
        for (int index2 = 0; index2 < this.m_savedGameInfo.Count; ++index2)
          streamWriter.WriteLine(this.m_savedGameInfo[index2].sceneName.Replace("\n", "<cr>"));
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("Save System: DiskSavedGameDataStorer - Can't create file: " + gameInfoFilename));
    }
  }

  public override bool HasDataInSlot(int slotNumber)
  {
    int index = slotNumber;
    return 0 <= index && index < this.m_savedGameInfo.Count && !string.IsNullOrEmpty(this.m_savedGameInfo[index].sceneName);
  }

  public override void StoreSavedGameData(int slotNumber, SavedGameData savedGameData)
  {
    string plainText = SaveSystem.Serialize((object) savedGameData);
    if (this.debug)
      Debug.Log((object) $"Save System: DiskSavedGameDataStorer - Saving {this.GetSaveGameFilename(slotNumber)}: {plainText}");
    DiskSavedGameDataStorer.WriteStringToFile(this.GetSaveGameFilename(slotNumber), this.encrypt ? EncryptionUtility.Encrypt(plainText, this.encryptionPassword) : plainText);
    this.UpdateSavedGameInfoToFile(slotNumber, savedGameData);
  }

  public override SavedGameData RetrieveSavedGameData(int slotNumber)
  {
    string str = DiskSavedGameDataStorer.ReadStringFromFile(this.GetSaveGameFilename(slotNumber));
    if (this.encrypt)
    {
      string plainText;
      str = EncryptionUtility.TryDecrypt(str, this.encryptionPassword, out plainText) ? plainText : string.Empty;
    }
    if (this.debug)
      Debug.Log((object) $"Save System: DiskSavedGameDataStorer - Loading {this.GetSaveGameFilename(slotNumber)}: {str}");
    return SaveSystem.Deserialize<SavedGameData>(str);
  }

  public override void DeleteSavedGameData(int slotNumber)
  {
    try
    {
      string saveGameFilename = this.GetSaveGameFilename(slotNumber);
      if (File.Exists(saveGameFilename))
        File.Delete(saveGameFilename);
    }
    catch (Exception ex)
    {
    }
    this.UpdateSavedGameInfoToFile(slotNumber, (SavedGameData) null);
  }

  public static void WriteStringToFile(string filename, string data)
  {
    try
    {
      using (StreamWriter streamWriter = new StreamWriter(filename))
        streamWriter.WriteLine(data);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("Save System: Can't create file: " + filename));
    }
  }

  public static string ReadStringFromFile(string filename)
  {
    try
    {
      using (StreamReader streamReader = new StreamReader(filename))
        return streamReader.ReadToEnd();
    }
    catch (Exception ex)
    {
      Debug.Log((object) ("Save System: Error reading file: " + filename));
      return string.Empty;
    }
  }

  private class SavedGameInfo
  {
    public string sceneName;

    public SavedGameInfo(string sceneName) => this.sceneName = sceneName;
  }
}
