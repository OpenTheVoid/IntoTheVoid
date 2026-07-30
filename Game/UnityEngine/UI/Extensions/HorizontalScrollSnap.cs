// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.HorizontalScrollSnap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (ScrollRect))]
[AddComponentMenu("Layout/Extensions/Horizontal Scroll Snap")]
public class HorizontalScrollSnap : ScrollSnapBase
{
  private bool updated = true;

  private void Start()
  {
    this._isVertical = false;
    this._childAnchorPoint = new Vector2(0.0f, 0.5f);
    this._currentPage = this.StartingScreen;
    this.panelDimensions = this.gameObject.GetComponent<RectTransform>().rect;
    this.UpdateLayout();
  }

  private void Update()
  {
    this.updated = false;
    if (!this._lerp && this._scroll_rect.velocity == Vector2.zero && this._scroll_rect.inertia)
    {
      if (this._settled || this._pointerDown || this.IsRectSettledOnaPage((Vector3) this._screensContainer.anchoredPosition))
        return;
      this.ScrollToClosestElement();
    }
    else
    {
      if (this._lerp)
      {
        this._screensContainer.anchoredPosition = (Vector2) Vector3.Lerp((Vector3) this._screensContainer.anchoredPosition, this._lerp_target, this.transitionSpeed * (this.UseTimeScale ? Time.deltaTime : Time.unscaledDeltaTime));
        if ((double) Vector3.Distance((Vector3) this._screensContainer.anchoredPosition, this._lerp_target) < 0.20000000298023224)
        {
          this._screensContainer.anchoredPosition = (Vector2) this._lerp_target;
          this._lerp = false;
          this.EndScreenChange();
        }
      }
      if (this.UseHardSwipe)
        return;
      this.CurrentPage = this.GetPageforPosition((Vector3) this._screensContainer.anchoredPosition);
      if (this._pointerDown || (double) this._scroll_rect.velocity.x <= 0.01 && (double) this._scroll_rect.velocity.x >= -0.01 || !this.IsRectMovingSlowerThanThreshold(0.0f))
        return;
      this.ScrollToClosestElement();
    }
  }

  private bool IsRectMovingSlowerThanThreshold(float startingSpeed)
  {
    if ((double) this._scroll_rect.velocity.x > (double) startingSpeed && (double) this._scroll_rect.velocity.x < (double) this.SwipeVelocityThreshold)
      return true;
    return (double) this._scroll_rect.velocity.x < (double) startingSpeed && (double) this._scroll_rect.velocity.x > (double) -this.SwipeVelocityThreshold;
  }

  public void DistributePages()
  {
    this._screens = this._screensContainer.childCount;
    this._scroll_rect.horizontalNormalizedPosition = 0.0f;
    float num1 = 0.0f;
    Rect rect = this.gameObject.GetComponent<RectTransform>().rect;
    float x1 = 0.0f;
    float num2 = this._childSize = (float) (int) rect.width * ((double) this.PageStep == 0.0 ? 3f : this.PageStep);
    for (int index = 0; index < this._screensContainer.transform.childCount; ++index)
    {
      RectTransform component = this._screensContainer.transform.GetChild(index).gameObject.GetComponent<RectTransform>();
      x1 = num1 + (float) index * num2;
      component.sizeDelta = new Vector2(rect.width, rect.height);
      component.anchoredPosition = new Vector2(x1, 0.0f);
      Vector2 childAnchorPoint;
      Vector2 vector2_1 = childAnchorPoint = this._childAnchorPoint;
      component.pivot = childAnchorPoint;
      Vector2 vector2_2;
      Vector2 vector2_3 = vector2_2 = vector2_1;
      component.anchorMax = vector2_2;
      component.anchorMin = vector2_3;
    }
    float x2 = x1 + num1 * -1f;
    this._screensContainer.GetComponent<RectTransform>().offsetMax = new Vector2(x2, 0.0f);
  }

  public void AddChild(GameObject GO) => this.AddChild(GO, false);

  public void AddChild(GameObject GO, bool WorldPositionStays)
  {
    this._scroll_rect.horizontalNormalizedPosition = 0.0f;
    GO.transform.SetParent((Transform) this._screensContainer, WorldPositionStays);
    this.InitialiseChildObjectsFromScene();
    this.DistributePages();
    if ((bool) (UnityEngine.Object) this.MaskArea)
      this.UpdateVisible();
    this.SetScrollContainerPosition();
  }

  public void RemoveChild(int index, out GameObject ChildRemoved)
  {
    this.RemoveChild(index, false, out ChildRemoved);
  }

  public void RemoveChild(int index, bool WorldPositionStays, out GameObject ChildRemoved)
  {
    ChildRemoved = (GameObject) null;
    if (index < 0 || index > this._screensContainer.childCount)
      return;
    this._scroll_rect.horizontalNormalizedPosition = 0.0f;
    Transform child = this._screensContainer.transform.GetChild(index);
    child.SetParent((Transform) null, WorldPositionStays);
    ChildRemoved = child.gameObject;
    this.InitialiseChildObjectsFromScene();
    this.DistributePages();
    if ((bool) (UnityEngine.Object) this.MaskArea)
      this.UpdateVisible();
    if (this._currentPage > this._screens - 1)
      this.CurrentPage = this._screens - 1;
    this.SetScrollContainerPosition();
  }

  public void RemoveAllChildren(out GameObject[] ChildrenRemoved)
  {
    this.RemoveAllChildren(false, out ChildrenRemoved);
  }

  public void RemoveAllChildren(bool WorldPositionStays, out GameObject[] ChildrenRemoved)
  {
    int childCount = this._screensContainer.childCount;
    ChildrenRemoved = new GameObject[childCount];
    for (int index = childCount - 1; index >= 0; --index)
    {
      ChildrenRemoved[index] = this._screensContainer.GetChild(index).gameObject;
      ChildrenRemoved[index].transform.SetParent((Transform) null, WorldPositionStays);
    }
    this._scroll_rect.horizontalNormalizedPosition = 0.0f;
    this.CurrentPage = 0;
    this.InitialiseChildObjectsFromScene();
    this.DistributePages();
    if (!(bool) (UnityEngine.Object) this.MaskArea)
      return;
    this.UpdateVisible();
  }

  private void SetScrollContainerPosition()
  {
    this._scrollStartPosition = this._screensContainer.anchoredPosition.x;
    this._scroll_rect.horizontalNormalizedPosition = (float) this._currentPage / (float) (this._screens - 1);
    this.OnCurrentScreenChange(this._currentPage);
  }

  public void UpdateLayout()
  {
    this._lerp = false;
    this.DistributePages();
    if ((bool) (UnityEngine.Object) this.MaskArea)
      this.UpdateVisible();
    this.SetScrollContainerPosition();
    this.OnCurrentScreenChange(this._currentPage);
  }

  private void OnRectTransformDimensionsChange()
  {
    if (!(this._childAnchorPoint != Vector2.zero))
      return;
    this.UpdateLayout();
  }

  private void OnEnable()
  {
    this.InitialiseChildObjectsFromScene();
    this.DistributePages();
    if ((bool) (UnityEngine.Object) this.MaskArea)
      this.UpdateVisible();
    if (this.JumpOnEnable || !this.RestartOnEnable)
      this.SetScrollContainerPosition();
    if (!this.RestartOnEnable)
      return;
    this.GoToScreen(this.StartingScreen);
  }

  public override void OnEndDrag(PointerEventData eventData)
  {
    if (this.updated)
      return;
    this.updated = true;
    this._pointerDown = false;
    if (!this._scroll_rect.horizontal)
      return;
    if (this.UseSwipeDeltaThreshold && (double) Math.Abs(eventData.delta.x) < (double) this.SwipeDeltaThreshold)
    {
      this.ScrollToClosestElement();
    }
    else
    {
      float num = Vector3.Distance(this._startPosition, (Vector3) this._screensContainer.anchoredPosition);
      if (this.UseHardSwipe)
      {
        this._scroll_rect.velocity = (Vector2) Vector3.zero;
        if ((double) num > (double) this.FastSwipeThreshold)
        {
          if ((double) this._startPosition.x - (double) this._screensContainer.anchoredPosition.x > 0.0)
            this.NextScreen();
          else
            this.PreviousScreen();
        }
        else
          this.ScrollToClosestElement();
      }
      else
      {
        if (!this.UseFastSwipe || (double) num >= (double) this.panelDimensions.width || (double) num < (double) this.FastSwipeThreshold)
          return;
        this._scroll_rect.velocity = (Vector2) Vector3.zero;
        if ((double) this._startPosition.x - (double) this._screensContainer.anchoredPosition.x > 0.0)
        {
          if ((double) this._startPosition.x - (double) this._screensContainer.anchoredPosition.x > (double) this._childSize / 3.0)
            this.ScrollToClosestElement();
          else
            this.NextScreen();
        }
        else if ((double) this._startPosition.x - (double) this._screensContainer.anchoredPosition.x < -(double) this._childSize / 3.0)
          this.ScrollToClosestElement();
        else
          this.PreviousScreen();
      }
    }
  }
}
