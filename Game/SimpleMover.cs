// Decompiled with JetBrains decompiler
// Type: SimpleMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
internal class SimpleMover
{
  private GameObject mapObj;
  private MapInputProcessor mapInput;
  private float total;
  private float timer;

  public SimpleMover(GameObject mapObj, MapInputProcessor mapInput)
  {
    this.mapInput = mapInput;
    this.mapObj = mapObj;
    this.RegisterMouseEvent();
  }

  private void RegisterMouseEvent()
  {
    this.mapInput.onScroll = (Action<float>) (delta => this.total += delta);
    this.mapInput.onMove = (Action<Vector3>) (offset => this.mapObj.transform.localPosition += offset);
  }

  public void Update(float deltaTime)
  {
    this.timer += deltaTime;
    if ((double) this.timer < 0.15000000596046448 || (double) this.total == 0.0)
      return;
    GlobalEvent.DispatchEvent("OnScroll", (object) this.total);
    this.total = 0.0f;
    this.timer -= 0.15f;
  }
}
