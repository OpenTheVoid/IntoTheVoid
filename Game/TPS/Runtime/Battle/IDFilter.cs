// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.IDFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class IDFilter : IBeUnitPredict
{
  public SharedPInt ID;

  public override void SafeSetReferenceID(int uid) => this.ID?.SafeSetReferenceID(uid);

  public override IBeUnitPredict Copy()
  {
    IDFilter idFilter = ReferencePool.Acquire<IDFilter>();
    idFilter.m_Reverse = this.m_Reverse;
    idFilter.ID = this.ID?.Copy();
    return (IBeUnitPredict) idFilter;
  }

  protected override bool _invoke(BeUnit unit) => unit.ExcelID == this.ID.Value;

  public override void Clear()
  {
    SharedPInt id = this.ID;
    if (id == null)
      return;
    ((IReference) id).Release();
  }
}
