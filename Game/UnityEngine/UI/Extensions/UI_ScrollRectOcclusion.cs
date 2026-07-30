// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UI_ScrollRectOcclusion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Scrollrect Occlusion")]
public class UI_ScrollRectOcclusion : MonoBehaviour
{
  public bool InitByUser;
  private ScrollRect _scrollRect;
  private ContentSizeFitter _contentSizeFitter;
  private VerticalLayoutGroup _verticalLayoutGroup;
  private HorizontalLayoutGroup _horizontalLayoutGroup;
  private GridLayoutGroup _gridLayoutGroup;
  private bool _isVertical;
  private bool _isHorizontal;
  private float _disableMarginX;
  private float _disableMarginY;
  private bool hasDisabledGridComponents;
  private List<RectTransform> items = new List<RectTransform>();

  private void Awake()
  {
    if (this.InitByUser)
      return;
    this.Init();
  }

  public void Init()
  {
    if ((Object) this.GetComponent<ScrollRect>() != (Object) null)
    {
      this._scrollRect = this.GetComponent<ScrollRect>();
      this._scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnScroll));
      this._isHorizontal = this._scrollRect.horizontal;
      this._isVertical = this._scrollRect.vertical;
      for (int index = 0; index < this._scrollRect.content.childCount; ++index)
        this.items.Add(this._scrollRect.content.GetChild(index).GetComponent<RectTransform>());
      if ((Object) this._scrollRect.content.GetComponent<VerticalLayoutGroup>() != (Object) null)
        this._verticalLayoutGroup = this._scrollRect.content.GetComponent<VerticalLayoutGroup>();
      if ((Object) this._scrollRect.content.GetComponent<HorizontalLayoutGroup>() != (Object) null)
        this._horizontalLayoutGroup = this._scrollRect.content.GetComponent<HorizontalLayoutGroup>();
      if ((Object) this._scrollRect.content.GetComponent<GridLayoutGroup>() != (Object) null)
        this._gridLayoutGroup = this._scrollRect.content.GetComponent<GridLayoutGroup>();
      if (!((Object) this._scrollRect.content.GetComponent<ContentSizeFitter>() != (Object) null))
        return;
      this._contentSizeFitter = this._scrollRect.content.GetComponent<ContentSizeFitter>();
    }
    else
      Debug.LogError((object) "UI_ScrollRectOcclusion => No ScrollRect component found");
  }

  private void DisableGridComponents()
  {
    if (this._isVertical)
      this._disableMarginY = this._scrollRect.GetComponent<RectTransform>().rect.height / 2f + this.items[0].sizeDelta.y;
    if (this._isHorizontal)
      this._disableMarginX = this._scrollRect.GetComponent<RectTransform>().rect.width / 2f + this.items[0].sizeDelta.x;
    if ((bool) (Object) this._verticalLayoutGroup)
      this._verticalLayoutGroup.enabled = false;
    if ((bool) (Object) this._horizontalLayoutGroup)
      this._horizontalLayoutGroup.enabled = false;
    if ((bool) (Object) this._contentSizeFitter)
      this._contentSizeFitter.enabled = false;
    if ((bool) (Object) this._gridLayoutGroup)
      this._gridLayoutGroup.enabled = false;
    this.hasDisabledGridComponents = true;
  }

  public void OnScroll(Vector2 pos)
  {
    if (!this.hasDisabledGridComponents)
      this.DisableGridComponents();
    for (int index = 0; index < this.items.Count; ++index)
    {
      if (this._isVertical && this._isHorizontal)
      {
        if ((double) this._scrollRect.transform.InverseTransformPoint(this.items[index].position).y < -(double) this._disableMarginY || (double) this._scrollRect.transform.InverseTransformPoint(this.items[index].position).y > (double) this._disableMarginY || (double) this._scrollRect.transform.InverseTransformPoint(this.items[index].position).x < -(double) this._disableMarginX || (double) this._scrollRect.transform.InverseTransformPoint(this.items[index].position).x > (double) this._disableMarginX)
          this.items[index].gameObject.SetActive(false);
        else
          this.items[index].gameObject.SetActive(true);
      }
      else
      {
        if (this._isVertical)
        {
          if ((double) this._scrollRect.transform.InverseTransformPoint(this.items[index].position).y < -(double) this._disableMarginY || (double) this._scrollRect.transform.InverseTransformPoint(this.items[index].position).y > (double) this._disableMarginY)
            this.items[index].gameObject.SetActive(false);
          else
            this.items[index].gameObject.SetActive(true);
        }
        if (this._isHorizontal)
        {
          if ((double) this._scrollRect.transform.InverseTransformPoint(this.items[index].position).x < -(double) this._disableMarginX || (double) this._scrollRect.transform.InverseTransformPoint(this.items[index].position).x > (double) this._disableMarginX)
            this.items[index].gameObject.SetActive(false);
          else
            this.items[index].gameObject.SetActive(true);
        }
      }
    }
  }
}
