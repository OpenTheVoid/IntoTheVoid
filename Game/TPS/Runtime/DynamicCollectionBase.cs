// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicCollectionBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public abstract class DynamicCollectionBase : IDynamicCollectionExtended
{
  protected int EntityFirstID = -1;
  protected int BuffFirstID = -1;

  public abstract void Clear();

  public abstract string Log(int excelID, int uid);

  public virtual void ReleaseEntityParams(int uid)
  {
  }

  public virtual void CleanupBattleParams()
  {
  }
}
