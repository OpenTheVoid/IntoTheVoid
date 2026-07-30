// Decompiled with JetBrains decompiler
// Type: ActiveSkillButtonComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
public class ActiveSkillButtonComponent : BuffComponentBase
{
  public ActiveSkillButtonComponent.SkillBtnActiveModifier[] m_SkillBtnActiveModifiers;
  private Dictionary<ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn, SkillIndex> _mapper = new Dictionary<ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn, SkillIndex>()
  {
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_A1,
      SkillIndex.Skill_A1
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_A4,
      SkillIndex.Skill_A4
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_A5,
      SkillIndex.Skill_A5
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_AC,
      SkillIndex.Skill_AC
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_R,
      SkillIndex.Skill_R
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_T2,
      SkillIndex.Temp2
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_QTE1,
      SkillIndex.Skill_Team_QTE1
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_QTE2,
      SkillIndex.Skill_Team_QTE2
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_Replace1,
      SkillIndex.Skill_R1
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_Replace2,
      SkillIndex.Skill_R2
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_Replace3,
      SkillIndex.Skill_R3
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_Support1,
      SkillIndex.Skill_T1
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_Support2,
      SkillIndex.Skill_T2
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_Support3,
      SkillIndex.Skill_T3
    },
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Skill_ExitTransform,
      SkillIndex.Skill_ExitTransform
    }
  };

  public override void OnAwake(int uid)
  {
    ActiveSkillButtonComponent.SkillBtnActiveModifier[] btnActiveModifiers = this.m_SkillBtnActiveModifiers;
    if (btnActiveModifiers == null)
      return;
    btnActiveModifiers.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ActiveSkillButtonComponent skillButtonComponent = ReferencePool.Acquire<ActiveSkillButtonComponent>();
    ActiveSkillButtonComponent.SkillBtnActiveModifier[] btnActiveModifiers = this.m_SkillBtnActiveModifiers;
    skillButtonComponent.m_SkillBtnActiveModifiers = btnActiveModifiers != null ? btnActiveModifiers.Copy() : (ActiveSkillButtonComponent.SkillBtnActiveModifier[]) null;
    return (IComponent) skillButtonComponent;
  }

  public override void Clear()
  {
    ActiveSkillButtonComponent.SkillBtnActiveModifier[] btnActiveModifiers = this.m_SkillBtnActiveModifiers;
    if (btnActiveModifiers == null)
      return;
    btnActiveModifiers.Release();
  }

  public override bool OnEnter()
  {
    foreach (ActiveSkillButtonComponent.SkillBtnActiveModifier btnActiveModifier in this.m_SkillBtnActiveModifiers)
    {
      ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn btnType = btnActiveModifier.m_BtnType;
      if (btnActiveModifier.m_BtnType == ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn.Null && btnActiveModifier.m_CharacterID > 0 && Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(btnActiveModifier.m_CharacterID) == null)
      {
        LogManager.BCLogError((BuffComponentBase) this, $"找不到对应角色: {btnActiveModifier.m_CharacterID}");
      }
      else
      {
        SkillIndex skillIndex = this.SkillBtnMapper(btnType);
        int skillIdIndexByIndex = Singleton<SkillManager>.GetInstance().GetSkillIDIndexByIndex(skillIndex);
        BeUnit beUnit = skillIndex == SkillIndex.Skill_T1 || skillIndex == SkillIndex.Skill_T2 || skillIndex == SkillIndex.Skill_T3 || skillIndex == SkillIndex.Skill_R1 || skillIndex == SkillIndex.Skill_R2 || skillIndex == SkillIndex.Skill_R3 || skillIndex == SkillIndex.Skill_Team_QTE1 || skillIndex == SkillIndex.Skill_Team_QTE2 ? (BeUnit) Singleton<TeamManager>.instance.TeamUnit : this.m_BuffTarget;
        switch (btnActiveModifier.m_Behavior)
        {
          case ActiveSkillButtonComponent.SkillBtnActiveModifier.SetActiveBehavior.激活:
            Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, bool>("UISetButtonActive", beUnit, skillIdIndexByIndex, true);
            continue;
          case ActiveSkillButtonComponent.SkillBtnActiveModifier.SetActiveBehavior.隐藏:
            Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, bool>("UISetButtonActive", beUnit, skillIdIndexByIndex, false);
            continue;
          case ActiveSkillButtonComponent.SkillBtnActiveModifier.SetActiveBehavior.反转激活状态:
            Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int>("UIReverseButtonActive", beUnit, skillIdIndexByIndex);
            continue;
          default:
            continue;
        }
      }
    }
    return base.OnEnter();
  }

  private SkillIndex SkillBtnMapper(
    ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn btn)
  {
    SkillIndex skillIndex;
    if (this._mapper.TryGetValue(btn, out skillIndex))
      return skillIndex;
    if (this.TryGetOriginalSkill() == null)
      return SkillIndex.Null;
    LogManager.BCLogError((BuffComponentBase) this, $"获取技能按键失败: {btn}");
    return SkillIndex.Null;
  }

  public class SkillBtnActiveModifier
  {
    public int m_CharacterID;
    public ActiveSkillButtonComponent.SkillBtnActiveModifier.ActiveSkillBtn m_BtnType;
    public ActiveSkillButtonComponent.SkillBtnActiveModifier.SetActiveBehavior m_Behavior;

    public void SafeSetReferenceID(int uid)
    {
    }

    public void Release()
    {
    }

    public ActiveSkillButtonComponent.SkillBtnActiveModifier Copy()
    {
      return new ActiveSkillButtonComponent.SkillBtnActiveModifier()
      {
        m_BtnType = this.m_BtnType,
        m_Behavior = this.m_Behavior
      };
    }

    public enum ActiveSkillBtn
    {
      Null,
      Skill_R,
      Skill_A1,
      Skill_A5,
      Skill_A4,
      Skill_T1,
      Skill_T2,
      Skill_QTE1,
      Skill_QTE2,
      Skill_Replace1,
      Skill_Replace2,
      Skill_Support1,
      Skill_Support2,
      Skill_OriginalT,
      Skill_OriginalT_QTE,
      Skill_A2,
      Skill_AC,
      Skill_Support3,
      Skill_Replace3,
      Skill_ExitTransform,
      MAXVALUE,
    }

    public enum SetActiveBehavior : byte
    {
      激活,
      隐藏,
      反转激活状态,
    }
  }
}
