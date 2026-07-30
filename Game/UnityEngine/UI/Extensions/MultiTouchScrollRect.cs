// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.MultiTouchScrollRect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/MultiTouchScrollRect")]
public class MultiTouchScrollRect : ScrollRect
{
  private int pid = -100;

  public override void OnBeginDrag(PointerEventData eventData)
  {
    this.pid = eventData.pointerId;
    base.OnBeginDrag(eventData);
  }

  public override void OnDrag(PointerEventData eventData)
  {
    if (this.pid != eventData.pointerId)
      return;
    base.OnDrag(eventData);
  }

  public override void OnEndDrag(PointerEventData eventData)
  {
    this.pid = -100;
    base.OnEndDrag(eventData);
  }
}
