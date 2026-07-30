// Decompiled with JetBrains decompiler
// Type: PixelCrushers.MultiActiveSaver
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class MultiActiveSaver : Saver
{
  [Tooltip("GameObject to watch.")]
  [SerializeField]
  private GameObject[] m_gameObjectsToWatch;
  private MultiActiveSaver.Data m_data = new MultiActiveSaver.Data();

  public GameObject[] gameObjectsToWatch
  {
    get => this.m_gameObjectsToWatch;
    set => this.m_gameObjectsToWatch = value;
  }

  public override string RecordData()
  {
    if (this.gameObjectsToWatch == null)
      return string.Empty;
    if (this.m_data.active == null || this.m_data.active.Length != this.gameObjectsToWatch.Length)
      this.m_data.active = new bool[this.gameObjectsToWatch.Length];
    for (int index = 0; index < this.gameObjectsToWatch.Length; ++index)
      this.m_data.active[index] = (UnityEngine.Object) this.gameObjectsToWatch[index] != (UnityEngine.Object) null && this.gameObjectsToWatch[index].activeSelf;
    return SaveSystem.Serialize((object) this.m_data);
  }

  public override void ApplyData(string s)
  {
    if (this.gameObjectsToWatch == null || string.IsNullOrEmpty(s))
      return;
    MultiActiveSaver.Data data = SaveSystem.Deserialize<MultiActiveSaver.Data>(s, this.m_data);
    if (data == null || data.active == null)
      return;
    this.m_data = data;
    for (int index = 0; index < Mathf.Min(data.active.Length, this.gameObjectsToWatch.Length); ++index)
    {
      if (!((UnityEngine.Object) this.gameObjectsToWatch[index] == (UnityEngine.Object) null))
      {
        int num = !data.active[index] ? 0 : (!this.gameObjectsToWatch[index].activeSelf ? 1 : 0);
        this.gameObjectsToWatch[index].SetActive(data.active[index]);
        if (num != 0)
        {
          foreach (Saver componentsInChild in this.gameObjectsToWatch[index].GetComponentsInChildren<Saver>())
          {
            if (!((UnityEngine.Object) componentsInChild == (UnityEngine.Object) this) && componentsInChild.enabled)
              componentsInChild.ApplyData(SaveSystem.currentSavedGameData.GetData(componentsInChild.key));
          }
        }
      }
    }
  }

  [Serializable]
  public class Data
  {
    public bool[] active;
  }
}
