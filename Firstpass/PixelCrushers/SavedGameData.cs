// Decompiled with JetBrains decompiler
// Type: PixelCrushers.SavedGameData
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[Serializable]
public class SavedGameData : ISerializationCallbackReceiver
{
  [SerializeField]
  private string m_sceneName;
  private Dictionary<string, SavedGameData.SaveRecord> m_dict = new Dictionary<string, SavedGameData.SaveRecord>();
  [SerializeField]
  private List<SavedGameData.SaveRecord> m_list = new List<SavedGameData.SaveRecord>();

  public string sceneName
  {
    get => this.m_sceneName;
    set => this.m_sceneName = value;
  }

  public void OnBeforeSerialize()
  {
    this.m_list.Clear();
    foreach (KeyValuePair<string, SavedGameData.SaveRecord> keyValuePair in this.m_dict)
      this.m_list.Add(keyValuePair.Value);
  }

  public void OnAfterDeserialize()
  {
    this.m_dict = new Dictionary<string, SavedGameData.SaveRecord>();
    for (int index = 0; index < this.m_list.Count; ++index)
    {
      if (this.m_list[index] != null)
        this.m_dict.Add(this.m_list[index].key, this.m_list[index]);
    }
  }

  public string GetData(string key)
  {
    return !this.m_dict.ContainsKey(key) ? (string) null : this.m_dict[key].data;
  }

  public void SetData(string key, int sceneIndex, string data)
  {
    if (this.m_dict.ContainsKey(key))
    {
      this.m_dict[key].sceneIndex = sceneIndex;
      this.m_dict[key].data = data;
    }
    else
      this.m_dict.Add(key, new SavedGameData.SaveRecord(key, sceneIndex, data));
  }

  public void DeleteObsoleteSaveData(int currentSceneIndex)
  {
    this.m_dict = this.m_dict.Where<KeyValuePair<string, SavedGameData.SaveRecord>>((Func<KeyValuePair<string, SavedGameData.SaveRecord>, bool>) (element => element.Value.sceneIndex == currentSceneIndex || element.Value.sceneIndex == -1)).ToDictionary<KeyValuePair<string, SavedGameData.SaveRecord>, string, SavedGameData.SaveRecord>((Func<KeyValuePair<string, SavedGameData.SaveRecord>, string>) (element => element.Key), (Func<KeyValuePair<string, SavedGameData.SaveRecord>, SavedGameData.SaveRecord>) (element => element.Value));
  }

  [Serializable]
  public class SaveRecord
  {
    public string key;
    public int sceneIndex;
    public string data;

    public SaveRecord()
    {
    }

    public SaveRecord(string key, int sceneIndex, string data)
    {
      this.key = key;
      this.sceneIndex = sceneIndex;
      this.data = data;
    }
  }
}
