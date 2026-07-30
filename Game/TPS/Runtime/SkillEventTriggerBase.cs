// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillEventTriggerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class SkillEventTriggerBase : EventTriggerBase
{
  public Dictionary<int, CondAndComp[]> m_SkillEventGroup;

  public SkillEventTriggerBase() => this.m_SkillEventGroup = new Dictionary<int, CondAndComp[]>();

  public static SkillEventTriggerBase Acquire() => DataHelper.GetSkillEventTrigger();

  public void Release() => DataHelper.ReleaseSkillEventTrigger(this);

  public override void OnSpawn() => base.OnSpawn();

  public override void OnDespawn() => this.ClearSkillEventGroup();

  public void OnDestroyEvent()
  {
    foreach (KeyValuePair<int, CondAndComp[]> keyValuePair in this.m_SkillEventGroup)
    {
      foreach (CondAndComp condAndComp in keyValuePair.Value)
        condAndComp?.OnExit();
    }
  }

  public override void OnDestroy()
  {
    this.m_SkillEventGroup = (Dictionary<int, CondAndComp[]>) null;
    base.OnDestroy();
  }

  private void ClearSkillEventGroup()
  {
    if (this.m_SkillEventGroup == null)
      return;
    foreach (KeyValuePair<int, CondAndComp[]> keyValuePair in this.m_SkillEventGroup)
    {
      if (keyValuePair.Value != null)
      {
        foreach (CondAndComp condAndComp in keyValuePair.Value)
        {
          if (condAndComp != null)
            CondAndComp.Release(condAndComp);
        }
      }
    }
    this.m_SkillEventGroup.Clear();
  }

  public override void RefreshCache() => this.m_SkillEventGroup.Clear();

  public void TriggerAllFrame(SkillUnitBase skillUnit)
  {
    foreach (int key in this.m_SkillEventGroup.Keys)
      this.TriggerSkillEventByFrameTagId(key, skillUnit);
  }

  public bool TriggerSkillEventByFrameTagId(int tagId, SkillUnitBase skillUnit)
  {
    CondAndComp[] self;
    if (this.m_SkillEventGroup == null || !this.m_SkillEventGroup.TryGetValue(tagId, out self))
      return this.ProgressSkillEvent(tagId, skillUnit);
    return self != null && self.Invoke((BaseUnit) skillUnit, ComponentType.SKill);
  }

  private bool ProgressSkillEvent(int tagId, SkillUnitBase skillUnit)
  {
    EventTriggerBase skillHelper = DataHelper.GetSkillHelper(skillUnit.ExcelID);
    CondAndComp[] condAndCompArray;
    if (skillHelper == null || !((SkillEventTriggerBase) skillHelper).m_SkillEventGroup.TryGetValue(tagId, out condAndCompArray) || condAndCompArray == null || condAndCompArray.Length == 0)
      return false;
    this.m_SkillEventGroup.Add(tagId, new CondAndComp[condAndCompArray.Length]);
    for (int index = 0; index < condAndCompArray.Length; ++index)
    {
      CondAndComp condAndComp1 = condAndCompArray[index];
      if (condAndComp1 != null)
      {
        CondAndComp condAndComp2 = condAndComp1.Copy();
        this.m_SkillEventGroup[tagId][index] = condAndComp2;
        condAndComp2.OnConditionAwake(skillUnit.UID, (BaseUnit) skillUnit);
        condAndComp2.InvokeOnEnter((BaseUnit) skillUnit, ComponentType.SKill);
      }
    }
    return true;
  }
}
