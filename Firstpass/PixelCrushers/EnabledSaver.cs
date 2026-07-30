// Decompiled with JetBrains decompiler
// Type: PixelCrushers.EnabledSaver
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class EnabledSaver : Saver
{
  [Tooltip("Component to watch.")]
  [SerializeField]
  private Component m_componentToWatch;
  private EnabledSaver.Data m_data = new EnabledSaver.Data();

  public Component componentToWatch
  {
    get => this.m_componentToWatch;
    set => this.m_componentToWatch = value;
  }

  public override string RecordData()
  {
    this.m_data.enabled = (UnityEngine.Object) this.componentToWatch != (UnityEngine.Object) null && ComponentUtility.IsComponentEnabled(this.componentToWatch);
    return SaveSystem.Serialize((object) this.m_data);
  }

  public override void ApplyData(string s)
  {
    if ((UnityEngine.Object) this.componentToWatch == (UnityEngine.Object) null || string.IsNullOrEmpty(s))
      return;
    EnabledSaver.Data data = SaveSystem.Deserialize<EnabledSaver.Data>(s, this.m_data);
    if (data == null)
      return;
    this.m_data = data;
    ComponentUtility.SetComponentEnabled(this.componentToWatch, data.enabled);
  }

  [Serializable]
  public class Data
  {
    public bool enabled;
  }
}
