// Decompiled with JetBrains decompiler
// Type: CommonDotModifierComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using Unity.Profiling;

#nullable disable
public class CommonDotModifierComponent : CommonComponentBase
{
  public SharedPBeUnit m_DotTarget;
  public SharedPBeUnitList m_DotTargetList;
  public IDotModifier[] m_DotModifiers;
  public SharedPBeUnit m_DotCreator;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonDotModifierComponent));

  public override void EditorInit()
  {
    this.m_DotTarget = SharedPBeUnit.Acquire();
    this.m_DotTargetList = SharedPBeUnitList.Acquire();
    this.m_DotModifiers = new IDotModifier[1];
    this.m_DotModifiers[0] = (IDotModifier) new DotModifier();
    this.m_DotModifiers[0].EditorInit();
  }

  public override void OnAwake(int uid)
  {
    this.m_DotTarget?.SafeSetReferenceID(uid);
    this.m_DotTargetList?.SafeSetReferenceID(uid);
    IDotModifier[] dotModifiers = this.m_DotModifiers;
    if (dotModifiers != null)
      dotModifiers.SafeSetReferenceID(uid);
    this.m_DotCreator?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonDotModifierComponent modifierComponent = ReferencePool.Acquire<CommonDotModifierComponent>();
    modifierComponent.m_DotTarget = this.m_DotTarget?.Copy();
    modifierComponent.m_DotTargetList = this.m_DotTargetList?.Copy();
    IDotModifier[] dotModifiers = this.m_DotModifiers;
    modifierComponent.m_DotModifiers = dotModifiers != null ? dotModifiers.Copy() : (IDotModifier[]) null;
    modifierComponent.m_DotCreator = this.m_DotCreator?.Copy();
    return (IComponent) modifierComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit dotTarget = this.m_DotTarget;
    if (dotTarget != null)
      ((IReference) dotTarget).Release();
    SharedPBeUnitList dotTargetList = this.m_DotTargetList;
    if (dotTargetList != null)
      ((IReference) dotTargetList).Release();
    IDotModifier[] dotModifiers = this.m_DotModifiers;
    if (dotModifiers != null)
      dotModifiers.Release();
    SharedPBeUnit dotCreator = this.m_DotCreator;
    if (dotCreator == null)
      return;
    ((IReference) dotCreator).Release();
  }

  public override bool OnEnter()
  {
    using (CommonDotModifierComponent.s_PreparePerfMarker.Auto())
    {
      BeUnit attacker = this.m_DotCreator?.GetValue() ?? this.Caster;
      if (attacker == null)
      {
        LogManager.UnitLogError(this.Self, "@策划：添加和移除Dot 攻击者为空");
        return false;
      }
      foreach (BeUnit dotTarget in this.GetDotTargets())
      {
        if (dotTarget != null)
        {
          if (dotTarget.ExcelID == 0)
          {
            LogManager.UnitLogError(this.Self, "@策划：Dot目标是空，可能是动态参数没有正确传参");
          }
          else
          {
            foreach (IDotModifier dotModifier in this.m_DotModifiers)
              dotModifier.Invoke(attacker, dotTarget);
          }
        }
      }
    }
    return true;
  }

  public override bool OnExit() => true;

  private IEnumerable<BeUnit> GetDotTargets()
  {
    if (this.m_DotTarget?.Value != null)
      yield return this.m_DotTarget.Value;
    if (this.m_DotTargetList?.Value != null)
    {
      foreach (BeUnit dotTarget in this.m_DotTargetList.Value)
        yield return dotTarget;
    }
  }
}
