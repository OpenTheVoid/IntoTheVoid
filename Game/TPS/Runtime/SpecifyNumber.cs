// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpecifyNumber
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class SpecifyNumber : EntityArrangementGetCountFunc
{
  public SharedPFloat number;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.number?.SafeSetReferenceID(uid);
  }

  public override IEntityGetCount Copy()
  {
    SpecifyNumber specifyNumber = ReferencePool.Acquire<SpecifyNumber>();
    specifyNumber.number = this.number?.Copy();
    return (IEntityGetCount) specifyNumber;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat number = this.number;
    if (number == null)
      return;
    ((IReference) number).Release();
  }

  public override int GetCount() => this.number == null ? 1 : (int) this.number.Value;
}
