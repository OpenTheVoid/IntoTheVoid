// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.HaveBuffFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class HaveBuffFilter : IBeUnitPredict
{
  public SharedPInt m_BuffID;
  public HaveBuffFilter.CompareOP m_CompareOP;
  public SharedPInt m_BuffStack;

  public override void SafeSetReferenceID(int uid)
  {
    this.m_BuffID?.SafeSetReferenceID(uid);
    this.m_BuffStack?.SafeSetReferenceID(uid);
  }

  protected override bool _invoke(BeUnit unit)
  {
    int num = 0;
    BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) unit, this.m_BuffID.Value);
    if (buff != null)
      num = buff.buffLayer;
    switch (this.m_CompareOP)
    {
      case HaveBuffFilter.CompareOP.大于等于:
        return num >= this.m_BuffStack.Value;
      case HaveBuffFilter.CompareOP.大于:
        return num > this.m_BuffStack.Value;
      case HaveBuffFilter.CompareOP.等于:
        return num == this.m_BuffStack.Value;
      case HaveBuffFilter.CompareOP.小于:
        return num < this.m_BuffStack.Value;
      case HaveBuffFilter.CompareOP.小于等于:
        return num <= this.m_BuffStack.Value;
      default:
        return false;
    }
  }

  public override IBeUnitPredict Copy()
  {
    HaveBuffFilter haveBuffFilter = ReferencePool.Acquire<HaveBuffFilter>();
    haveBuffFilter.m_Reverse = this.m_Reverse;
    haveBuffFilter.m_BuffID = this.m_BuffID?.Copy();
    haveBuffFilter.m_CompareOP = this.m_CompareOP;
    haveBuffFilter.m_BuffStack = this.m_BuffStack?.Copy();
    return (IBeUnitPredict) haveBuffFilter;
  }

  public override void Clear()
  {
    SharedPInt buffId = this.m_BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedPInt buffStack = this.m_BuffStack;
    if (buffStack == null)
      return;
    ((IReference) buffStack).Release();
  }

  public enum CompareOP
  {
    大于等于,
    大于,
    等于,
    小于,
    小于等于,
  }
}
