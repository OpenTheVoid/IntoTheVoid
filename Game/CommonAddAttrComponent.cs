// Decompiled with JetBrains decompiler
// Type: CommonAddAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Guirao.UltimateTextDamage;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
public class CommonAddAttrComponent : CommonComponentBase
{
  public SharedPBeUnit BeUnit;
  public SharedPBeUnitList BeUnitList;
  public AttributeType AttributeType;
  public SharedPBool HideRecover;
  public SharedPBool SkillEnergyCostshijian;
  public SharedPFloat Reply;
  public SharedPFloat Rate;

  public override void EditorInit()
  {
    this.Reply = SharedPFloat.Acquire();
    this.Rate = SharedPFloat.Acquire();
    this.BeUnit = SharedPBeUnit.Acquire();
    this.BeUnitList = SharedPBeUnitList.Acquire();
    this.HideRecover = SharedPBool.Acquire();
    this.SkillEnergyCostshijian = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Reply?.SafeSetReferenceID(uid);
    this.Rate?.SafeSetReferenceID(uid);
    this.BeUnit?.SafeSetReferenceID(uid);
    this.BeUnitList?.SafeSetReferenceID(uid);
    this.HideRecover?.SafeSetReferenceID(uid);
    this.SkillEnergyCostshijian?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonAddAttrComponent addAttrComponent = ReferencePool.Acquire<CommonAddAttrComponent>();
    addAttrComponent.Reply = this.Reply?.Copy();
    addAttrComponent.Rate = this.Rate?.Copy();
    addAttrComponent.BeUnit = this.BeUnit?.Copy();
    addAttrComponent.BeUnitList = this.BeUnitList?.Copy();
    addAttrComponent.AttributeType = this.AttributeType;
    addAttrComponent.HideRecover = this.HideRecover?.Copy();
    addAttrComponent.SkillEnergyCostshijian = this.SkillEnergyCostshijian?.Copy();
    return (IComponent) addAttrComponent;
  }

  public override void Clear()
  {
    SharedPFloat reply = this.Reply;
    if (reply != null)
      ((IReference) reply).Release();
    SharedPFloat rate = this.Rate;
    if (rate != null)
      ((IReference) rate).Release();
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPBeUnitList beUnitList = this.BeUnitList;
    if (beUnitList != null)
      ((IReference) beUnitList).Release();
    SharedPBool hideRecover = this.HideRecover;
    if (hideRecover != null)
      ((IReference) hideRecover).Release();
    SharedPBool energyCostshijian = this.SkillEnergyCostshijian;
    if (energyCostshijian == null)
      return;
    ((IReference) energyCostshijian).Release();
  }

  public override bool OnEnter()
  {
    TPS.RunTime.BeUnit beUnit = this.BeUnit?.GetValue() ?? this.Owner;
    SharedPBool energyCostshijian = this.SkillEnergyCostshijian;
    bool flag = energyCostshijian != null && energyCostshijian.GetValue();
    SharedPFloat reply = this.Reply;
    float num = reply != null ? reply.Value : 0.0f;
    if (beUnit == null)
    {
      LogManager.LogError("@策划 【通用回复角色属性组件】BeUnit目标null,请查看配置!");
      return false;
    }
    if (this.BeUnitList == null || this.BeUnitList.Value == null)
    {
      try
      {
        if ((double) num != 0.0)
        {
          this.AddAttr(beUnit, this.AttributeType, num);
          if (flag)
          {
            if ((double) num < 0.0)
              this.SendOnSkillEnergyCost(beUnit, -num);
          }
        }
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[通用回复角色属性组件] {this.OwnerExcelID}" + ex.ToString());
      }
      if (this.Rate != null)
      {
        AttributeType relatedMaxAttr = BeUnitAttrExFunc.GetRelatedMaxAttr((int) this.AttributeType);
        if (relatedMaxAttr != AttributeType.Null)
        {
          float attrValue = beUnit.GetAttrValue(relatedMaxAttr, AttributeStateType.Final, false);
          this.AddAttr(beUnit, this.AttributeType, attrValue * this.Rate.GetValue());
        }
        else
          LogManager.LogError($"@策划 {this.Self.ExcelID}【通用回复角色属性组件】 {this.AttributeType}没有对应的max属性");
      }
    }
    else
    {
      AttributeType relatedMaxAttr = BeUnitAttrExFunc.GetRelatedMaxAttr((int) this.AttributeType);
      foreach (TPS.RunTime.BeUnit buffTarget in this.GetBuffTargets())
      {
        if (buffTarget != null)
        {
          if ((double) num != 0.0)
          {
            this.AddAttr(buffTarget, this.AttributeType, num);
            if (flag && (double) num < 0.0)
              this.SendOnSkillEnergyCost(buffTarget, -num);
          }
          if (this.Rate != null)
          {
            if (relatedMaxAttr != AttributeType.Null)
            {
              float attrValue = buffTarget.GetAttrValue(relatedMaxAttr, AttributeStateType.Final, false);
              this.AddAttr(buffTarget, this.AttributeType, attrValue * this.Rate.GetValue());
            }
            else
              LogManager.LogError($"@策划 {this.Self.ExcelID}【通用回复角色属性组件】 {this.AttributeType}没有对应的max属性");
          }
        }
      }
    }
    return true;
  }

  private IEnumerable<TPS.RunTime.BeUnit> GetBuffTargets()
  {
    if (this.BeUnitList?.Value != null)
    {
      foreach (TPS.RunTime.BeUnit buffTarget in this.BeUnitList.Value)
        yield return buffTarget;
    }
  }

  public override bool OnExit() => true;

  private void AddAttr(TPS.RunTime.BeUnit beUnit, AttributeType attributeType, float value)
  {
    beUnit.AddAttrValue(this.AttributeType, value);
    if (attributeType != AttributeType.CurHp)
      return;
    this.Recover(beUnit, value);
    this.TrySyncToMultiplayerServer(beUnit, attributeType, value);
  }

  private void TrySyncToMultiplayerServer(TPS.RunTime.BeUnit target, AttributeType attributeType, float value)
  {
    if (attributeType != AttributeType.CurHp || !Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || this.Caster == null || !this.Caster.IsLocalPlayer())
      return;
    int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId(target);
    if (networkedId <= 0)
      return;
    RoomManagerDemo.DelaySendDamage(networkedId, (int) -(double) value);
  }

  private void Recover(TPS.RunTime.BeUnit beUnit, float value)
  {
    SharedPBool hideRecover = this.HideRecover;
    if ((hideRecover != null ? (hideRecover.GetValue() ? 1 : 0) : 0) != 0 || (double) value < 1.0)
      return;
    BeObject beObject = beUnit?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null || (UnityEngine.Object) beObject.HurtBox == (UnityEngine.Object) null)
      return;
    UltimateTextDamageManager.ShowOnce(beObject.GetPointGameObject(TPSData.PointType.head).transform.position + new Vector3(0.0f, 0.5f, 0.0f), value, "#87FF86", "recover");
  }

  private void SendOnSkillEnergyCost(TPS.RunTime.BeUnit beUnit, float costvalue)
  {
    switch (this.Type)
    {
      case ComponentType.Entity:
        SkillUnitBase skillUnit1;
        Singleton<ContextManager>.instance.TryGetSkillData((EntityUnit) this.Self, out skillUnit1);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase, float>((object) beUnit, "OnSkillEnergyCost", skillUnit1, costvalue);
        break;
      case ComponentType.SKill:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase, float>((object) beUnit, "OnSkillEnergyCost", Singleton<SkillManager>.GetInstance().GetUnit(this.UID), costvalue);
        break;
      case ComponentType.Buff:
        SkillUnitBase skillUnit2;
        Singleton<ContextManager>.instance.BuffTryGetSkillData((BuffUnit) this.Self, out skillUnit2);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase, float>((object) beUnit, "OnSkillEnergyCost", skillUnit2, costvalue);
        break;
    }
  }
}
