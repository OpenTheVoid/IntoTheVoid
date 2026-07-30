// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.HMUtilitySelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Game;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using UnityEngine;

using Utility = UnityFramework.Utility;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
[TaskCategory("RORCustom")]
public class HMUtilitySelector : Composite
{
  private int currentChildIndex;
  private int highestRank;
  private float highestWeight;
  private TaskStatus executionStatus;
  private bool reevaluating;
  private readonly List<int> availableChildren = new List<int>(16 /*0x10*/);
  private bool weightRightful = true;
  private Dictionary<Task, float> childsEndTime;
  private List<HMUtilitySelector.RWSelectData> taskWeightList;
  private List<HMUtilitySelector.RWSelectData> taskCacheList;
  private List<HMEvaluator> evaArray;
  private float startTime;
  private float childStartRunningTime;
  private BeObject aiObject;
  private const int MIN_RANK_VALUE = -10000;
  private Dictionary<int, HMUtilitySelector.NodeRefreshCache> nodeRefreshCache = new Dictionary<int, HMUtilitySelector.NodeRefreshCache>();

  public override void OnStart()
  {
    this.availableChildren.Clear();
    this.highestWeight = float.MinValue;
    this.highestRank = int.MinValue;
    this.startTime = Time.time;
    this.childStartRunningTime = 0.0f;
    for (int index = 0; index < this.children.Count; ++index)
      this.availableChildren.Add(index);
    this.aiObject = (BeObject) GameObjectExtensions.GetCachedComponent<BeAIObject>(this.Owner.gameObject);
    this.ClearEvaluationCache();
    this.ForceInitialEvaluation();
    this.evaArray = this.Owner.FindTasks<HMEvaluator>((Task) this);
  }

  private void ClearEvaluationCache()
  {
    if (this.nodeRefreshCache != null)
      this.nodeRefreshCache.Clear();
    if (this.taskWeightList != null)
      this.taskWeightList.Clear();
    if (this.taskCacheList == null)
      return;
    this.taskCacheList.Clear();
  }

  private void ForceInitialEvaluation()
  {
    if (this.taskWeightList == null)
      this.taskWeightList = new List<HMUtilitySelector.RWSelectData>(16 /*0x10*/);
    this.taskWeightList.Clear();
    if (this.taskCacheList == null)
      this.taskCacheList = new List<HMUtilitySelector.RWSelectData>(16 /*0x10*/);
    this.taskCacheList.Clear();
    int count = this.availableChildren.Count;
    this.taskCacheList.Capacity = Math.Max(this.taskCacheList.Capacity, count);
    for (int index = 0; index < count; ++index)
    {
      int rank;
      float weight;
      if (this.GetChildRankWithWeight(index, true, out rank, out weight, out bool _))
        this.taskCacheList.Add(new HMUtilitySelector.RWSelectData()
        {
          index = index,
          weight = weight,
          rank = rank,
          inRefreshRate = false
        });
    }
    this.FilterCurrentSelectIndex(this.taskCacheList);
    this.taskCacheList.Clear();
  }

  public override void OnAwake()
  {
    base.OnAwake();
    this.childsEndTime = new Dictionary<Task, float>();
    this.childsEndTime[(Task) this] = Time.time;
    foreach (Task child in this.children)
      this.childsEndTime[child] = Time.time;
  }

  public override int CurrentChildIndex() => this.currentChildIndex;

  public override void OnChildStarted(int childIndex)
  {
    this.executionStatus = TaskStatus.Running;
    this.childStartRunningTime = Time.time;
  }

  public override bool CanExecute()
  {
    if (!this.weightRightful)
      return false;
    switch (this.executionStatus)
    {
      case TaskStatus.Success:
      case TaskStatus.Running:
        return false;
      default:
        if (!this.reevaluating)
          return this.availableChildren.Count > 0;
        goto case TaskStatus.Success;
    }
  }

  public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
  {
    this.ResetEndTime(this.children[childIndex]);
    if (childStatus == TaskStatus.Inactive || childStatus == TaskStatus.Running)
      return;
    if (this.currentChildIndex == childIndex)
      this.executionStatus = childStatus;
    switch (this.executionStatus)
    {
      case TaskStatus.Failure:
      case TaskStatus.Success:
        this.availableChildren.Clear();
        break;
    }
  }

  public override void OnConditionalAbort(int childIndex)
  {
    this.currentChildIndex = childIndex;
    this.executionStatus = TaskStatus.Inactive;
  }

  public override void OnEnd()
  {
    this.childStartRunningTime = 0.0f;
    this.startTime = 0.0f;
    this.executionStatus = TaskStatus.Inactive;
    this.currentChildIndex = 0;
    this.ResetEndTime((Task) this);
    if (LinqExtensions.IsNullOrEmpty<HMEvaluator>((IList<HMEvaluator>) this.evaArray))
      return;
    IPool<HMEvaluator>.Release(this.evaArray);
  }

  public override void OnReset()
  {
    base.OnReset();
    this.childStartRunningTime = 0.0f;
    this.startTime = 0.0f;
    this.executionStatus = TaskStatus.Inactive;
    this.currentChildIndex = 0;
    this.highestRank = 0;
    this.highestWeight = 0.0f;
    this.reevaluating = false;
    this.weightRightful = true;
    this.childsEndTime = (Dictionary<Task, float>) null;
    this.availableChildren?.Clear();
    this.nodeRefreshCache = (Dictionary<int, HMUtilitySelector.NodeRefreshCache>) null;
    this.taskWeightList = (List<HMUtilitySelector.RWSelectData>) null;
    this.taskCacheList = (List<HMUtilitySelector.RWSelectData>) null;
    this.evaArray = (List<HMEvaluator>) null;
    this.aiObject = (BeObject) null;
  }

  public override TaskStatus OverrideStatus(TaskStatus status) => this.executionStatus;

  public override bool CanRunParallelChildren() => true;

  public override bool CanReevaluate() => true;

  public override bool OnReevaluationStarted()
  {
    if (this.executionStatus == TaskStatus.Inactive || this.children[this.currentChildIndex] is HMEvaluator child && !child.CanReevaluate())
      return false;
    if (LinqExtensions.IsNullOrEmpty<HMEvaluator>((IList<HMEvaluator>) this.evaArray))
      return true;
    foreach (HMEvaluator hmEvaluator in this.Owner.GetActiveHMEvaluatorTask())
    {
      if (this.evaArray.Contains(hmEvaluator) && !hmEvaluator.CanReevaluate())
        return false;
    }
    if ((bool) (UnityEngine.Object) this.aiObject && this.aiObject.beUnit.HasState(StateFlag.InAir))
      return false;
    this.reevaluating = true;
    return true;
  }

  public override void OnReevaluationEnded(TaskStatus status)
  {
    this.reevaluating = false;
    int currentChildIndex = this.currentChildIndex;
    this.RecalculateAllChildRW();
    if (currentChildIndex == this.currentChildIndex)
      return;
    BehaviorManager.instance.Interrupt(this.Owner, this.children[currentChildIndex], (Task) this);
    this.executionStatus = TaskStatus.Inactive;
  }

  public float GetEndTime(Task task)
  {
    float num;
    return this.childsEndTime.TryGetValue(task, out num) ? num : Time.time;
  }

  public Task GetCurrentRunningTask()
  {
    return this.executionStatus != TaskStatus.Running ? (Task) null : this.children[this.availableChildren[this.currentChildIndex]];
  }

  public float GetTaskRunningTime(Task task)
  {
    if (this.executionStatus != TaskStatus.Running)
      return 0.0f;
    if (task == this)
      return Time.time - this.startTime;
    int num = -1;
    for (int index = 0; index < this.children.Count<Task>(); ++index)
    {
      if (this.children[index].Equals((object) task))
      {
        num = index;
        break;
      }
    }
    if (num < 0)
    {
      LogManager.LogError("dont find task task=" + task.Owner.name);
      return 0.0f;
    }
    return num != this.currentChildIndex ? 0.0f : Time.time - this.childStartRunningTime;
  }

  private void ResetEndTime(Task task) => this.childsEndTime[task] = Time.time;

  private bool GetChildRankWithWeight(
    int index,
    bool ignoreRefreshRate,
    out int rank,
    out float weight,
    out bool inRefreshRate)
  {
    rank = 0;
    weight = 0.0f;
    inRefreshRate = false;
    Task child = this.children[this.availableChildren[index]];
    if (child.Disabled)
      return false;
    int availableChild = this.availableChildren[index];
    HMUtilitySelector.NodeRefreshCache nodeRefreshCache;
    if (!ignoreRefreshRate && this.nodeRefreshCache.TryGetValue(availableChild, out nodeRefreshCache) && nodeRefreshCache.isValid && nodeRefreshCache.remainingFrames > 0)
    {
      rank = nodeRefreshCache.rank;
      weight = nodeRefreshCache.weight;
      inRefreshRate = true;
      --nodeRefreshCache.remainingFrames;
      this.nodeRefreshCache[availableChild] = nodeRefreshCache;
      return true;
    }
    bool inRefreshRate1;
    rank = Mathf.FloorToInt(child.GetPriority(ignoreRefreshRate, out inRefreshRate1));
    bool inRefreshRate2;
    weight = child.GetUtility(ignoreRefreshRate, out inRefreshRate2);
    inRefreshRate = inRefreshRate1 | inRefreshRate2;
    if (!ignoreRefreshRate && !inRefreshRate)
    {
      int nodeRefreshRate = this.GetNodeRefreshRate(child);
      this.nodeRefreshCache[availableChild] = new HMUtilitySelector.NodeRefreshCache()
      {
        remainingFrames = nodeRefreshRate - 1,
        rank = rank,
        weight = weight,
        isValid = true
      };
    }
    return true;
  }

  private int GetNodeRefreshRate(Task child) => 30;

  private void RecalculateAllChildRW()
  {
    if (this.taskWeightList == null)
      this.taskWeightList = new List<HMUtilitySelector.RWSelectData>(16 /*0x10*/);
    this.taskWeightList.Clear();
    if (this.taskCacheList == null)
      this.taskCacheList = new List<HMUtilitySelector.RWSelectData>(16 /*0x10*/);
    this.taskCacheList.Clear();
    int count = this.availableChildren.Count;
    this.taskCacheList.Capacity = Math.Max(this.taskCacheList.Capacity, count);
    for (int index = 0; index < count; ++index)
    {
      int rank;
      float weight;
      bool inRefreshRate;
      if (this.GetChildRankWithWeight(index, false, out rank, out weight, out inRefreshRate))
        this.taskCacheList.Add(new HMUtilitySelector.RWSelectData()
        {
          index = index,
          weight = weight,
          rank = rank,
          inRefreshRate = inRefreshRate
        });
    }
    int currentChildIndex = this.currentChildIndex;
    this.FilterCurrentSelectIndex(this.taskCacheList);
    if (this.currentChildIndex != currentChildIndex && this.RecalculateInRefreshRateTask(this.taskCacheList))
      this.FilterCurrentSelectIndex(this.taskCacheList);
    this.taskCacheList.Clear();
  }

  private bool RecalculateInRefreshRateTask(List<HMUtilitySelector.RWSelectData> list)
  {
    bool flag = false;
    if (list.FindIndex((Predicate<HMUtilitySelector.RWSelectData>) (x => x.inRefreshRate)) < 0)
      return false;
    for (int index1 = list.Count - 1; index1 >= 0; --index1)
    {
      HMUtilitySelector.RWSelectData rwSelectData = list[index1];
      int index2 = list[index1].index;
      int rank1 = list[index1].rank;
      float weight1 = list[index1].weight;
      if (rwSelectData.inRefreshRate)
      {
        int rank2;
        float weight2;
        if (!this.GetChildRankWithWeight(index2, true, out rank2, out weight2, out bool _))
          list.RemoveAt(index1);
        else if (rank2 != rank1 || (double) Math.Abs(weight1 - weight2) > 0.0099999997764825821)
        {
          flag = true;
          list[index1] = new HMUtilitySelector.RWSelectData()
          {
            index = index2,
            weight = weight2,
            rank = rank2,
            inRefreshRate = false
          };
        }
      }
    }
    return flag;
  }

  private void FilterCurrentSelectIndex(List<HMUtilitySelector.RWSelectData> rwList)
  {
    int num = -10000;
    float allWeight = 0.0f;
    this.taskWeightList.Clear();
    int count = rwList.Count;
    this.taskWeightList.Capacity = Math.Max(this.taskWeightList.Capacity, count);
    for (int index1 = 0; index1 < count; ++index1)
    {
      HMUtilitySelector.RWSelectData rw = rwList[index1];
      int rank = rw.rank;
      float weight = rw.weight;
      int index2 = rw.index;
      HMUtilitySelector.RWSelectData rwSelectData1;
      if ((double) weight > 0.0)
      {
        if (rank == num)
        {
          allWeight += weight;
          List<HMUtilitySelector.RWSelectData> taskWeightList = this.taskWeightList;
          rwSelectData1 = new HMUtilitySelector.RWSelectData();
          rwSelectData1.index = index2;
          rwSelectData1.weight = weight;
          rwSelectData1.rank = rank;
          HMUtilitySelector.RWSelectData rwSelectData2 = rwSelectData1;
          taskWeightList.Add(rwSelectData2);
        }
        else if (rank > num)
        {
          num = rank;
          this.taskWeightList.Clear();
          allWeight = weight;
          List<HMUtilitySelector.RWSelectData> taskWeightList = this.taskWeightList;
          rwSelectData1 = new HMUtilitySelector.RWSelectData();
          rwSelectData1.index = index2;
          rwSelectData1.weight = weight;
          rwSelectData1.rank = rank;
          HMUtilitySelector.RWSelectData rwSelectData3 = rwSelectData1;
          taskWeightList.Add(rwSelectData3);
        }
      }
    }
    this.weightRightful = num != -10000;
    if (!this.weightRightful)
      return;
    if (this.taskWeightList.Count <= 0)
    {
      LogManager.LogError("@tdk HM 评估组件获取不到任意一个节点");
    }
    else
    {
      this.highestRank = num;
      int selectIndex = this.taskWeightList.Count == 1 ? 0 : this.GetSelectIndex(this.taskWeightList, allWeight);
      if (selectIndex < 0)
        return;
      this.highestWeight = this.taskWeightList[selectIndex].weight;
      this.currentChildIndex = this.availableChildren[this.taskWeightList[selectIndex].index];
    }
  }

  private int GetSelectIndex(List<HMUtilitySelector.RWSelectData> taskList, float allWeight)
  {
    float num1 = 0.0f;
    float num2 = (float) GameFramework.Utility.Random.GetRandomDouble() * allWeight;
    for (int index = 0; index < taskList.Count; ++index)
    {
      num1 += taskList[index].weight;
      if ((double) num1 >= (double) num2)
        return index;
    }
    return -1;
  }

  public override void OnBehaviorComplete()
  {
    if (this.taskWeightList != null)
      this.taskWeightList.Clear();
    if (this.taskCacheList != null)
      this.taskCacheList.Clear();
    if (this.availableChildren != null)
      this.availableChildren.Clear();
    if (this.childsEndTime != null)
      this.childsEndTime.Clear();
    if (this.evaArray != null && this.evaArray.Count > 0)
    {
      IPool<HMEvaluator>.Release(this.evaArray);
      this.evaArray = (List<HMEvaluator>) null;
    }
    this.executionStatus = TaskStatus.Inactive;
    this.currentChildIndex = 0;
    this.highestRank = int.MinValue;
    this.highestWeight = float.MinValue;
    this.weightRightful = true;
    this.reevaluating = false;
    this.childStartRunningTime = 0.0f;
    this.startTime = 0.0f;
    this.aiObject = (BeObject) null;
  }

  private struct RWSelectData
  {
    public int rank;
    public float weight;
    public int index;
    public bool inRefreshRate;
  }

  private struct NodeRefreshCache
  {
    public int remainingFrames;
    public int rank;
    public float weight;
    public bool isValid;
  }
}
