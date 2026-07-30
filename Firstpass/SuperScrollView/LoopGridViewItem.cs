// Decompiled with JetBrains decompiler
// Type: SuperScrollView.LoopGridViewItem
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace SuperScrollView;

public class LoopGridViewItem : MonoBehaviour
{
  private int mItemIndex = -1;
  private int mRow = -1;
  private int mColumn = -1;
  private int mItemId = -1;
  private LoopGridView mParentGridView;
  private bool mIsInitHandlerCalled;
  private string mItemPrefabName;
  private RectTransform mCachedRectTransform;
  private int mItemCreatedCheckFrameCount;
  private object mUserObjectData;
  private int mUserIntData1;
  private int mUserIntData2;
  private string mUserStringData1;
  private string mUserStringData2;
  private LoopGridViewItem mPrevItem;
  private LoopGridViewItem mNextItem;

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

  public int ItemCreatedCheckFrameCount
  {
    get => this.mItemCreatedCheckFrameCount;
    set => this.mItemCreatedCheckFrameCount = value;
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

  public int Row
  {
    get => this.mRow;
    set => this.mRow = value;
  }

  public int Column
  {
    get => this.mColumn;
    set => this.mColumn = value;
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

  public LoopGridView ParentGridView
  {
    get => this.mParentGridView;
    set => this.mParentGridView = value;
  }

  public LoopGridViewItem PrevItem
  {
    get => this.mPrevItem;
    set => this.mPrevItem = value;
  }

  public LoopGridViewItem NextItem
  {
    get => this.mNextItem;
    set => this.mNextItem = value;
  }
}
