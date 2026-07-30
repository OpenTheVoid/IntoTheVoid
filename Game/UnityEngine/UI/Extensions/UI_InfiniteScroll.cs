// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UI_InfiniteScroll
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Infinite Scroll")]
public class UI_InfiniteScroll : MonoBehaviour
{
  [Tooltip("If false, will Init automatically, otherwise you need to call Init() method")]
  public bool InitByUser;
  protected ScrollRect _scrollRect;
  private ContentSizeFitter _contentSizeFitter;
  private VerticalLayoutGroup _verticalLayoutGroup;
  private HorizontalLayoutGroup _horizontalLayoutGroup;
  private GridLayoutGroup _gridLayoutGroup;
  protected bool _isVertical;
  protected bool _isHorizontal;
  private float _disableMarginX;
  private float _disableMarginY;
  private bool _hasDisabledGridComponents;
  protected List<RectTransform> items = new List<RectTransform>();
  private Vector2 _newAnchoredPosition = Vector2.zero;
  private float _threshold = 100f;
  private int _itemCount;
  private float _recordOffsetX;
  private float _recordOffsetY;

  protected virtual void Awake()
  {
    if (this.InitByUser)
      return;
    this.Init();
  }

  public virtual void SetNewItems(ref List<Transform> newItems)
  {
    if (!((Object) this._scrollRect != (Object) null) || (Object) this._scrollRect.content == (Object) null && newItems == null)
      return;
    if (this.items != null)
      this.items.Clear();
    for (int index = this._scrollRect.content.childCount - 1; index >= 0; --index)
    {
      Transform child = this._scrollRect.content.GetChild(index);
      child.SetParent((Transform) null);
      Object.DestroyImmediate((Object) child.gameObject);
    }
    foreach (Transform transform in newItems)
      transform.SetParent((Transform) this._scrollRect.content);
    this.SetItems();
  }

  private void SetItems()
  {
    for (int index = 0; index < this._scrollRect.content.childCount; ++index)
      this.items.Add(this._scrollRect.content.GetChild(index).GetComponent<RectTransform>());
    this._itemCount = this._scrollRect.content.childCount;
  }

  public void Init()
  {
    if ((Object) this.GetComponent<ScrollRect>() != (Object) null)
    {
      this._scrollRect = this.GetComponent<ScrollRect>();
      this._scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnScroll));
      this._scrollRect.movementType = ScrollRect.MovementType.Unrestricted;
      if ((Object) this._scrollRect.content.GetComponent<VerticalLayoutGroup>() != (Object) null)
        this._verticalLayoutGroup = this._scrollRect.content.GetComponent<VerticalLayoutGroup>();
      if ((Object) this._scrollRect.content.GetComponent<HorizontalLayoutGroup>() != (Object) null)
        this._horizontalLayoutGroup = this._scrollRect.content.GetComponent<HorizontalLayoutGroup>();
      if ((Object) this._scrollRect.content.GetComponent<GridLayoutGroup>() != (Object) null)
        this._gridLayoutGroup = this._scrollRect.content.GetComponent<GridLayoutGroup>();
      if ((Object) this._scrollRect.content.GetComponent<ContentSizeFitter>() != (Object) null)
        this._contentSizeFitter = this._scrollRect.content.GetComponent<ContentSizeFitter>();
      this._isHorizontal = this._scrollRect.horizontal;
      this._isVertical = this._scrollRect.vertical;
      if (this._isHorizontal && this._isVertical)
        Debug.LogError((object) "UI_InfiniteScroll doesn't support scrolling in both directions, please choose one direction (horizontal or vertical)");
      this.SetItems();
    }
    else
      Debug.LogError((object) "UI_InfiniteScroll => No ScrollRect component found");
  }

  private void DisableGridComponents()
  {
    if (this._isVertical)
    {
      this._recordOffsetY = this.items[1].GetComponent<RectTransform>().anchoredPosition.y - this.items[0].GetComponent<RectTransform>().anchoredPosition.y;
      if ((double) this._recordOffsetY < 0.0)
        this._recordOffsetY *= -1f;
      this._disableMarginY = (float) ((double) this._recordOffsetY * (double) this._itemCount / 2.0);
    }
    if (this._isHorizontal)
    {
      this._recordOffsetX = this.items[1].GetComponent<RectTransform>().anchoredPosition.x - this.items[0].GetComponent<RectTransform>().anchoredPosition.x;
      if ((double) this._recordOffsetX < 0.0)
        this._recordOffsetX *= -1f;
      this._disableMarginX = (float) ((double) this._recordOffsetX * (double) this._itemCount / 2.0);
    }
    if ((bool) (Object) this._verticalLayoutGroup)
      this._verticalLayoutGroup.enabled = false;
    if ((bool) (Object) this._horizontalLayoutGroup)
      this._horizontalLayoutGroup.enabled = false;
    if ((bool) (Object) this._contentSizeFitter)
      this._contentSizeFitter.enabled = false;
    if ((bool) (Object) this._gridLayoutGroup)
      this._gridLayoutGroup.enabled = false;
    this._hasDisabledGridComponents = true;
  }

  public void OnScroll(Vector2 pos)
  {
    if (!this._hasDisabledGridComponents)
      this.DisableGridComponents();
    for (int index = 0; index < this.items.Count; ++index)
    {
      if (this._isHorizontal)
      {
        if ((double) this._scrollRect.transform.InverseTransformPoint(this.items[index].gameObject.transform.position).x > (double) this._disableMarginX + (double) this._threshold)
        {
          this._newAnchoredPosition = this.items[index].anchoredPosition;
          this._newAnchoredPosition.x -= (float) this._itemCount * this._recordOffsetX;
          this.items[index].anchoredPosition = this._newAnchoredPosition;
          this._scrollRect.content.GetChild(this._itemCount - 1).transform.SetAsFirstSibling();
        }
        else if ((double) this._scrollRect.transform.InverseTransformPoint(this.items[index].gameObject.transform.position).x < -(double) this._disableMarginX)
        {
          this._newAnchoredPosition = this.items[index].anchoredPosition;
          this._newAnchoredPosition.x += (float) this._itemCount * this._recordOffsetX;
          this.items[index].anchoredPosition = this._newAnchoredPosition;
          this._scrollRect.content.GetChild(0).transform.SetAsLastSibling();
        }
      }
      if (this._isVertical)
      {
        if ((double) this._scrollRect.transform.InverseTransformPoint(this.items[index].gameObject.transform.position).y > (double) this._disableMarginY + (double) this._threshold)
        {
          this._newAnchoredPosition = this.items[index].anchoredPosition;
          this._newAnchoredPosition.y -= (float) this._itemCount * this._recordOffsetY;
          this.items[index].anchoredPosition = this._newAnchoredPosition;
          this._scrollRect.content.GetChild(this._itemCount - 1).transform.SetAsFirstSibling();
        }
        else if ((double) this._scrollRect.transform.InverseTransformPoint(this.items[index].gameObject.transform.position).y < -(double) this._disableMarginY)
        {
          this._newAnchoredPosition = this.items[index].anchoredPosition;
          this._newAnchoredPosition.y += (float) this._itemCount * this._recordOffsetY;
          this.items[index].anchoredPosition = this._newAnchoredPosition;
          this._scrollRect.content.GetChild(0).transform.SetAsLastSibling();
        }
      }
    }
  }
}
