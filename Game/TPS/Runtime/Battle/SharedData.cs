// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.SharedData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class SharedData : IReference
{
  public int RefCount;

  public virtual void Recycle()
  {
    --this.RefCount;
    if (this.RefCount > 0)
      return;
    ((IReference) this).Release();
  }

  public virtual void Clear() => this.RefCount = 0;
}
