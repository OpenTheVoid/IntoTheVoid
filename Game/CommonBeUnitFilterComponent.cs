// Decompiled with JetBrains decompiler
// Type: CommonBeUnitFilterComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public class CommonBeUnitFilterComponent : CommonComponentBase
{
  public SharedPBeUnit m_Target;
  public IBeUnitPredict[] m_Filters;
  public SharedPBeUnit R_Return;

  public override void OnAwake(int uid)
  {
    this.m_Target?.SafeSetReferenceID(uid);
    IBeUnitPredict[] filters = this.m_Filters;
    if (filters != null)
      filters.SafeSetReferenceID(uid);
    this.R_Return?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonBeUnitFilterComponent unitFilterComponent = ReferencePool.Acquire<CommonBeUnitFilterComponent>();
    unitFilterComponent.m_Target = this.m_Target?.Copy();
    IBeUnitPredict[] filters = this.m_Filters;
    unitFilterComponent.m_Filters = filters != null ? filters.Copy() : (IBeUnitPredict[]) null;
    unitFilterComponent.R_Return = this.R_Return?.Copy();
    return (IComponent) unitFilterComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.m_Target;
    if (target != null)
      ((IReference) target).Release();
    IBeUnitPredict[] filters = this.m_Filters;
    if (filters != null)
      filters.Release();
    SharedPBeUnit rReturn = this.R_Return;
    if (rReturn == null)
      return;
    ((IReference) rReturn).Release();
  }

  public override bool OnEnter() => true;

  public override bool OnExit() => true;

  public interface IMatch
  {
    void SaSafeSetReferenceID(int uid);

    CommonBeUnitFilterComponent.IMatch Copy();

    void Invoke();
  }

  public abstract class MatchAbstract : CommonBeUnitFilterComponent.IMatch
  {
    public virtual void SaSafeSetReferenceID(int uid)
    {
    }

    public abstract CommonBeUnitFilterComponent.IMatch Copy();

    public virtual void Invoke()
    {
    }
  }

  public class BuffTagMatch : CommonBeUnitFilterComponent.MatchAbstract
  {
    public override CommonBeUnitFilterComponent.IMatch Copy()
    {
      throw new NotImplementedException();
    }
  }
}
