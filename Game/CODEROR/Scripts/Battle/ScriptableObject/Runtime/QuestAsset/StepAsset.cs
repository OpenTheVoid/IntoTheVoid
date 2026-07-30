// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.StepAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset;

[Serializable]
public struct StepAsset : IExcelSerializableData
{
  public string Name;
  public int id;
  public List<QuestConditionAsset> StartCondition;
  public List<QuestConditionAsset> FinishCondition;
  public List<StepActionAsset> stepActions;
  public List<StepMonitorAsset> stepMonitors;
  public List<StepActionAsset> StartEvent;
  public List<StepActionAsset> AfterStartEvent;
  public List<StepActionAsset> EndEvent;
  public List<int> Goto;
  public int Show;
  public ProgressType ProgressType;
  public string ShowName;
  public string Describe;
  public string TutorialCondition;
  public int TriggerOnce;
  public int _ShowNameID;
  public int _DescribeID;
  public ItemInteractive goWindow;
  public int linkNodeId;
  public int linkLevelID;
  public int linkEventId;
  public int linkUnitID;
  public int NeedServer;
  public List<StepActionAsset> ServerStartEvent;
  public List<StepActionAsset> ServerEndEvent;
  public static StepAsset ErrNotFindStepAsset = new StepAsset()
  {
    id = 9999999,
    stepActions = new List<StepActionAsset>(),
    stepMonitors = new List<StepMonitorAsset>(),
    FinishCondition = new List<QuestConditionAsset>(),
    StartCondition = new List<QuestConditionAsset>(),
    Goto = new List<int>(),
    StartEvent = new List<StepActionAsset>(),
    AfterStartEvent = new List<StepActionAsset>(),
    EndEvent = new List<StepActionAsset>(),
    ServerStartEvent = new List<StepActionAsset>(),
    ServerEndEvent = new List<StepActionAsset>()
  };
  private static StepAsset CopyStepAsset;
  private static List<QuestTagAsset> CopyRelatedTags;

  private string FoldGroupName => ">>>>>>>>>>>>------------->>>>>>>>>>>>   " + this.Name;

  public StepAsset CopyFrom(CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset parentQuestAsset, bool copyGotoData)
  {
    StepAsset.CopyStepAsset = new StepAsset();
    StepAsset.CopyRelatedTags = this.RelatedInnerQuestTags(parentQuestAsset);
    StepAsset.CopyStepAsset.Name = this.Name;
    StepAsset.CopyStepAsset.id = this.id;
    StepAsset.CopyStepAsset.stepActions = new List<StepActionAsset>();
    StepAsset.CopyStepAsset.stepMonitors = new List<StepMonitorAsset>();
    StepAsset.CopyStepAsset.FinishCondition = new List<QuestConditionAsset>();
    StepAsset.CopyStepAsset.StartCondition = new List<QuestConditionAsset>();
    StepAsset.CopyStepAsset.Goto = new List<int>();
    StepAsset.CopyStepAsset.StartEvent = new List<StepActionAsset>();
    StepAsset.CopyStepAsset.AfterStartEvent = new List<StepActionAsset>();
    StepAsset.CopyStepAsset.EndEvent = new List<StepActionAsset>();
    StepAsset.CopyStepAsset.Show = this.Show;
    StepAsset.CopyStepAsset.ProgressType = this.ProgressType;
    StepAsset.CopyStepAsset.ShowName = this.ShowName;
    StepAsset.CopyStepAsset.Describe = this.Describe;
    StepAsset.CopyStepAsset.TutorialCondition = this.TutorialCondition;
    StepAsset.CopyStepAsset.TriggerOnce = this.TriggerOnce;
    StepAsset.CopyStepAsset._ShowNameID = this._ShowNameID;
    StepAsset.CopyStepAsset._DescribeID = this._DescribeID;
    StepAsset.CopyStepAsset.linkUnitID = this.linkUnitID;
    StepAsset.CopyStepAsset.NeedServer = this.NeedServer;
    StepAsset.CopyStepAsset.ServerStartEvent = new List<StepActionAsset>();
    StepAsset.CopyStepAsset.ServerEndEvent = new List<StepActionAsset>();
    foreach (StepActionAsset stepAction in this.stepActions)
      StepAsset.CopyStepAsset.stepActions.Add(stepAction.Copy());
    foreach (StepMonitorAsset stepMonitor in this.stepMonitors)
      StepAsset.CopyStepAsset.stepMonitors.Add(stepMonitor.Copy());
    foreach (QuestConditionAsset questConditionAsset in this.StartCondition)
      StepAsset.CopyStepAsset.StartCondition.Add(questConditionAsset.Copy());
    foreach (QuestConditionAsset questConditionAsset in this.FinishCondition)
      StepAsset.CopyStepAsset.FinishCondition.Add(questConditionAsset.Copy());
    foreach (StepActionAsset stepActionAsset in this.StartEvent)
      StepAsset.CopyStepAsset.StartEvent.Add(stepActionAsset.Copy());
    foreach (StepActionAsset stepActionAsset in this.AfterStartEvent)
      StepAsset.CopyStepAsset.AfterStartEvent.Add(stepActionAsset.Copy());
    foreach (StepActionAsset stepActionAsset in this.EndEvent)
      StepAsset.CopyStepAsset.EndEvent.Add(stepActionAsset.Copy());
    foreach (StepActionAsset stepActionAsset in this.ServerStartEvent)
      StepAsset.CopyStepAsset.ServerStartEvent.Add(stepActionAsset.Copy());
    foreach (StepActionAsset stepActionAsset in this.ServerEndEvent)
      StepAsset.CopyStepAsset.ServerEndEvent.Add(stepActionAsset.Copy());
    if (copyGotoData)
      StepAsset.CopyStepAsset.Goto.AddRange((IEnumerable<int>) this.Goto);
    return StepAsset.CopyStepAsset;
  }

  public StepAsset Copy() => this.CopyFrom(CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset, false);

  public StepAsset PasteTo(CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset quest)
  {
    this = StepAsset.CopyStepAsset;
    foreach (QuestTagAsset copyRelatedTag in StepAsset.CopyRelatedTags)
    {
      QuestTagAsset x = copyRelatedTag;
      QuestTagAsset questTagAsset = x;
      if (!quest.InnerQuestTags.tags.Exists((Predicate<QuestTagAsset>) (t => t.Name == x.Name)))
      {
        if (x.InnerFlag == 1)
        {
          questTagAsset = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.CreateNewLocalTag(x.Name);
          quest.InnerQuestTags.tags.Add(questTagAsset);
        }
      }
      else
        questTagAsset = quest.InnerQuestTags.tags.First<QuestTagAsset>((Func<QuestTagAsset, bool>) (t => t.Name == x.Name));
      for (int index = 0; index < this.StartCondition.Count; ++index)
      {
        if (this.StartCondition[index].QuestTagID == x.id)
        {
          QuestConditionAsset questConditionAsset = this.StartCondition[index] with
          {
            QuestTagID = questTagAsset.id
          };
          this.StartCondition[index] = questConditionAsset;
        }
      }
      for (int index = 0; index < this.FinishCondition.Count; ++index)
      {
        if (this.FinishCondition[index].QuestTagID == x.id)
        {
          QuestConditionAsset questConditionAsset = this.FinishCondition[index] with
          {
            QuestTagID = questTagAsset.id
          };
          this.FinishCondition[index] = questConditionAsset;
        }
      }
      for (int index = 0; index < this.stepActions.Count; ++index)
      {
        if (this.stepActions[index].QuestTagID == x.id)
        {
          StepActionAsset stepAction = this.stepActions[index] with
          {
            QuestTagID = questTagAsset.id
          };
          this.stepActions[index] = stepAction;
        }
      }
      for (int index = 0; index < this.StartEvent.Count; ++index)
      {
        if (this.StartEvent[index].QuestTagID == x.id)
        {
          StepActionAsset stepActionAsset = this.StartEvent[index] with
          {
            QuestTagID = questTagAsset.id
          };
          this.StartEvent[index] = stepActionAsset;
        }
      }
      for (int index = 0; index < this.AfterStartEvent.Count; ++index)
      {
        if (this.AfterStartEvent[index].QuestTagID == x.id)
        {
          StepActionAsset stepActionAsset = this.AfterStartEvent[index] with
          {
            QuestTagID = questTagAsset.id
          };
          this.AfterStartEvent[index] = stepActionAsset;
        }
      }
      for (int index = 0; index < this.EndEvent.Count; ++index)
      {
        if (this.EndEvent[index].QuestTagID == x.id)
        {
          StepActionAsset stepActionAsset = this.EndEvent[index] with
          {
            QuestTagID = questTagAsset.id
          };
          this.EndEvent[index] = stepActionAsset;
        }
      }
      for (int index = 0; index < this.ServerStartEvent.Count; ++index)
      {
        if (this.ServerStartEvent[index].QuestTagID == x.id)
        {
          StepActionAsset stepActionAsset = this.ServerStartEvent[index] with
          {
            QuestTagID = questTagAsset.id
          };
          this.ServerStartEvent[index] = stepActionAsset;
        }
      }
      for (int index = 0; index < this.ServerEndEvent.Count; ++index)
      {
        if (this.ServerEndEvent[index].QuestTagID == x.id)
        {
          StepActionAsset stepActionAsset = this.ServerEndEvent[index] with
          {
            QuestTagID = questTagAsset.id
          };
          this.ServerEndEvent[index] = stepActionAsset;
        }
      }
    }
    return this;
  }

  private void Paste() => this.PasteTo(CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset);

  public List<QuestTagAsset> RelatedInnerQuestTags(CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset parentQuestAsset)
  {
    Dictionary<int, QuestTagAsset> dictionary = new Dictionary<int, QuestTagAsset>();
    foreach (QuestConditionAsset questConditionAsset in this.StartCondition)
    {
      QuestConditionAsset x = questConditionAsset;
      foreach (QuestTagAsset questTagAsset in parentQuestAsset.InnerQuestTags.tags.Where<QuestTagAsset>((Func<QuestTagAsset, bool>) (t => t.id == x.QuestTagID)))
        dictionary.TryAdd(questTagAsset.id, questTagAsset);
    }
    foreach (QuestConditionAsset questConditionAsset in this.FinishCondition)
    {
      QuestConditionAsset x = questConditionAsset;
      foreach (QuestTagAsset questTagAsset in parentQuestAsset.InnerQuestTags.tags.Where<QuestTagAsset>((Func<QuestTagAsset, bool>) (t => t.id == x.QuestTagID)))
        dictionary.TryAdd(questTagAsset.id, questTagAsset);
    }
    foreach (StepActionAsset stepAction in this.stepActions)
    {
      StepActionAsset x = stepAction;
      foreach (QuestTagAsset questTagAsset in parentQuestAsset.InnerQuestTags.tags.Where<QuestTagAsset>((Func<QuestTagAsset, bool>) (t => t.id == x.QuestTagID)))
        dictionary.TryAdd(questTagAsset.id, questTagAsset);
    }
    foreach (StepActionAsset stepActionAsset in this.StartEvent)
    {
      StepActionAsset x = stepActionAsset;
      foreach (QuestTagAsset questTagAsset in parentQuestAsset.InnerQuestTags.tags.Where<QuestTagAsset>((Func<QuestTagAsset, bool>) (t => t.id == x.QuestTagID)))
        dictionary.TryAdd(questTagAsset.id, questTagAsset);
    }
    foreach (StepActionAsset stepActionAsset in this.AfterStartEvent)
    {
      StepActionAsset x = stepActionAsset;
      foreach (QuestTagAsset questTagAsset in parentQuestAsset.InnerQuestTags.tags.Where<QuestTagAsset>((Func<QuestTagAsset, bool>) (t => t.id == x.QuestTagID)))
        dictionary.TryAdd(questTagAsset.id, questTagAsset);
    }
    foreach (StepActionAsset stepActionAsset in this.EndEvent)
    {
      StepActionAsset x = stepActionAsset;
      foreach (QuestTagAsset questTagAsset in parentQuestAsset.InnerQuestTags.tags.Where<QuestTagAsset>((Func<QuestTagAsset, bool>) (t => t.id == x.QuestTagID)))
        dictionary.TryAdd(questTagAsset.id, questTagAsset);
    }
    foreach (StepActionAsset stepActionAsset in this.ServerStartEvent)
    {
      StepActionAsset x = stepActionAsset;
      foreach (QuestTagAsset questTagAsset in parentQuestAsset.InnerQuestTags.tags.Where<QuestTagAsset>((Func<QuestTagAsset, bool>) (t => t.id == x.QuestTagID)))
        dictionary.TryAdd(questTagAsset.id, questTagAsset);
    }
    foreach (StepActionAsset stepActionAsset in this.ServerEndEvent)
    {
      StepActionAsset x = stepActionAsset;
      foreach (QuestTagAsset questTagAsset in parentQuestAsset.InnerQuestTags.tags.Where<QuestTagAsset>((Func<QuestTagAsset, bool>) (t => t.id == x.QuestTagID)))
        dictionary.TryAdd(questTagAsset.id, questTagAsset);
    }
    return dictionary.Values.ToList<QuestTagAsset>();
  }

  public static StepAsset FromExcel(int id)
  {
    StepAsset stepAsset = new StepAsset();
    StepSht stepSht = Singleton<ExcelDataLoader>.GetInstance().Get<StepSht>(id);
    if (stepSht == null)
    {
      Debug.LogError((object) $"找不到step表 {id}");
      return StepAsset.ErrNotFindStepAsset;
    }
    stepAsset.id = id;
    stepAsset._ShowNameID = (int) stepSht.GetType().GetField("_ShowName", BindingFlags.Instance | BindingFlags.NonPublic).GetValue((object) stepSht);
    stepAsset._DescribeID = (int) stepSht.GetType().GetField("_Describe", BindingFlags.Instance | BindingFlags.NonPublic).GetValue((object) stepSht);
    stepAsset.StartEvent = new List<StepActionAsset>();
    stepAsset.AfterStartEvent = new List<StepActionAsset>();
    stepAsset.EndEvent = new List<StepActionAsset>();
    if (stepSht.StartEvent != null)
    {
      foreach (int id1 in stepSht.StartEvent)
      {
        if (id1 != 0)
          stepAsset.StartEvent.Add(StepActionAsset.FromExcel(id1));
      }
    }
    if (stepSht.AfterStartEvent != null)
    {
      foreach (int id2 in stepSht.AfterStartEvent)
      {
        if (id2 != 0)
          stepAsset.AfterStartEvent.Add(StepActionAsset.FromExcel(id2));
      }
    }
    if (stepSht.EndEvent != null)
    {
      foreach (int id3 in stepSht.EndEvent)
      {
        if (id3 != 0)
          stepAsset.EndEvent.Add(StepActionAsset.FromExcel(id3));
      }
    }
    stepAsset.Goto = new List<int>();
    if (stepSht.Goto != null)
    {
      foreach (int num in stepSht.Goto)
        stepAsset.Goto.Add(num);
    }
    stepAsset.Show = stepSht.Show;
    stepAsset.ProgressType = stepSht.ProgressType;
    stepAsset.ShowName = stepSht.ShowName;
    stepAsset.Describe = stepSht.Describe;
    stepAsset.TutorialCondition = stepSht.TutorialCondition;
    stepAsset.TriggerOnce = stepSht.TriggerOnce;
    stepAsset.Name = stepSht.Name;
    stepAsset.StartCondition = new List<QuestConditionAsset>();
    if (stepSht.StartCondition != 0)
      stepAsset.StartCondition.Add(QuestConditionAsset.FromExcel(stepSht.StartCondition));
    stepAsset.FinishCondition = new List<QuestConditionAsset>();
    if (stepSht.FinishCondition != 0)
      stepAsset.FinishCondition.Add(QuestConditionAsset.FromExcel(stepSht.FinishCondition));
    stepAsset.stepActions = new List<StepActionAsset>();
    foreach (int id4 in stepSht.StepAction)
    {
      if (id4 != 0)
        stepAsset.stepActions.Add(StepActionAsset.FromExcel(id4));
    }
    stepAsset.stepMonitors = new List<StepMonitorAsset>();
    foreach (int id5 in stepSht.StepMonitor)
    {
      if (id5 != 0)
        stepAsset.stepMonitors.Add(StepMonitorAsset.FromExcel(id5));
    }
    stepAsset.ServerStartEvent = new List<StepActionAsset>();
    if (stepSht.ServerStartEvent != null)
    {
      foreach (int id6 in stepSht.ServerStartEvent)
      {
        if (id6 != 0)
          stepAsset.ServerStartEvent.Add(StepActionAsset.FromExcel(id6));
      }
    }
    stepAsset.ServerEndEvent = new List<StepActionAsset>();
    if (stepSht.ServerEndEvent != null)
    {
      foreach (int id7 in stepSht.ServerEndEvent)
      {
        if (id7 != 0)
          stepAsset.ServerEndEvent.Add(StepActionAsset.FromExcel(id7));
      }
    }
    return stepAsset;
  }

  public List<QuestTagAsset> GetQuestTag()
  {
    List<QuestTagAsset> questTag = new List<QuestTagAsset>();
    List<QuestConditionAsset> startCondition = this.StartCondition;
    QuestConditionAsset questConditionAsset;
    // ISSUE: explicit non-virtual call
    if ((startCondition != null ? ((startCondition.Count) == 1 ? 1 : 0) : 0) != 0)
    {
      List<QuestTagAsset> questTagAssetList = questTag;
      questConditionAsset = this.StartCondition[0];
      List<QuestTagAsset> questTagFromExcel = questConditionAsset.GetQuestTagFromExcel();
      questTagAssetList.AddRange((IEnumerable<QuestTagAsset>) questTagFromExcel);
    }
    List<QuestConditionAsset> finishCondition = this.FinishCondition;
    // ISSUE: explicit non-virtual call
    if ((finishCondition != null ? ((finishCondition.Count) == 1 ? 1 : 0) : 0) != 0)
    {
      List<QuestTagAsset> questTagAssetList = questTag;
      questConditionAsset = this.FinishCondition[0];
      List<QuestTagAsset> questTagFromExcel = questConditionAsset.GetQuestTagFromExcel();
      questTagAssetList.AddRange((IEnumerable<QuestTagAsset>) questTagFromExcel);
    }
    foreach (StepActionAsset stepAction in this.stepActions)
    {
      if (stepAction.QuestTagID != 0)
        questTag.Add(QuestTagAsset.FromExcelId(stepAction.QuestTagID));
    }
    return questTag;
  }

  public bool CondShowGoWindow()
  {
    QuestSht selectingAssetConf = CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.GetSelectingAssetConf();
    return selectingAssetConf != null && (selectingAssetConf == null ? 0 : (selectingAssetConf.QuestType == QuestType.Level ? 1 : 0)) == 0;
  }

  public static IEnumerable GetDropdownList()
  {
    ValueDropdownList<int> dropdownList = new ValueDropdownList<int>();
    ((List<ValueDropdownItem<int>>) dropdownList).Add(new ValueDropdownItem<int>("无", 0));
    if ((UnityEngine.Object) CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset != (UnityEngine.Object) null)
    {
      foreach (StepAsset step in CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset.Steps)
        ((List<ValueDropdownItem<int>>) dropdownList).Add(new ValueDropdownItem<int>(step.Name, step.id));
    }
    return (IEnumerable) dropdownList;
  }

  private bool IsEmptyArr(int[] a)
  {
    if (a == null)
      return true;
    return a.Length == 1 && a[0] == 0;
  }

  private string tostring(int[] a)
  {
    return !this.IsEmptyArr(a) ? string.Join<int>(",", (IEnumerable<int>) a) : "";
  }

  public List<(string, object)> ToRow()
  {
    List<int> list = this.Goto.Where<int>((Func<int, bool>) (x => x != 0)).ToList<int>();
    return new List<(string, object)>()
    {
      ("ID", (object) this.id.ToString()),
      ("Name", (object) this.Name),
      ("StartCondition", (object) string.Join<int>(",", this.StartCondition.Select<QuestConditionAsset, int>((Func<QuestConditionAsset, int>) (x => x.id)))),
      ("FinishCondition", (object) string.Join<int>(",", this.FinishCondition.Select<QuestConditionAsset, int>((Func<QuestConditionAsset, int>) (x => x.id)))),
      ("StepAction", (object) string.Join<int>(",", this.stepActions.Select<StepActionAsset, int>((Func<StepActionAsset, int>) (x => x.id)))),
      ("StepMonitor", (object) string.Join<int>(",", this.stepMonitors.Select<StepMonitorAsset, int>((Func<StepMonitorAsset, int>) (x => x.id)))),
      ("StartEvent", (object) string.Join<int>(",", this.StartEvent.Select<StepActionAsset, int>((Func<StepActionAsset, int>) (x => x.id)))),
      ("AfterStartEvent", (object) string.Join<int>(",", this.AfterStartEvent.Select<StepActionAsset, int>((Func<StepActionAsset, int>) (x => x.id)))),
      ("EndEvent", (object) string.Join<int>(",", this.EndEvent.Select<StepActionAsset, int>((Func<StepActionAsset, int>) (x => x.id)))),
      ("Goto", (object) string.Join<int>(",", (IEnumerable<int>) list)),
      ("Show", (object) this.Show),
      ("ProgressType", (object) this.ProgressType),
      ("ShowName", (object) this._ShowNameID),
      ("Describe", (object) this._DescribeID),
      ("TutorialCondition", (object) this.TutorialCondition),
      ("TriggerOnce", this.TriggerOnce == 0 ? (object) "" : (object) this.TriggerOnce.ToString()),
      ("GoWindow", this.goWindow == ItemInteractive.Null ? (object) "" : (object) this.goWindow.ToString()),
      ("LinkNodeID", this.linkNodeId == 0 ? (object) "" : (object) this.linkNodeId.ToString()),
      ("LinkLevelID", this.linkLevelID == 0 ? (object) "" : (object) this.linkLevelID.ToString()),
      ("LinkEventID", this.linkEventId == 0 ? (object) "" : (object) this.linkEventId.ToString()),
      ("LinkUnitID", this.linkUnitID == 0 ? (object) "" : (object) this.linkUnitID.ToString()),
      ("NeedServer", this.NeedServer == 0 ? (object) "" : (object) this.NeedServer.ToString()),
      ("ServerStartEvent", (object) string.Join<int>(",", this.ServerStartEvent.Select<StepActionAsset, int>((Func<StepActionAsset, int>) (x => x.id)))),
      ("ServerEndEvent", (object) string.Join<int>(",", this.ServerEndEvent.Select<StepActionAsset, int>((Func<StepActionAsset, int>) (x => x.id))))
    };
  }
}
