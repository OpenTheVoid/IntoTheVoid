// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.SharedParamsArray
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;

#nullable disable
namespace TPS.RunTime.Battle;

public class SharedParamsArray : SharedData
{
  private bool isCopy;

  public SharedParams[] DestParamsArray { get; set; }

  public static SharedParamsArray New()
  {
    SharedParamsArray sharedParamsArray = ReferencePool.Acquire<SharedParamsArray>();
    sharedParamsArray.RefCount = 0;
    return sharedParamsArray;
  }

  public static SharedParamsArray NewCopy(SharedParams[] destParamsArray)
  {
    SharedParamsArray sharedParamsArray = SharedParamsArray.New();
    sharedParamsArray.DestParamsArray = destParamsArray.Copy();
    sharedParamsArray.isCopy = true;
    return sharedParamsArray;
  }

  public static SharedParamsArray New(SharedParams[] destParamsArray)
  {
    SharedParamsArray sharedParamsArray = SharedParamsArray.New();
    sharedParamsArray.DestParamsArray = destParamsArray;
    return sharedParamsArray;
  }

  public virtual SharedParamsArray Use()
  {
    ++this.RefCount;
    return this;
  }

  public override void Recycle() => base.Recycle();

  public override void Clear()
  {
    base.Clear();
    if (this.isCopy && this.DestParamsArray != null)
    {
      foreach (SharedParams destParams in this.DestParamsArray)
      {
        if (destParams != null)
          ((IReference) destParams).Release();
      }
      GameFramework.Pool.ArrayPool<SharedParams>.Shared.Return(this.DestParamsArray, true);
    }
    this.DestParamsArray = (SharedParams[]) null;
  }
}
