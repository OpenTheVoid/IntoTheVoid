// Decompiled with JetBrains decompiler
// Type: DSkillData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using TPS.RunTime;

#nullable disable
public class DSkillData : DDataBase
{
  public SkillEvent[] skillEventAry;

  public override void LoadSheet()
  {
  }

  public override void Clear()
  {
    if (this.skillEventAry != null)
    {
      for (int index = 0; index < this.skillEventAry.Length; ++index)
      {
        SkillEvent reference = this.skillEventAry[index];
        if (reference != null)
          ((IReference) reference).Release();
      }
      GameFramework.Pool.ArrayPool<SkillEvent>.Shared.Return(this.skillEventAry, true);
    }
    base.Clear();
  }

  public void Release() => ReferencePool.Release((IReference) this);

  public void ResetReferenceID()
  {
    if (this.skillEventAry == null)
      return;
    for (int index = 0; index < this.skillEventAry.Length; ++index)
      this.skillEventAry[index]?.ResetReferenceID();
  }
}
