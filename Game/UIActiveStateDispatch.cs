// Decompiled with JetBrains decompiler
// Type: UIActiveStateDispatch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using UnityEngine;

#nullable disable
public class UIActiveStateDispatch : MonoBehaviour
{
  public string eventName;

  private void OnEnable()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("UIPanelActive_" + this.eventName, 1, 0, 0, 0, 0);
  }

  private void OnDisable()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("UIPanelActive_" + this.eventName, 0, 0, 0, 0, 0);
  }
}
