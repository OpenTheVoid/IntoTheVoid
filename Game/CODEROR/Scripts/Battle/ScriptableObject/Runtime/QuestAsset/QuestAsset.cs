// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset;

public class QuestAsset : SerializedScriptableObject
{
  public InnerQuestTags InnerQuestTags;
  public int id;
  public string Name;
  public List<QuestConditionAsset> StartConditions;
  public List<QuestConditionAsset> FinishCondition;
  public List<StepActionAsset> QuestActions;
  public List<int> DefaultShowLines;
  public int PlayTimes;
  public int Show;
  public int IsAutoRewarding;
  public List<StepActionAsset> InvalidEvent2;
  public List<int> Goto;
  public List<int> StepLines;
  public List<StepAsset> Steps;
  public static CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset selectingAsset;
  public static GlobalQuestTagAsset globalTags;
  private static CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset CopyFrom;
  private static CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset CopyQuestAsset;
  private static List<QuestTagAsset> CopyRelatedTags;

  public bool CondInvalidEvent()
  {
    QuestSht questSht = Singleton<ExcelDataLoader>.instance.Get<QuestSht>(this.id);
    bool flag;
    if (questSht != null)
    {
      switch (questSht.QuestType)
      {
        case QuestType.Daily:
        case QuestType.Weekly:
        case QuestType.Contract:
        case QuestType.ContractUltra:
        case QuestType.PreContract:
          flag = true;
          goto label_4;
      }
    }
    flag = false;
label_4:
    return flag;
  }

  public bool CondShowExtra()
  {
    QuestSht questSht = Singleton<ExcelDataLoader>.instance.Get<QuestSht>(this.id);
    bool flag;
    if (questSht != null)
    {
      switch (questSht.QuestType)
      {
        case QuestType.Main:
        case QuestType.Side:
        case QuestType.Guide:
        case QuestType.Daily:
        case QuestType.Weekly:
        case QuestType.BattlePass:
        case QuestType.Contract:
        case QuestType.Junction:
        case QuestType.SpecialSide:
        case QuestType.BPNormal:
        case QuestType.BPWeekly:
        case QuestType.BPChallenge:
        case QuestType.ContractUltra:
        case QuestType.PreContract:
          flag = true;
          goto label_4;
      }
    }
    flag = false;
label_4:
    return flag;
  }

  public bool CondShowGoto() => false;

  public static QuestSht GetSelectingAssetConf()
  {
    return (UnityEngine.Object) CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset == (UnityEngine.Object) null ? (QuestSht) null : Singleton<ExcelDataLoader>.instance.Get<QuestSht>(CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset.id);
  }

  public IEnumerable GetDropdownList()
  {
    ValueDropdownList<int> dropdownList = new ValueDropdownList<int>();
    ((List<ValueDropdownItem<int>>) dropdownList).Add(new ValueDropdownItem<int>("无", 0));
    foreach (StepAsset step in this.Steps)
      ((List<ValueDropdownItem<int>>) dropdownList).Add(new ValueDropdownItem<int>(step.Name, step.id));
    return (IEnumerable) dropdownList;
  }

  public void CustomAddStepAssetFunction()
  {
    this.Steps.Add(new StepAsset()
    {
      TriggerOnce = 1,
      StartCondition = new List<QuestConditionAsset>(),
      FinishCondition = new List<QuestConditionAsset>(),
      stepActions = new List<StepActionAsset>(),
      stepMonitors = new List<StepMonitorAsset>(),
      StartEvent = new List<StepActionAsset>(),
      AfterStartEvent = new List<StepActionAsset>(),
      EndEvent = new List<StepActionAsset>(),
      Goto = new List<int>(),
      ServerStartEvent = new List<StepActionAsset>(),
      ServerEndEvent = new List<StepActionAsset>()
    });
  }

  public static QuestTagAsset CreateNewLocalTag(string name)
  {
    QuestTagAsset newLocalTag = new QuestTagAsset();
    newLocalTag.Name = name;
    List<QuestTagAsset> tags = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset.InnerQuestTags.tags;
    if (CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset.InnerQuestTags.tags.Count >= 49)
      Debug.LogError((object) "tag数量超过上限，请联系zzr");
    List<int> source = new List<int>();
    for (int index = 0; index < tags.Count; ++index)
    {
      QuestTagAsset questTagAsset = tags[index];
      source.Add(questTagAsset.id);
    }
    int id = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset.id;
    int num1 = 0;
    int num2 = (id - 30000000) * 100;
    int num3 = num2;
    if (source.Count > 0)
      num3 = source.Max();
    if (num3 >= num2 && num3 < num2 + 49)
    {
      num1 = num3 + 1;
    }
    else
    {
      for (int index = num2; index < num2 + 49; ++index)
      {
        if (!source.Contains(index))
        {
          num1 = index;
          break;
        }
      }
    }
    newLocalTag.id = num1;
    newLocalTag.QuestTag = $"QuestTag_{num1}";
    newLocalTag.InnerFlag = 1;
    return newLocalTag;
  }

  public List<QuestTagAsset> RelatedInnerQuestTags() => this.InnerQuestTags.tags;

  public void GenInvalidEventsByLocalTag()
  {
    foreach (QuestTagAsset tag in this.InnerQuestTags.tags)
    {
      StepActionAsset stepActionAsset = new StepActionAsset();
      this.InvalidEvent2 = new List<StepActionAsset>();
      stepActionAsset.QuestTagID = tag.id;
      stepActionAsset.ActionTag = ActionTag.ClearTag;
      this.InvalidEvent2.Add(stepActionAsset);
    }
  }

  public string GetInnerTagName(int tagid)
  {
    foreach (QuestTagAsset tag in this.InnerQuestTags.tags)
    {
      if (tag.id == tagid)
        return tag.Name;
    }
    return "";
  }

  public void Copy()
  {
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyFrom = this;
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset = new CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset();
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyRelatedTags = this.RelatedInnerQuestTags();
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.QuestActions = new List<StepActionAsset>();
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.FinishCondition = new List<QuestConditionAsset>();
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.StartConditions = new List<QuestConditionAsset>();
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.Steps = new List<StepAsset>();
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.StepLines = new List<int>();
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.PlayTimes = this.PlayTimes;
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.Show = this.Show;
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.IsAutoRewarding = this.IsAutoRewarding;
    CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.InnerQuestTags = new InnerQuestTags()
    {
      tags = new List<QuestTagAsset>()
    };
    foreach (QuestTagAsset tag in this.InnerQuestTags.tags)
      CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.InnerQuestTags.tags.Add(tag);
    foreach (StepActionAsset questAction in this.QuestActions)
      CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.QuestActions.Add(questAction.Copy());
    foreach (QuestConditionAsset startCondition in this.StartConditions)
      CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.StartConditions.Add(startCondition.Copy());
    foreach (QuestConditionAsset questConditionAsset in this.FinishCondition)
      CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.FinishCondition.Add(questConditionAsset.Copy());
    foreach (StepAsset step in this.Steps)
      CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.Steps.Add(step.CopyFrom(CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset, true));
    foreach (int stepLine in this.StepLines)
      CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.StepLines.Add(stepLine);
  }

  public void Paste()
  {
    this.InnerQuestTags.tags = new List<QuestTagAsset>();
    foreach (QuestTagAsset copyRelatedTag in CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyRelatedTags)
      this.InnerQuestTags.tags.Add(CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CreateNewLocalTag(copyRelatedTag.Name));
    this.FinishCondition = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.FinishCondition.CreateDeepCopy<List<QuestConditionAsset>>();
    this.StartConditions = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.StartConditions.CreateDeepCopy<List<QuestConditionAsset>>();
    this.QuestActions = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.QuestActions.CreateDeepCopy<List<StepActionAsset>>();
    this.Steps = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.Steps.CreateDeepCopy<List<StepAsset>>();
    this.Show = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.Show;
    this.IsAutoRewarding = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.IsAutoRewarding;
    this.PlayTimes = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.PlayTimes;
    for (int index = 0; index < this.FinishCondition.Count; ++index)
    {
      QuestConditionAsset questConditionAsset1 = this.FinishCondition[index];
      string innertag = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyFrom.GetInnerTagName(questConditionAsset1.QuestTagID);
      if (innertag != "")
      {
        int id = this.InnerQuestTags.tags.Find((Predicate<QuestTagAsset>) (y => y.Name == innertag)).id;
        QuestConditionAsset questConditionAsset2 = questConditionAsset1 with
        {
          QuestTagID = id
        };
        this.FinishCondition[index] = questConditionAsset2;
      }
    }
    for (int index = 0; index < this.StartConditions.Count; ++index)
    {
      QuestConditionAsset startCondition = this.StartConditions[index];
      string innertag = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyFrom.GetInnerTagName(startCondition.QuestTagID);
      if (innertag != "")
      {
        int id = this.InnerQuestTags.tags.Find((Predicate<QuestTagAsset>) (y => y.Name == innertag)).id;
        QuestConditionAsset questConditionAsset = startCondition with
        {
          QuestTagID = id
        };
        this.StartConditions[index] = questConditionAsset;
      }
    }
    for (int index = 0; index < this.QuestActions.Count; ++index)
    {
      StepActionAsset questAction = this.QuestActions[index];
      string innertag = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyFrom.GetInnerTagName(questAction.QuestTagID);
      if (innertag != "")
      {
        int id = this.InnerQuestTags.tags.Find((Predicate<QuestTagAsset>) (y => y.Name == innertag)).id;
        StepActionAsset stepActionAsset = questAction with
        {
          QuestTagID = id
        };
        this.QuestActions[index] = stepActionAsset;
      }
    }
    for (int index = 0; index < this.Steps.Count; ++index)
    {
      StepAsset step = this.Steps[index];
      step.CopyFrom(CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyFrom, true);
      StepAsset stepAsset = step.PasteTo(this);
      this.Steps[index] = stepAsset;
    }
    this.StepLines = new List<int>();
    foreach (int stepLine in CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CopyQuestAsset.StepLines)
      this.StepLines.Add(stepLine);
  }
}
