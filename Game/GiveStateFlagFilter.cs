// Decompiled with JetBrains decompiler
// Type: GiveStateFlagFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class GiveStateFlagFilter : 
  IGiveUtilFilter,
  IDynamicReference,
  IDynamicCopy<IGiveUtilFilter>,
  IReference
{
  public StateFlag m_StateFlag;

  public void SafeSetReferenceID(int uid)
  {
  }

  public IGiveUtilFilter Copy()
  {
    GiveStateFlagFilter giveStateFlagFilter = ReferencePool.Acquire<GiveStateFlagFilter>();
    giveStateFlagFilter.m_StateFlag = this.m_StateFlag;
    return (IGiveUtilFilter) giveStateFlagFilter;
  }

  public void Clear()
  {
  }

  public bool IsFilterUnit(BeUnit beUnit)
  {
    return beUnit.Invalid() || (beUnit.LFlag & this.m_StateFlag) != 0;
  }
}
