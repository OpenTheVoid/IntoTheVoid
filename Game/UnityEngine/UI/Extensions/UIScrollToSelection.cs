// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UIScrollToSelection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (ScrollRect))]
[AddComponentMenu("UI/Extensions/UIScrollToSelection")]
public class UIScrollToSelection : MonoBehaviour
{
  [Header("[ Settings ]")]
  [SerializeField]
  private UIScrollToSelection.ScrollType scrollDirection = UIScrollToSelection.ScrollType.BOTH;
  [SerializeField]
  private float scrollSpeed = 10f;
  [Header("[ Input ]")]
  [SerializeField]
  private bool cancelScrollOnInput;
  [SerializeField]
  private List<KeyCode> cancelScrollKeycodes = new List<KeyCode>();

  protected RectTransform LayoutListGroup
  {
    get
    {
      return !((Object) this.TargetScrollRect != (Object) null) ? (RectTransform) null : this.TargetScrollRect.content;
    }
  }

  protected UIScrollToSelection.ScrollType ScrollDirection => this.scrollDirection;

  protected float ScrollSpeed => this.scrollSpeed;

  protected bool CancelScrollOnInput => this.cancelScrollOnInput;

  protected List<KeyCode> CancelScrollKeycodes => this.cancelScrollKeycodes;

  protected RectTransform ScrollWindow { get; set; }

  protected ScrollRect TargetScrollRect { get; set; }

  protected EventSystem CurrentEventSystem => EventSystem.current;

  protected GameObject LastCheckedGameObject { get; set; }

  protected GameObject CurrentSelectedGameObject => EventSystem.current.currentSelectedGameObject;

  protected RectTransform CurrentTargetRectTransform { get; set; }

  protected bool IsManualScrollingAvailable { get; set; }

  protected virtual void Awake()
  {
    this.TargetScrollRect = this.GetComponent<ScrollRect>();
    this.ScrollWindow = this.TargetScrollRect.GetComponent<RectTransform>();
  }

  protected virtual void Start()
  {
  }

  protected virtual void Update()
  {
    this.UpdateReferences();
    this.CheckIfScrollingShouldBeLocked();
    this.ScrollRectToLevelSelection();
  }

  private void UpdateReferences()
  {
    if ((Object) this.CurrentSelectedGameObject != (Object) this.LastCheckedGameObject)
    {
      this.CurrentTargetRectTransform = (Object) this.CurrentSelectedGameObject != (Object) null ? this.CurrentSelectedGameObject.GetComponent<RectTransform>() : (RectTransform) null;
      if ((Object) this.CurrentSelectedGameObject != (Object) null && (Object) this.CurrentSelectedGameObject.transform.parent == (Object) this.LayoutListGroup.transform)
        this.IsManualScrollingAvailable = false;
    }
    this.LastCheckedGameObject = this.CurrentSelectedGameObject;
  }

  private void CheckIfScrollingShouldBeLocked()
  {
    if (!this.CancelScrollOnInput || this.IsManualScrollingAvailable)
      return;
    for (int index = 0; index < this.CancelScrollKeycodes.Count; ++index)
    {
      if (UIExtensionsInputManager.GetKeyDown(this.CancelScrollKeycodes[index]))
      {
        this.IsManualScrollingAvailable = true;
        break;
      }
    }
  }

  private void ScrollRectToLevelSelection()
  {
    if (((Object) this.TargetScrollRect == (Object) null || (Object) this.LayoutListGroup == (Object) null ? 1 : ((Object) this.ScrollWindow == (Object) null ? 1 : 0)) != 0 || this.IsManualScrollingAvailable)
      return;
    RectTransform targetRectTransform = this.CurrentTargetRectTransform;
    if ((Object) targetRectTransform == (Object) null || (Object) targetRectTransform.transform.parent != (Object) this.LayoutListGroup.transform)
      return;
    switch (this.ScrollDirection)
    {
      case UIScrollToSelection.ScrollType.VERTICAL:
        this.UpdateVerticalScrollPosition(targetRectTransform);
        break;
      case UIScrollToSelection.ScrollType.HORIZONTAL:
        this.UpdateHorizontalScrollPosition(targetRectTransform);
        break;
      case UIScrollToSelection.ScrollType.BOTH:
        this.UpdateVerticalScrollPosition(targetRectTransform);
        this.UpdateHorizontalScrollPosition(targetRectTransform);
        break;
    }
  }

  private void UpdateVerticalScrollPosition(RectTransform selection)
  {
    float position = (float) (-(double) selection.anchoredPosition.y - (double) selection.rect.height * (1.0 - (double) selection.pivot.y));
    float height1 = selection.rect.height;
    float height2 = this.ScrollWindow.rect.height;
    float y = this.LayoutListGroup.anchoredPosition.y;
    this.TargetScrollRect.verticalNormalizedPosition += this.GetScrollOffset(position, y, height1, height2) / this.LayoutListGroup.rect.height * Time.unscaledDeltaTime * this.scrollSpeed;
  }

  private void UpdateHorizontalScrollPosition(RectTransform selection)
  {
    float position = (float) (-(double) selection.anchoredPosition.x - (double) selection.rect.width * (1.0 - (double) selection.pivot.x));
    float width1 = selection.rect.width;
    float width2 = this.ScrollWindow.rect.width;
    float listAnchorPosition = -this.LayoutListGroup.anchoredPosition.x;
    this.TargetScrollRect.horizontalNormalizedPosition += -this.GetScrollOffset(position, listAnchorPosition, width1, width2) / this.LayoutListGroup.rect.width * Time.unscaledDeltaTime * this.scrollSpeed;
  }

  private float GetScrollOffset(
    float position,
    float listAnchorPosition,
    float targetLength,
    float maskLength)
  {
    if ((double) position < (double) listAnchorPosition + (double) targetLength / 2.0)
      return (float) ((double) listAnchorPosition + (double) maskLength - ((double) position - (double) targetLength));
    return (double) position + (double) targetLength > (double) listAnchorPosition + (double) maskLength ? (float) ((double) listAnchorPosition + (double) maskLength - ((double) position + (double) targetLength)) : 0.0f;
  }

  public enum ScrollType
  {
    VERTICAL,
    HORIZONTAL,
    BOTH,
  }
}
