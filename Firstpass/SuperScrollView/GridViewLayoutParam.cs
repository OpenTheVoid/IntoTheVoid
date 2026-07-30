// Decompiled with JetBrains decompiler
// Type: SuperScrollView.GridViewLayoutParam
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace SuperScrollView;

public class GridViewLayoutParam
{
  public int mColumnOrRowCount;
  public float mItemWidthOrHeight;
  public float mPadding1;
  public float mPadding2;
  public float[] mCustomColumnOrRowOffsetArray;

  public bool CheckParam()
  {
    if (this.mColumnOrRowCount <= 0)
    {
      Debug.LogError((object) "mColumnOrRowCount shoud be > 0");
      return false;
    }
    if ((double) this.mItemWidthOrHeight <= 0.0)
    {
      Debug.LogError((object) "mItemWidthOrHeight shoud be > 0");
      return false;
    }
    if (this.mCustomColumnOrRowOffsetArray == null || this.mCustomColumnOrRowOffsetArray.Length == this.mColumnOrRowCount)
      return true;
    Debug.LogError((object) "mGroupOffsetArray.Length != mColumnOrRowCount");
    return false;
  }
}
