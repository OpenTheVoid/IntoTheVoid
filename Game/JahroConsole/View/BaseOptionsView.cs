// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.BaseOptionsView
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace JahroConsole.View;

internal class BaseOptionsView : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
  public RectTransform PanelTransform;

  public event Action OnOptionsShow;

  public event Action OnOptionsClose;

  private void Awake()
  {
    this.Init();
    this.gameObject.CustomActive(false);
  }

  protected virtual void Init()
  {
  }

  protected virtual void OnShow()
  {
    Action onOptionsShow = this.OnOptionsShow;
    if (onOptionsShow == null)
      return;
    onOptionsShow();
  }

  protected virtual void OnClose()
  {
    Action onOptionsClose = this.OnOptionsClose;
    if (onOptionsClose == null)
      return;
    onOptionsClose();
  }

  internal virtual void Show()
  {
    this.gameObject.CustomActive(true);
    this.OnShow();
  }

  internal virtual void Close()
  {
    this.gameObject.CustomActive(false);
    this.OnClose();
  }

  internal bool IsOpen() => this.gameObject.activeSelf;

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!((UnityEngine.Object) eventData.pointerPressRaycast.gameObject == (UnityEngine.Object) this.gameObject))
      return;
    this.Close();
  }

  public void OnCloseButtonClick() => this.Close();

  public void OnSafeAreaChanged(Rect safeArea, float scaleFactor)
  {
    this.PanelTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Min((safeArea.width - 12f) / scaleFactor, 350f));
  }
}
