// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ScrollSnapScrollbarHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[DisallowMultipleComponent]
public class ScrollSnapScrollbarHelper : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler,
  IBeginDragHandler,
  IEndDragHandler,
  IDragHandler
{
  internal IScrollSnap ss;

  public void OnBeginDrag(PointerEventData eventData) => this.OnScrollBarDown();

  public void OnDrag(PointerEventData eventData) => this.ss.CurrentPage();

  public void OnEndDrag(PointerEventData eventData) => this.OnScrollBarUp();

  public void OnPointerDown(PointerEventData eventData) => this.OnScrollBarDown();

  public void OnPointerUp(PointerEventData eventData) => this.OnScrollBarUp();

  private void OnScrollBarDown()
  {
    if (this.ss == null)
      return;
    this.ss.SetLerp(false);
    this.ss.StartScreenChange();
  }

  private void OnScrollBarUp()
  {
    this.ss.SetLerp(true);
    this.ss.ChangePage(this.ss.CurrentPage());
  }
}
