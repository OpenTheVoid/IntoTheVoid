// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.LogicAndPredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class LogicAndPredict : IBeUnitPredict
{
  public IBeUnitPredict[] m_Filter;

  public override void SafeSetReferenceID(int uid)
  {
    IBeUnitPredict[] filter = this.m_Filter;
    if (filter == null)
      return;
    filter.SafeSetReferenceID(uid);
  }

  protected override bool _invoke(BeUnit unit)
  {
    return this.m_Filter == null || this.m_Filter._invoke(unit);
  }

  public override void Clear()
  {
    IBeUnitPredict[] filter = this.m_Filter;
    if (filter == null)
      return;
    filter.Release();
  }

  public override IBeUnitPredict Copy()
  {
    LogicAndPredict logicAndPredict = ReferencePool.Acquire<LogicAndPredict>();
    logicAndPredict.m_Reverse = this.m_Reverse;
    IBeUnitPredict[] filter = this.m_Filter;
    logicAndPredict.m_Filter = filter != null ? filter.Copy() : (IBeUnitPredict[]) null;
    return (IBeUnitPredict) logicAndPredict;
  }
}
