// Decompiled with JetBrains decompiler
// Type: SuperScrollView.LoopListViewItem2
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Opsive.Shared.Game;
using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SuperScrollView;

public class LoopListViewItem2 : MonoBehaviour
{
  private int mItemIndex = -1;
  private int mItemId = -1;
  private LoopListView2 mParentListView;
  private bool mIsInitHandlerCalled;
  private string mItemPrefabName;
  private RectTransform mCachedRectTransform;
  private float mPadding;
  private float mDistanceWithViewPortSnapCenter;
  private int mItemCreatedCheckFrameCount;
  private float mStartPosOffset;
  private object mUserObjectData;
  private int mUserIntData1;
  private int mUserIntData2;
  private string mUserStringData1;
  private string mUserStringData2;
  [SerializeField]
  private int mCompositeReallyCount;
  [SerializeField]
  private List<Transform> recycleTrans;
  public bool mIsCompositeItem;
  public List<Transform> mCompositeChild;
  public SubItemSortType mSubItemSortType;
  public int subItemFixedCount;
  public float subItemSpacing;
  public LoopListViewItem2.CompositeSpacingAlignType subItemSpacingAlignType = LoopListViewItem2.CompositeSpacingAlignType.CenterAutoJustify;
  public SubItemActiveType childActiveType;
  public SubItemActiveType selfActiveType;

  public int CompositeReallyCount
  {
    get
    {
      return this.mCompositeReallyCount <= 0 ? this.mCompositeChild.Count : this.mCompositeReallyCount;
    }
  }

  public object UserObjectData
  {
    get => this.mUserObjectData;
    set => this.mUserObjectData = value;
  }

  public int UserIntData1
  {
    get => this.mUserIntData1;
    set => this.mUserIntData1 = value;
  }

  public int UserIntData2
  {
    get => this.mUserIntData2;
    set => this.mUserIntData2 = value;
  }

  public string UserStringData1
  {
    get => this.mUserStringData1;
    set => this.mUserStringData1 = value;
  }

  public string UserStringData2
  {
    get => this.mUserStringData2;
    set => this.mUserStringData2 = value;
  }

  public float DistanceWithViewPortSnapCenter
  {
    get => this.mDistanceWithViewPortSnapCenter;
    set => this.mDistanceWithViewPortSnapCenter = value;
  }

  public float StartPosOffset
  {
    get => this.mStartPosOffset;
    set => this.mStartPosOffset = value;
  }

  public int ItemCreatedCheckFrameCount
  {
    get => this.mItemCreatedCheckFrameCount;
    set => this.mItemCreatedCheckFrameCount = value;
  }

  public float Padding
  {
    get => this.mPadding;
    set => this.mPadding = value;
  }

  public RectTransform CachedRectTransform
  {
    get
    {
      if ((Object) this.mCachedRectTransform == (Object) null)
        this.mCachedRectTransform = GameObjectExtensions.GetCachedComponent<RectTransform>(this.gameObject);
      return this.mCachedRectTransform;
    }
  }

  public string ItemPrefabName
  {
    get => this.mItemPrefabName;
    set => this.mItemPrefabName = value;
  }

  public int ItemIndex
  {
    get => this.mItemIndex;
    set => this.mItemIndex = value;
  }

  public int ItemId
  {
    get => this.mItemId;
    set => this.mItemId = value;
  }

  public bool IsInitHandlerCalled
  {
    get => this.mIsInitHandlerCalled;
    set => this.mIsInitHandlerCalled = value;
  }

  public LoopListView2 ParentListView
  {
    get => this.mParentListView;
    set => this.mParentListView = value;
  }

  public float TopY
  {
    get
    {
      switch (this.ParentListView.ArrangeType)
      {
        case ListItemArrangeType.TopToBottom:
          return this.CachedRectTransform.anchoredPosition3D.y;
        case ListItemArrangeType.BottomToTop:
          return this.CachedRectTransform.anchoredPosition3D.y + this.CachedRectTransform.rect.height;
        default:
          return 0.0f;
      }
    }
  }

  public float BottomY
  {
    get
    {
      switch (this.ParentListView.ArrangeType)
      {
        case ListItemArrangeType.TopToBottom:
          return this.CachedRectTransform.anchoredPosition3D.y - this.CachedRectTransform.rect.height;
        case ListItemArrangeType.BottomToTop:
          return this.CachedRectTransform.anchoredPosition3D.y;
        default:
          return 0.0f;
      }
    }
  }

  public float LeftX
  {
    get
    {
      switch (this.ParentListView.ArrangeType)
      {
        case ListItemArrangeType.LeftToRight:
          return this.CachedRectTransform.anchoredPosition3D.x;
        case ListItemArrangeType.RightToLeft:
          return this.CachedRectTransform.anchoredPosition3D.x - this.CachedRectTransform.rect.width;
        default:
          return 0.0f;
      }
    }
  }

  public float RightX
  {
    get
    {
      switch (this.ParentListView.ArrangeType)
      {
        case ListItemArrangeType.LeftToRight:
          return this.CachedRectTransform.anchoredPosition3D.x + this.CachedRectTransform.rect.width;
        case ListItemArrangeType.RightToLeft:
          return this.CachedRectTransform.anchoredPosition3D.x;
        default:
          return 0.0f;
      }
    }
  }

  public float ItemSize
  {
    get
    {
      return this.ParentListView.IsVertList ? this.CachedRectTransform.rect.height : this.CachedRectTransform.rect.width;
    }
  }

  public float ItemSizeWithPadding => this.ItemSize + this.mPadding;

  public void Initial()
  {
    if (!this.mIsCompositeItem)
      return;
    if (LinqExtensions.IsNullOrEmpty<Transform>((IList<Transform>) this.mCompositeChild))
    {
      int childCount = this.transform.childCount;
      for (int index = 0; index < childCount; ++index)
      {
        Transform child = this.transform.GetChild(index);
        this.InitialChild(child);
        this.mCompositeChild.Add(child);
      }
      List<Transform> mCompositeChild = this.mCompositeChild;
      // ISSUE: explicit non-virtual call
      this.mCompositeReallyCount = mCompositeChild?.Count ?? 0;
    }
    if (this.mSubItemSortType == SubItemSortType.Null)
      return;
    this.SetChildItemAnchors();
    this.UpdateCompositeItemCount();
  }

  public void SetCompositeReallyCount(int count) => this.mCompositeReallyCount = count;

  private void InitialChild(Transform child)
  {
    if (this.childActiveType != SubItemActiveType.CanvasGroup || !((Object) child.GetComponent<CanvasGroup>() == (Object) null))
      return;
    child.gameObject.AddComponent<CanvasGroup>();
  }

  private void SetChildItemAnchors()
  {
    if (LinqExtensions.IsNullOrEmpty<Transform>((IList<Transform>) this.mCompositeChild))
      return;
    int childCount = this.transform.childCount;
    for (int index = 0; index < childCount; ++index)
    {
      RectTransform component = this.transform.GetChild(index).GetComponent<RectTransform>();
      component.anchorMin = new Vector2(0.0f, 1f);
      component.anchorMax = new Vector2(0.0f, 1f);
      component.pivot = new Vector2(0.0f, 1f);
    }
  }

  public void HideOrShowSelfByScale(bool isShow)
  {
    if (isShow)
      this.gameObject.ShowLoopItemShow();
    else
      this.gameObject.HideLoopItemShow();
  }

  public void SetCompositeChildActive(int index, bool isActive)
  {
    GameObject compositeChild = this.GetCompositeChild(index);
    if ((Object) compositeChild == (Object) null)
      return;
    ActiveFactory.SetItemState(compositeChild.transform, this.childActiveType, isActive);
  }

  public void SetSelfActive(bool isActive)
  {
    ActiveFactory.SetItemState(this.transform, this.selfActiveType, isActive);
  }

  public GameObject GetCompositeChild(int index)
  {
    if (!this.mIsCompositeItem)
    {
      Debug.LogWarning((object) $" {this.name} 非复合节点不可设置子节点状态");
      return (GameObject) null;
    }
    if (LinqExtensions.IsNullOrEmpty<Transform>((IList<Transform>) this.mCompositeChild))
    {
      Debug.LogWarning((object) $" {this.name} 缺少复合节点配置");
      return (GameObject) null;
    }
    if (index >= 0 && index < this.mCompositeChild.Count)
      return this.mCompositeChild[index].gameObject;
    Debug.LogWarning((object) $" {this.name} 复合节点索引{index}越界，将遍历添加");
    return (GameObject) null;
  }

  public int GetChildCount()
  {
    List<Transform> mCompositeChild = this.mCompositeChild;
    // ISSUE: explicit non-virtual call
    return mCompositeChild?.Count ?? 0;
  }

  public void ForceUpdateCompositeItemPos()
  {
    if ((bool) (Object) this.CachedRectTransform)
      this.CachedRectTransform.ForceUpdateRectTransforms();
    this.UpdateCompositeItemCount();
  }

  public void UpdateCompositeItemCount()
  {
    if ((Object) this.mParentListView == (Object) null || LinqExtensions.IsNullOrEmpty<Transform>((IList<Transform>) this.mCompositeChild))
      return;
    if (this.mSubItemSortType == SubItemSortType.Null)
    {
      Debug.LogWarning((object) "复合节点类型为 Null，不需要适配，请查看是否配置有问题");
    }
    else
    {
      GameObject gameObject1 = this.mCompositeChild[0].gameObject;
      gameObject1.GetComponent<RectTransform>();
      float viewPortWidth = this.mParentListView.ViewPortWidth;
      int count = this.mCompositeChild.Count;
      int num1 = this.mCompositeReallyCount > 0 ? this.mCompositeReallyCount : count;
      float width = gameObject1.GetComponent<RectTransform>().rect.width;
      float num2 = Mathf.Max(0.0f, this.subItemSpacing);
      int num3 = num1;
      if (this.mSubItemSortType == SubItemSortType.FixedCount)
        num3 = this.subItemFixedCount;
      if (this.mSubItemSortType == SubItemSortType.DynamicBySize)
      {
        num3 = (double) num2 <= 0.0 ? Mathf.FloorToInt(viewPortWidth / width) : Mathf.FloorToInt((float) (((double) viewPortWidth + (double) num2) / ((double) width + (double) num2)));
        if (num3 <= 0)
          num3 = 1;
      }
      float num4;
      float num5;
      if ((double) num2 > 0.0)
      {
        float num6 = (float) ((double) num3 * (double) width + (double) (num3 - 1) * (double) num2);
        switch (this.subItemSpacingAlignType)
        {
          case LoopListViewItem2.CompositeSpacingAlignType.Center:
            num4 = Mathf.Max(0.0f, (float) (((double) viewPortWidth - (double) num6) * 0.5));
            num5 = num2;
            break;
          case LoopListViewItem2.CompositeSpacingAlignType.CenterAutoJustify:
            if (num3 > 1 && (double) num6 < (double) viewPortWidth)
            {
              num4 = 0.0f;
              num5 = num2 + (viewPortWidth - num6) / (float) (num3 - 1);
              break;
            }
            num4 = Mathf.Max(0.0f, (float) (((double) viewPortWidth - (double) num6) * 0.5));
            num5 = num2;
            break;
          default:
            num4 = 0.0f;
            num5 = num2;
            break;
        }
      }
      else
      {
        float num7 = (viewPortWidth - width * (float) num3) / (float) (num3 + 1);
        if ((double) num7 < 0.0)
          num7 = 0.0f;
        num4 = num7;
        num5 = num7;
      }
      if (num3 > num1)
      {
        int num8 = num3 - num1;
        for (int index = 0; index < num8; ++index)
        {
          GameObject gameObject2 = this.GetRecycleItem();
          if (!(bool) (Object) gameObject2)
          {
            gameObject2 = Object.Instantiate<GameObject>(gameObject1, Vector3.zero, Quaternion.identity, this.transform);
            RectTransform component = gameObject2.GetComponent<RectTransform>();
            component.localScale = Vector3.one;
            component.anchoredPosition3D = Vector3.zero;
            component.rotation = Quaternion.identity;
            this.mCompositeChild.Add(gameObject2.transform);
          }
          gameObject2.gameObject.CustomActive(true);
        }
      }
      else if (num3 < num1)
      {
        for (int index = num1; index > num3; --index)
        {
          Transform transform = this.mCompositeChild[index - 1];
          transform.gameObject.CustomActive(false);
          if (this.recycleTrans == null)
            this.recycleTrans = new List<Transform>();
          this.recycleTrans.Add(transform);
        }
      }
      float x = num4;
      for (int index = 0; index < this.mCompositeChild.Count; ++index)
      {
        GameObject gameObject3 = this.mCompositeChild[index].gameObject;
        gameObject3.transform.localScale = Vector3.one;
        gameObject3.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(x, 0.0f, 0.0f);
        x = x + width + num5;
      }
      this.mCompositeReallyCount = num3;
    }
  }

  private GameObject GetRecycleItem()
  {
    List<Transform> recycleTrans1 = this.recycleTrans;
    if (recycleTrans1 == null || recycleTrans1.Count <= 0)
      return (GameObject) null;
    List<Transform> recycleTrans2 = this.recycleTrans;
    Transform transform = recycleTrans2[recycleTrans2.Count - 1];
    this.recycleTrans.RemoveAt(this.recycleTrans.Count - 1);
    return transform.gameObject;
  }

  private void OnDestroy()
  {
    this.recycleTrans?.Clear();
    this.recycleTrans = (List<Transform>) null;
  }

  public enum CompositeSpacingAlignType
  {
    LeftEdge,
    Center,
    CenterAutoJustify,
  }
}
