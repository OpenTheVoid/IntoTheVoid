// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.StepActions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using System;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class StepActions
{
  private static readonly Dictionary<ActionTag, Type> ActionTags = new Dictionary<ActionTag, Type>()
  {
    {
      ActionTag.AddSynchronizeTag,
      typeof (SyncTagChange)
    },
    {
      ActionTag.UpdateSynchronizeTag,
      typeof (SyncTagChange)
    },
    {
      ActionTag.ClearTag,
      typeof (SyncTagChange)
    }
  };
  private StepSht _stepSht;
  private Action _UpdateStepAction;
  private Func<bool> _CheckCondition;
  private InvokeAction _InvokeAction;
  private bool isDoneEndAction;
  private bool _onlyExecuteTag;
  private StepAction[] _stepStartAction;
  private StepAction[] _stepOnStartAction;
  private StepAction[] _stepAction;
  private StepAction[] _stepEndAction;
  public StepListener[] _stepListener;
  private readonly HashSet<IActionTag> _stepActionHandle = new HashSet<IActionTag>();

  public void Init(
    StepSht stepSht,
    IStepInfo StepInfo,
    InvokeAction InvokeAction,
    Func<bool> CheckCondition,
    Action UpdateStep,
    bool onlyExecuteTag = false)
  {
    this._stepSht = stepSht;
    this._InvokeAction = InvokeAction;
    this._UpdateStepAction = UpdateStep;
    this._CheckCondition = CheckCondition;
    this._onlyExecuteTag = onlyExecuteTag;
    this._stepStartAction = GameFramework.Pool.ArrayPool<StepAction>.Shared.Rent(this._stepSht.StartEvent.Length);
    for (int index = 0; index < this._stepSht.StartEvent.Length; ++index)
    {
      if (this._stepSht.StartEvent[index] != 0)
      {
        this._stepStartAction[index] = ReferencePool.Acquire<StepAction>();
        this._stepStartAction[index].Init(this._stepSht.StartEvent[index], new InvokeAction(this.NotEndStepInvokeAction));
        this._stepStartAction[index].Invoke();
      }
    }
    this._stepEndAction = GameFramework.Pool.ArrayPool<StepAction>.Shared.Rent(this._stepSht.EndEvent.Length);
    for (int index = 0; index < this._stepSht.EndEvent.Length; ++index)
    {
      if (this._stepSht.EndEvent[index] != 0)
      {
        this._stepEndAction[index] = ReferencePool.Acquire<StepAction>();
        this._stepEndAction[index].Init(this._stepSht.EndEvent[index], new InvokeAction(this.NotEndStepInvokeAction));
      }
    }
    int length = this._stepSht.StepAction.Length;
    this._stepAction = GameFramework.Pool.ArrayPool<StepAction>.Shared.Rent(length);
    this._stepListener = GameFramework.Pool.ArrayPool<StepListener>.Shared.Rent(length);
    for (int index = 0; index < length; ++index)
    {
      if (this._stepSht.StepAction[index] != 0)
      {
        this._stepAction[index] = ReferencePool.Acquire<StepAction>();
        this._stepAction[index].Init(this._stepSht.StepAction[index], new InvokeAction(this.CommonInvokeAction));
        this.TryAddDelayAction(this._stepAction[index]._shtData);
      }
      if (this._stepSht.StepMonitor.Length > index && this._stepSht.StepMonitor[index] > 0)
      {
        this._stepListener[index] = ReferencePool.Acquire<StepListener>();
        this._stepListener[index].Init(this._stepSht.StepMonitor[index], StepInfo, this._stepAction[index]);
      }
      if (this._stepListener[index] == null)
        this._stepAction[index]?.Invoke();
    }
    if (this._stepSht == null)
      return;
    this._stepOnStartAction = GameFramework.Pool.ArrayPool<StepAction>.Shared.Rent(this._stepSht.AfterStartEvent.Length);
    for (int index = 0; index < this._stepSht.AfterStartEvent.Length; ++index)
    {
      if (this._stepSht.AfterStartEvent[index] != 0)
      {
        this._stepOnStartAction[index] = ReferencePool.Acquire<StepAction>();
        this._stepOnStartAction[index].Init(this._stepSht.AfterStartEvent[index], new InvokeAction(this.NotEndStepInvokeAction));
        this._stepOnStartAction[index].Invoke();
      }
    }
  }

  private void TryAddDelayAction(StepActionSht sht)
  {
    if (this._onlyExecuteTag)
      return;
    ActionTag actionTag1 = sht.ActionTag;
    Type type;
    if (!StepActions.ActionTags.TryGetValue(actionTag1, out type))
      return;
    IActionTag actionTag2 = (IActionTag) ReferencePool.Acquire(type);
    actionTag2.Init(sht, new Action(this.ConditionFinish));
    this._stepActionHandle.Add(actionTag2);
  }

  private void NotEndStepInvokeAction(InvokeActionParams param) => this._InvokeAction(param);

  private void CommonInvokeAction(InvokeActionParams param)
  {
    this.NotEndStepInvokeAction(param);
    if (StepActions.ActionTags.ContainsKey(param.tag))
      return;
    this.ConditionFinish();
  }

  private void ConditionFinish()
  {
    if (!this._CheckCondition())
      return;
    this.InvokeEndStepAction();
    this._UpdateStepAction();
  }

  public void InvokeEndStepAction()
  {
    if (this.isDoneEndAction)
      return;
    this.isDoneEndAction = true;
    if (this._stepEndAction == null)
      return;
    foreach (StepAction stepAction in this._stepEndAction)
      stepAction?.Invoke();
  }

  public void InvokeStepAction()
  {
    if (this._stepAction == null)
      return;
    foreach (StepAction stepAction in this._stepAction)
      stepAction?.Invoke();
  }

  public void EndStep()
  {
    foreach (IReference reference in this._stepActionHandle)
      reference.Release();
    this._stepActionHandle.Clear();
    if (this._stepListener == null)
      return;
    foreach (StepListener stepListener in this._stepListener)
      stepListener?.EndStep();
  }

  public void Clear()
  {
    this._stepSht = (StepSht) null;
    this._InvokeAction = (InvokeAction) null;
    this._UpdateStepAction = (Action) null;
    this._CheckCondition = (Func<bool>) null;
    this.isDoneEndAction = false;
    foreach (IReference reference in this._stepActionHandle)
      reference.Release();
    this._stepActionHandle.Clear();
    if (this._stepStartAction != null)
    {
      foreach (StepAction reference in this._stepStartAction)
      {
        if (reference != null)
          ((IReference) reference).Release();
      }
      GameFramework.Pool.ArrayPool<StepAction>.Shared.Return(this._stepStartAction, true);
      this._stepStartAction = (StepAction[]) null;
    }
    if (this._stepOnStartAction != null)
    {
      foreach (StepAction reference in this._stepOnStartAction)
      {
        if (reference != null)
          ((IReference) reference).Release();
      }
      GameFramework.Pool.ArrayPool<StepAction>.Shared.Return(this._stepOnStartAction, true);
      this._stepOnStartAction = (StepAction[]) null;
    }
    if (this._stepAction != null)
    {
      foreach (StepAction reference in this._stepAction)
      {
        if (reference != null)
          ((IReference) reference).Release();
      }
      GameFramework.Pool.ArrayPool<StepAction>.Shared.Return(this._stepAction, true);
      this._stepAction = (StepAction[]) null;
    }
    if (this._stepEndAction != null)
    {
      foreach (StepAction reference in this._stepEndAction)
      {
        if (reference != null)
          ((IReference) reference).Release();
      }
      GameFramework.Pool.ArrayPool<StepAction>.Shared.Return(this._stepEndAction, true);
      this._stepEndAction = (StepAction[]) null;
    }
    if (this._stepListener == null)
      return;
    foreach (StepListener reference in this._stepListener)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
    GameFramework.Pool.ArrayPool<StepListener>.Shared.Return(this._stepListener, true);
    this._stepListener = (StepListener[]) null;
  }
}
