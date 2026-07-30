// Decompiled with JetBrains decompiler
// Type: MonoRegisterActiveEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using Opsive.Shared.Events;
using System;
using UnityEngine;

#nullable disable
public class MonoRegisterActiveEvent : MonoBehaviour
{
  public bool DefaluActive;
  public string Tag;

  private void Awake()
  {
    this.gameObject.SetActive(this.DefaluActive);
    Opsive.Shared.Events.EventHandler.RegisterEvent<string, bool>("GameObjectActiveEvent", new Action<string, bool>(this.ActiveGameObject));
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string, bool>("GameObjectActiveEvent", new Action<string, bool>(this.ActiveGameObject));
  }

  private void ActiveGameObject(string tag, bool active)
  {
    if (tag != this.Tag)
      return;
    this.gameObject.SetActive(active);
    if (!active)
      return;
    PrefabLightmapData componentInChildren = this.gameObject.GetComponentInChildren<PrefabLightmapData>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return;
    componentInChildren.ReActive();
  }
}
