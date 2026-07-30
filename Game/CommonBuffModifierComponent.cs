// Decompiled with JetBrains decompiler
// Type: CommonBuffModifierComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonBuffModifierComponent : CommonComponentBase
{
  public SharedPBeUnit m_BuffTarget;
  public SharedPBeUnitList m_BuffTargetList;
  public BuffModifier[] m_BuffModifiers;
  public SharedPBeUnit BuffCreator;
  public SharedPBool UpdateSnapShoot;
  public SharedPBool DeadIgnore;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonBuffModifierComponent));

  public override void EditorInit()
  {
    this.m_BuffTarget = SharedPBeUnit.Acquire();
    this.m_BuffTargetList = SharedPBeUnitList.Acquire();
    this.m_BuffModifiers = new BuffModifier[1];
    this.m_BuffModifiers[0] = new BuffModifier();
    this.m_BuffModifiers[0].EditorInit();
    this.BuffCreator = SharedPBeUnit.Acquire();
    this.UpdateSnapShoot = SharedPBool.Acquire();
  }

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    using (CommonBuffModifierComponent.s_PreparePerfMarker.Auto())
      this.ProcessBuffTargets(this.Self);
    return base.OnEnter();
  }

  public override void OnEnter(BaseUnit context)
  {
    using (CommonBuffModifierComponent.s_PreparePerfMarker.Auto())
      this.ProcessBuffTargets(context);
  }

  private void ProcessBuffTargets(BaseUnit self)
  {
    int uid1 = self.UID;
    SharedPBool updateSnapShoot = this.UpdateSnapShoot;
    bool flag = updateSnapShoot != null && updateSnapShoot.GetValue(uid1);
    BeUnit creator = this.GetCreator(self);
    ContextType contextType = this.GetContextType(self);
    if (this.m_BuffTarget?.GetValue(uid1) != null)
    {
      BeUnit beUnit = this.m_BuffTarget.GetValue(uid1);
      if (beUnit != null)
      {
        BaseUnit lastCreator = self;
        BeUnit target = beUnit;
        BuffModifier[] buffModifiers = this.m_BuffModifiers;
        int context = (int) contextType;
        BeUnit originalCreator = creator;
        int num1 = flag ? 1 : 0;
        SharedPBool deadIgnore = this.DeadIgnore;
        int num2 = deadIgnore != null ? (deadIgnore.GetValue(uid1) ? 1 : 0) : 0;
        int uid2 = uid1;
        CommonBuffModifierComponent.BuffModifierHandle(lastCreator, (IBuffTarget) target, buffModifiers, (ContextType) context, originalCreator, num1 != 0, num2 != 0, uid2);
      }
    }
    if (this.m_BuffTargetList?.GetValue(uid1) == null)
      return;
    foreach (BeUnit beUnit in this.m_BuffTargetList.GetValue(uid1))
    {
      if (beUnit != null)
      {
        BaseUnit lastCreator = self;
        BeUnit target = beUnit;
        BuffModifier[] buffModifiers = this.m_BuffModifiers;
        int context = (int) contextType;
        BeUnit originalCreator = creator;
        int num3 = flag ? 1 : 0;
        SharedPBool deadIgnore = this.DeadIgnore;
        int num4 = deadIgnore != null ? (deadIgnore.GetValue(uid1) ? 1 : 0) : 0;
        int uid3 = uid1;
        CommonBuffModifierComponent.BuffModifierHandle(lastCreator, (IBuffTarget) target, buffModifiers, (ContextType) context, originalCreator, num3 != 0, num4 != 0, uid3);
      }
    }
  }

  private BeUnit GetCreator(BaseUnit self)
  {
    int uid = self.UID;
    BeUnit creator = (BeUnit) null;
    if (this.BuffCreator != null)
      creator = this.BuffCreator.GetValue(uid);
    if (creator == null)
    {
      switch (self)
      {
        case EntityUnit entityUnit:
          creator = entityUnit.OriginalCreator;
          break;
        case SkillUnitBase skillUnitBase:
          creator = skillUnitBase.OriginalCreator;
          break;
        case BuffUnit buffUnit:
          creator = buffUnit.OriginalCreator;
          break;
      }
    }
    if (creator == null)
      creator = (BeUnit) Singleton<CharacterManager>.instance.Character;
    return creator;
  }

  private ContextType GetContextType(BaseUnit self)
  {
    ContextType contextType = ContextType.NULL;
    switch (self)
    {
      case EntityUnit _:
        contextType = ContextType.ENTITY;
        break;
      case SkillUnitBase _:
        contextType = ContextType.SKILL;
        break;
      case BuffUnit _:
        contextType = ContextType.BUFF;
        break;
    }
    return contextType;
  }

  private static void BuffModifierHandle(
    BaseUnit lastCreator,
    IBuffTarget target,
    BuffModifier[] modifiers,
    ContextType context,
    BeUnit originalCreator = null,
    bool updateSnapShoot = false,
    bool ignoreDead = false,
    int uid = 0)
  {
    if (target == null)
    {
      LogManager.UnitLogError(lastCreator, "@策划：Buff目标是空，配置错误 target = null 添加的BUFFID为：" + modifiers[0].m_BuffID.GetValue(uid).ToString());
    }
    else
    {
      if (target.GetBeUnit() == null || target.GetBeUnit().ExcelID == 0 || ignoreDead && target.GetBeUnit().IsDead)
        return;
      BeUnit beUnit = target.GetBeUnit();
      foreach (BuffModifier modifier in modifiers)
      {
        switch (modifier.m_AddOrRemove)
        {
          case BuffModifier.AddOrRemove.添加:
            SharedPFloat layer1 = modifier.m_Layer;
            int buffStack = layer1 != null ? (int) layer1.GetValue(uid) : 1;
            if (buffStack != 0)
            {
              if (modifier.m_BuffID.GetValue(uid) == 0)
                LogManager.LogError($"@策划 ExcelID: {lastCreator.ExcelID} buffModifier.m_BuffID = 0");
              BuffModifier modifierCopy = modifier;
              Action<BuffUnit> handler = (Action<BuffUnit>) (buff => CommonBuffModifierComponent.ApplyBuffModifier(buff, modifierCopy, uid));
              beUnit.AddBeforeAddBuffModifier(handler);
              SharedParams[] paramsArray = modifier.sourceParamsList;
              if (paramsArray != null && paramsArray.Length != 0)
              {
                paramsArray = new SharedParams[modifier.sourceParamsList.Length];
                for (int index = 0; index < paramsArray.Length; ++index)
                {
                  paramsArray[index] = modifier.sourceParamsList[index].Copy();
                  paramsArray[index].SafeSetReferenceID(uid);
                }
              }
              Singleton<BuffManager>.instance.AddBuff(target, modifier.m_BuffID.GetValue(uid), buffStack, lastCreator, context, paramsArray, originalCreator, updateSnapShoot);
              break;
            }
            break;
          case BuffModifier.AddOrRemove.移除:
            SharedPFloat layer2 = modifier.m_Layer;
            int buffLayer = layer2 != null ? (int) layer2.GetValue(uid) : -1;
            Singleton<BuffManager>.instance.BuffBeRemoved(target, modifier.m_BuffID.GetValue(uid), buffLayer);
            break;
        }
      }
    }
  }

  private static void ApplyBuffModifier(BuffUnit buff, BuffModifier modifier, int uid)
  {
    if (modifier == null || buff == null)
      return;
    SharedPFloat changeMaxLayer = modifier.m_ChangeMaxLayer;
    int num1;
    if (changeMaxLayer == null)
    {
      num1 = 0;
    }
    else
    {
      double num2 = (double) changeMaxLayer.GetValue(uid);
      num1 = 1;
    }
    if (num1 != 0)
    {
      buff.MaxStack = (int) modifier.m_ChangeMaxLayer.GetValue(uid);
      buff.buffLayer = Mathf.Min(buff.buffLayer, buff.MaxStack);
    }
    SharedPBool blockAfterAddBuff = modifier.BlockAfterAddBuff;
    if ((blockAfterAddBuff != null ? (blockAfterAddBuff.GetValue(uid) ? 1 : 0) : 0) == 0)
      return;
    buff.AddStatus(BuffStatus.BlockAfterAddBuff);
  }

  private static void ChangeBuffMaxStack(BuffUnit buff, BuffModifier modifier)
  {
    SharedPFloat changeMaxLayer = modifier.m_ChangeMaxLayer;
    int num1;
    if (changeMaxLayer == null)
    {
      num1 = 0;
    }
    else
    {
      double num2 = (double) changeMaxLayer.Value;
      num1 = 1;
    }
    if (num1 != 0)
    {
      buff.MaxStack = (int) modifier.m_ChangeMaxLayer.Value;
      buff.buffLayer = Mathf.Min(buff.buffLayer, buff.MaxStack);
    }
    SharedPBool blockAfterAddBuff = modifier.BlockAfterAddBuff;
    if ((blockAfterAddBuff != null ? (blockAfterAddBuff.Value ? 1 : 0) : 0) == 0)
      return;
    buff.AddStatus(BuffStatus.BlockAfterAddBuff);
  }
}
