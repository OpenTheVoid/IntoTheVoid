// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIResManagerStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.UI;

public class UIResManagerStats
{
  public int LoadingAssetsCount { get; set; }

  public int CachedSpritesCount { get; set; }

  public int Active3DObjectsCount { get; set; }

  public int PooledObjectsCount { get; set; }

  public void Reset()
  {
    this.LoadingAssetsCount = 0;
    this.CachedSpritesCount = 0;
    this.Active3DObjectsCount = 0;
    this.PooledObjectsCount = 0;
  }
}
