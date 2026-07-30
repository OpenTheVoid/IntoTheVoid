// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ContentScrollSnapHorizontal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
[RequireComponent(typeof (ScrollRect))]
[AddComponentMenu("UI/Extensions/ContentSnapScrollHorizontal")]
public class ContentScrollSnapHorizontal : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IEndDragHandler
{
  public bool ignoreInactiveItems = true;
  public ContentScrollSnapHorizontal.MoveInfo startInfo = new ContentScrollSnapHorizontal.MoveInfo(ContentScrollSnapHorizontal.MoveInfo.IndexType.positionIndex, 0);
  public GameObject prevButton;
  public GameObject nextButton;
  public GameObject pagination;
  [Tooltip("The velocity below which the scroll rect will start to snap")]
  public int snappingVelocityThreshold = 50;
  [Header("Paging Info")]
  [Tooltip("Should the pagination & buttons jump or lerp to the items")]
  public bool jumpToItem;
  [Tooltip("The time it will take for the pagination or buttons to move between items")]
  public float lerpTime = 0.3f;
  [Header("Events")]
  [SerializeField]
  [Tooltip("Event is triggered whenever the scroll rect starts to move, even when triggered programmatically")]
  private ContentScrollSnapHorizontal.StartMovementEvent m_StartMovementEvent = new ContentScrollSnapHorizontal.StartMovementEvent();
  [SerializeField]
  [Tooltip("Event is triggered whenever the closest item to the center of the scrollrect changes")]
  private ContentScrollSnapHorizontal.CurrentItemChangeEvent m_CurrentItemChangeEvent = new ContentScrollSnapHorizontal.CurrentItemChangeEvent();
  [SerializeField]
  [Tooltip("Event is triggered when the ContentSnapScroll decides which item it is going to snap to. Returns the index of the closest position.")]
  private ContentScrollSnapHorizontal.FoundItemToSnapToEvent m_FoundItemToSnapToEvent = new ContentScrollSnapHorizontal.FoundItemToSnapToEvent();
  [SerializeField]
  [Tooltip("Event is triggered when we finally settle on an element. Returns the index of the item's position.")]
  private ContentScrollSnapHorizontal.SnappedToItemEvent m_SnappedToItemEvent = new ContentScrollSnapHorizontal.SnappedToItemEvent();
  private ScrollRect scrollRect;
  private RectTransform scrollRectTransform;
  private RectTransform contentTransform;
  private List<Vector3> contentPositions;
  private Vector3 lerpTarget = Vector3.zero;
  private float totalScrollableWidth;
  private DrivenRectTransformTracker tracker;
  private float mLerpTime;
  private int _closestItem;
  private bool mSliding;
  private bool mLerping;

  public ContentScrollSnapHorizontal.StartMovementEvent MovementStarted
  {
    get => this.m_StartMovementEvent;
    set => this.m_StartMovementEvent = value;
  }

  public ContentScrollSnapHorizontal.CurrentItemChangeEvent CurrentItemChanged
  {
    get => this.m_CurrentItemChangeEvent;
    set => this.m_CurrentItemChangeEvent = value;
  }

  public ContentScrollSnapHorizontal.FoundItemToSnapToEvent ItemFoundToSnap
  {
    get => this.m_FoundItemToSnapToEvent;
    set => this.m_FoundItemToSnapToEvent = value;
  }

  public ContentScrollSnapHorizontal.SnappedToItemEvent ItemSnappedTo
  {
    get => this.m_SnappedToItemEvent;
    set => this.m_SnappedToItemEvent = value;
  }

  private bool ContentIsHorizonalLayoutGroup
  {
    get => (UnityEngine.Object) this.contentTransform.GetComponent<HorizontalLayoutGroup>() != (UnityEngine.Object) null;
  }

  public bool Moving => this.Sliding || this.Lerping;

  public bool Sliding => this.mSliding;

  public bool Lerping => this.mLerping;

  public int ClosestItemIndex
  {
    get => this.contentPositions.IndexOf(this.FindClosestFrom(this.contentTransform.localPosition));
  }

  public int LerpTargetIndex => this.contentPositions.IndexOf(this.lerpTarget);

  private void Awake()
  {
    this.scrollRect = this.GetComponent<ScrollRect>();
    this.scrollRectTransform = (RectTransform) this.scrollRect.transform;
    this.contentTransform = this.scrollRect.content;
    if ((bool) (UnityEngine.Object) this.nextButton)
      this.nextButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.NextItem()));
    if ((bool) (UnityEngine.Object) this.prevButton)
      this.prevButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.PreviousItem()));
    if (!this.IsScrollRectAvailable)
      return;
    this.SetupDrivenTransforms();
    this.SetupSnapScroll();
    this.scrollRect.horizontalNormalizedPosition = 0.0f;
    this._closestItem = 0;
    this.GoTo(this.startInfo);
  }

  public void SetNewItems(ref List<Transform> newItems)
  {
    if (!(bool) (UnityEngine.Object) this.scrollRect || !(bool) (UnityEngine.Object) this.contentTransform)
      return;
    for (int index = this.scrollRect.content.childCount - 1; index >= 0; --index)
    {
      Transform child = this.contentTransform.GetChild(index);
      child.SetParent((Transform) null);
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) child.gameObject);
    }
    foreach (Transform transform in newItems)
    {
      GameObject gameObject = transform.gameObject;
      if (gameObject.IsPrefab())
        UnityEngine.Object.Instantiate<GameObject>(transform.gameObject, (Transform) this.contentTransform);
      else
        gameObject.transform.SetParent((Transform) this.contentTransform);
    }
    this.SetupDrivenTransforms();
    this.SetupSnapScroll();
    this.scrollRect.horizontalNormalizedPosition = 0.0f;
    this._closestItem = 0;
    this.GoTo(this.startInfo);
  }

  private bool IsScrollRectAvailable
  {
    get
    {
      return (bool) (UnityEngine.Object) this.scrollRect && (bool) (UnityEngine.Object) this.contentTransform && this.contentTransform.childCount > 0;
    }
  }

  private void OnDisable() => this.tracker.Clear();

  private void SetupDrivenTransforms()
  {
    this.tracker = new DrivenRectTransformTracker();
    this.tracker.Clear();
    foreach (RectTransform rectTransform in (Transform) this.contentTransform)
    {
      this.tracker.Add((UnityEngine.Object) this, rectTransform, DrivenTransformProperties.Anchors);
      rectTransform.anchorMax = new Vector2(0.0f, 1f);
      rectTransform.anchorMin = new Vector2(0.0f, 1f);
    }
  }

  private void SetupSnapScroll()
  {
    if (this.ContentIsHorizonalLayoutGroup)
      this.SetupWithHorizontalLayoutGroup();
    else
      this.SetupWithCalculatedSpacing();
  }

  private void SetupWithHorizontalLayoutGroup()
  {
    HorizontalLayoutGroup component = this.contentTransform.GetComponent<HorizontalLayoutGroup>();
    float num1 = 0.0f;
    int num2 = 0;
    for (int index = 0; index < this.contentTransform.childCount; ++index)
    {
      if (!this.ignoreInactiveItems || this.contentTransform.GetChild(index).gameObject.activeInHierarchy)
      {
        num1 += ((RectTransform) this.contentTransform.GetChild(index)).sizeDelta.x;
        ++num2;
      }
    }
    float num3 = (float) (num2 - 1) * component.spacing;
    float x1 = num1 + num3 + (float) component.padding.left + (float) component.padding.right;
    this.contentTransform.sizeDelta = new Vector2(x1, this.contentTransform.sizeDelta.y);
    this.scrollRectTransform.sizeDelta = new Vector2(Mathf.Min(((RectTransform) this.contentTransform.GetChild(0)).sizeDelta.x, ((RectTransform) this.contentTransform.GetChild(this.contentTransform.childCount - 1)).sizeDelta.x), this.scrollRectTransform.sizeDelta.y);
    this.contentPositions = new List<Vector3>();
    float x2 = this.scrollRectTransform.sizeDelta.x;
    this.totalScrollableWidth = x1 - x2;
    float left = (float) component.padding.left;
    int num4 = 0;
    for (int index = 0; index < this.contentTransform.childCount; ++index)
    {
      if (!this.ignoreInactiveItems || this.contentTransform.GetChild(index).gameObject.activeInHierarchy)
      {
        float x3 = ((RectTransform) this.contentTransform.GetChild(index)).sizeDelta.x;
        this.scrollRect.horizontalNormalizedPosition = (float) ((double) left + (double) component.spacing * (double) num4 + ((double) x3 - (double) x2) / 2.0) / this.totalScrollableWidth;
        this.contentPositions.Add(this.contentTransform.localPosition);
        left += x3;
        ++num4;
      }
    }
  }

  private void SetupWithCalculatedSpacing()
  {
    List<RectTransform> rectTransformList = new List<RectTransform>();
    for (int index1 = 0; index1 < this.contentTransform.childCount; ++index1)
    {
      if (!this.ignoreInactiveItems || this.contentTransform.GetChild(index1).gameObject.activeInHierarchy)
      {
        RectTransform child = (RectTransform) this.contentTransform.GetChild(index1);
        int index2 = rectTransformList.Count;
        for (int index3 = 0; index3 < rectTransformList.Count; ++index3)
        {
          if ((double) this.DstFromTopLeftOfTransformToTopLeftOfParent(child).x < (double) this.DstFromTopLeftOfTransformToTopLeftOfParent(rectTransformList[index3]).x)
          {
            index2 = index3;
            break;
          }
        }
        rectTransformList.Insert(index2, child);
      }
    }
    RectTransform rt = rectTransformList[rectTransformList.Count - 1];
    float x1 = this.DstFromTopLeftOfTransformToTopLeftOfParent(rt).x + rt.sizeDelta.x;
    this.contentTransform.sizeDelta = new Vector2(x1, this.contentTransform.sizeDelta.y);
    this.scrollRectTransform.sizeDelta = new Vector2(Mathf.Min(rectTransformList[0].sizeDelta.x, rectTransformList[rectTransformList.Count - 1].sizeDelta.x), this.scrollRectTransform.sizeDelta.y);
    this.contentPositions = new List<Vector3>();
    float x2 = this.scrollRectTransform.sizeDelta.x;
    this.totalScrollableWidth = x1 - x2;
    for (int index = 0; index < rectTransformList.Count; ++index)
    {
      this.scrollRect.horizontalNormalizedPosition = (this.DstFromTopLeftOfTransformToTopLeftOfParent(rectTransformList[index]).x + (float) (((double) rectTransformList[index].sizeDelta.x - (double) x2) / 2.0)) / this.totalScrollableWidth;
      this.contentPositions.Add(this.contentTransform.localPosition);
    }
  }

  public void GoTo(ContentScrollSnapHorizontal.MoveInfo info)
  {
    if (!this.Moving && info.index != this.ClosestItemIndex)
      this.MovementStarted.Invoke();
    if (info.indexType == ContentScrollSnapHorizontal.MoveInfo.IndexType.childIndex)
    {
      this.mLerpTime = info.duration;
      this.GoToChild(info.index, info.jump);
    }
    else
    {
      if (info.indexType != ContentScrollSnapHorizontal.MoveInfo.IndexType.positionIndex)
        return;
      this.mLerpTime = info.duration;
      this.GoToContentPos(info.index, info.jump);
    }
  }

  private void GoToChild(int index, bool jump)
  {
    int index1 = Mathf.Clamp(index, 0, this.contentPositions.Count - 1);
    if (this.ContentIsHorizonalLayoutGroup)
    {
      this.lerpTarget = this.contentPositions[index1];
      if (jump)
      {
        this.contentTransform.localPosition = this.lerpTarget;
      }
      else
      {
        this.StopMovement();
        this.StartCoroutine("LerpToContent");
      }
    }
    else
    {
      int num = 0;
      Vector3 localPosition = this.contentTransform.localPosition;
      for (int index2 = 0; index2 < this.contentTransform.childCount; ++index2)
      {
        if (!this.ignoreInactiveItems || this.contentTransform.GetChild(index2).gameObject.activeInHierarchy)
        {
          if (num == index1)
          {
            RectTransform child = (RectTransform) this.contentTransform.GetChild(index2);
            this.scrollRect.horizontalNormalizedPosition = (this.DstFromTopLeftOfTransformToTopLeftOfParent(child).x + (float) (((double) child.sizeDelta.x - (double) this.scrollRectTransform.sizeDelta.x) / 2.0)) / this.totalScrollableWidth;
            this.lerpTarget = this.contentTransform.localPosition;
            if (jump)
              break;
            this.contentTransform.localPosition = localPosition;
            this.StopMovement();
            this.StartCoroutine("LerpToContent");
            break;
          }
          ++num;
        }
      }
    }
  }

  private void GoToContentPos(int index, bool jump)
  {
    this.lerpTarget = this.contentPositions[Mathf.Clamp(index, 0, this.contentPositions.Count - 1)];
    if (jump)
    {
      this.contentTransform.localPosition = this.lerpTarget;
    }
    else
    {
      this.StopMovement();
      this.StartCoroutine("LerpToContent");
    }
  }

  public void NextItem()
  {
    this.GoTo(new ContentScrollSnapHorizontal.MoveInfo(ContentScrollSnapHorizontal.MoveInfo.IndexType.positionIndex, !this.Sliding ? this.LerpTargetIndex + 1 : this.ClosestItemIndex + 1, this.jumpToItem, this.lerpTime));
  }

  public void PreviousItem()
  {
    this.GoTo(new ContentScrollSnapHorizontal.MoveInfo(ContentScrollSnapHorizontal.MoveInfo.IndexType.positionIndex, !this.Sliding ? this.LerpTargetIndex - 1 : this.ClosestItemIndex - 1, this.jumpToItem, this.lerpTime));
  }

  public void UpdateLayout()
  {
    this.SetupDrivenTransforms();
    this.SetupSnapScroll();
  }

  public void UpdateLayoutAndMoveTo(ContentScrollSnapHorizontal.MoveInfo info)
  {
    this.SetupDrivenTransforms();
    this.SetupSnapScroll();
    this.GoTo(info);
  }

  public void OnBeginDrag(PointerEventData ped)
  {
    this.StopMovement();
    if (this.Moving)
      return;
    this.MovementStarted.Invoke();
  }

  public void OnEndDrag(PointerEventData ped)
  {
    if (!this.IsScrollRectAvailable)
      return;
    this.StartCoroutine("SlideAndLerp");
  }

  private void Update()
  {
    if (!this.IsScrollRectAvailable || this._closestItem == this.ClosestItemIndex)
      return;
    this.CurrentItemChanged.Invoke(this.ClosestItemIndex);
    this.ChangePaginationInfo(this.ClosestItemIndex);
    this._closestItem = this.ClosestItemIndex;
  }

  private IEnumerator SlideAndLerp()
  {
    this.mSliding = true;
    while ((double) Mathf.Abs(this.scrollRect.velocity.x) > (double) this.snappingVelocityThreshold)
      yield return (object) null;
    this.lerpTarget = this.FindClosestFrom(this.contentTransform.localPosition);
    this.ItemFoundToSnap.Invoke(this.LerpTargetIndex);
    while ((double) Vector3.Distance(this.contentTransform.localPosition, this.lerpTarget) > 1.0)
    {
      this.contentTransform.localPosition = Vector3.Lerp(this.scrollRect.content.localPosition, this.lerpTarget, 7.5f * Time.deltaTime);
      yield return (object) null;
    }
    this.mSliding = false;
    this.scrollRect.velocity = Vector2.zero;
    this.contentTransform.localPosition = this.lerpTarget;
    this.ItemSnappedTo.Invoke(this.LerpTargetIndex);
  }

  private IEnumerator LerpToContent()
  {
    this.ItemFoundToSnap.Invoke(this.LerpTargetIndex);
    this.mLerping = true;
    Vector3 originalContentPos = this.contentTransform.localPosition;
    float elapsedTime = 0.0f;
    while ((double) elapsedTime < (double) this.mLerpTime)
    {
      elapsedTime += Time.deltaTime;
      this.contentTransform.localPosition = Vector3.Lerp(originalContentPos, this.lerpTarget, elapsedTime / this.mLerpTime);
      yield return (object) null;
    }
    this.ItemSnappedTo.Invoke(this.LerpTargetIndex);
    this.mLerping = false;
  }

  private void StopMovement()
  {
    this.scrollRect.velocity = Vector2.zero;
    this.StopCoroutine("SlideAndLerp");
    this.StopCoroutine("LerpToContent");
  }

  private void ChangePaginationInfo(int targetScreen)
  {
    if (!(bool) (UnityEngine.Object) this.pagination)
      return;
    for (int index = 0; index < this.pagination.transform.childCount; ++index)
      this.pagination.transform.GetChild(index).GetComponent<Toggle>().isOn = targetScreen == index;
  }

  private Vector2 DstFromTopLeftOfTransformToTopLeftOfParent(RectTransform rt)
  {
    return new Vector2(rt.anchoredPosition.x - rt.sizeDelta.x * rt.pivot.x, rt.anchoredPosition.y + rt.sizeDelta.y * (1f - rt.pivot.y));
  }

  private Vector3 FindClosestFrom(Vector3 start)
  {
    Vector3 closestFrom = Vector3.zero;
    float num = float.PositiveInfinity;
    foreach (Vector3 contentPosition in this.contentPositions)
    {
      if ((double) Vector3.Distance(start, contentPosition) < (double) num)
      {
        num = Vector3.Distance(start, contentPosition);
        closestFrom = contentPosition;
      }
    }
    return closestFrom;
  }

  [Serializable]
  public class StartMovementEvent : UnityEvent
  {
  }

  [Serializable]
  public class CurrentItemChangeEvent : UnityEvent<int>
  {
  }

  [Serializable]
  public class FoundItemToSnapToEvent : UnityEvent<int>
  {
  }

  [Serializable]
  public class SnappedToItemEvent : UnityEvent<int>
  {
  }

  [Serializable]
  public struct MoveInfo
  {
    [Tooltip("Child Index means the Index corresponds to the content item at that index in the hierarchy.\nPosition Index means the Index corresponds to the content item in that snap position.\nA higher Position Index in a Horizontal Scroll Snap means it would be further to the right.")]
    public ContentScrollSnapHorizontal.MoveInfo.IndexType indexType;
    [Tooltip("Zero based")]
    public int index;
    [Tooltip("If this is true the snap scroll will jump to the index, otherwise it will lerp there.")]
    public bool jump;
    [Tooltip("If jump is false this is the time it will take to lerp to the index")]
    public float duration;

    public MoveInfo(
      ContentScrollSnapHorizontal.MoveInfo.IndexType _indexType,
      int _index)
    {
      this.indexType = _indexType;
      this.index = _index;
      this.jump = true;
      this.duration = 0.0f;
    }

    public MoveInfo(
      ContentScrollSnapHorizontal.MoveInfo.IndexType _indexType,
      int _index,
      bool _jump,
      float _duration)
    {
      this.indexType = _indexType;
      this.index = _index;
      this.jump = _jump;
      this.duration = _duration;
    }

    public enum IndexType
    {
      childIndex,
      positionIndex,
    }
  }
}
