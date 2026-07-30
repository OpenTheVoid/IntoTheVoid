// Decompiled with JetBrains decompiler
// Type: SuperScrollView.LoopStaggeredGridViewItem
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace SuperScrollView;

public class LoopStaggeredGridViewItem : MonoBehaviour
{
  private int mItemIndex = -1;
  private int mItemIndexInGroup = -1;
  private int mItemId = -1;
  private float mPadding;
  private float mExtraPadding;
  private bool mIsInitHandlerCalled;
  private string mItemPrefabName;
  private RectTransform mCachedRectTransform;
  private LoopStaggeredGridView mParentListView;
  private float mDistanceWithViewPortSnapCenter;
  private int mItemCreatedCheckFrameCount;
  private float mStartPosOffset;
  private object mUserObjectData;
  private int mUserIntData1;
  private int mUserIntData2;
  private string mUserStringData1;
  private string mUserStringData2;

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

  public float ExtraPadding
  {
    get => this.mExtraPadding;
    set => this.mExtraPadding = value;
  }

  public RectTransform CachedRectTransform
  {
    get
    {
      if ((Object) this.mCachedRectTransform == (Object) null)
        this.mCachedRectTransform = this.gameObject.GetComponent<RectTransform>();
      return this.mCachedRectTransform;
    }
  }

  public string ItemPrefabName
  {
    get => this.mItemPrefabName;
    set => this.mItemPrefabName = value;
  }

  public int ItemIndexInGroup
  {
    get => this.mItemIndexInGroup;
    set => this.mItemIndexInGroup = value;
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

  public LoopStaggeredGridView ParentListView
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
}
