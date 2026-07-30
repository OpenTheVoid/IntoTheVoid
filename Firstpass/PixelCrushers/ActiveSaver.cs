// Decompiled with JetBrains decompiler
// Type: PixelCrushers.ActiveSaver
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class ActiveSaver : Saver
{
  [Tooltip("GameObject to watch.")]
  [SerializeField]
  private GameObject m_gameObjectToWatch;
  private ActiveSaver.Data m_data = new ActiveSaver.Data();

  public GameObject gameObjectToWatch
  {
    get => this.m_gameObjectToWatch;
    set => this.m_gameObjectToWatch = value;
  }

  public override string RecordData()
  {
    this.m_data.active = (UnityEngine.Object) this.gameObjectToWatch != (UnityEngine.Object) null && this.gameObjectToWatch.activeSelf;
    return SaveSystem.Serialize((object) this.m_data);
  }

  public override void ApplyData(string s)
  {
    if ((UnityEngine.Object) this.gameObjectToWatch == (UnityEngine.Object) null || string.IsNullOrEmpty(s))
      return;
    ActiveSaver.Data data = SaveSystem.Deserialize<ActiveSaver.Data>(s, this.m_data);
    if (data == null)
      return;
    this.m_data = data;
    int num = !data.active ? 0 : (!this.gameObjectToWatch.activeSelf ? 1 : 0);
    this.gameObjectToWatch.SetActive(data.active);
    if (num == 0)
      return;
    foreach (Saver componentsInChild in this.gameObjectToWatch.GetComponentsInChildren<Saver>())
    {
      if (!((UnityEngine.Object) componentsInChild == (UnityEngine.Object) this) && componentsInChild.enabled)
        componentsInChild.ApplyData(SaveSystem.currentSavedGameData.GetData(componentsInChild.key));
    }
  }

  [Serializable]
  public class Data
  {
    public bool active;
  }
}
