// Decompiled with JetBrains decompiler
// Type: GiveBuffFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class GiveBuffFilter : 
  IGiveUtilFilter,
  IDynamicReference,
  IDynamicCopy<IGiveUtilFilter>,
  IReference
{
  public SharedPInt m_BuffID;

  public void SafeSetReferenceID(int uid) => this.m_BuffID?.SafeSetReferenceID(uid);

  public IGiveUtilFilter Copy()
  {
    GiveBuffFilter giveBuffFilter = ReferencePool.Acquire<GiveBuffFilter>();
    giveBuffFilter.m_BuffID = this.m_BuffID?.Copy();
    return (IGiveUtilFilter) giveBuffFilter;
  }

  public void Clear()
  {
    SharedPInt buffId = this.m_BuffID;
    if (buffId == null)
      return;
    ((IReference) buffId).Release();
  }

  public bool IsFilterUnit(BeUnit beUnit)
  {
    if (beUnit.Invalid())
      return true;
    return this.m_BuffID != null && this.m_BuffID.Value > 0 && Singleton<BuffManager>.instance.GetBuff((IBuffTarget) beUnit, this.m_BuffID.Value) != null;
  }
}
