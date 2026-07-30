// Decompiled with JetBrains decompiler
// Type: GameEventEnemyAITree
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;

#nullable disable
public class GameEventEnemyAITree : IGameEvent
{
  private BehaviorTree _behaviourTree;
  private string _behaviorPath;
  private AIConfigData m_aiConfig;
  private int m_behaviourConfID;

  public override bool AllowMultiple => false;

  public override string GameEventTag => nameof (GameEventEnemyAITree);

  public AIConfigData aiConfig => this.m_aiConfig ?? (this.m_aiConfig = this.GetAiConfig());

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    if (this.target == null)
      return;
    this.InitBehaviorTree();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.target, "OnModifyStopAITree", new Action<bool>(this.EnableTree));
  }

  public override void UnInit()
  {
    if ((UnityEngine.Object) this._behaviourTree != (UnityEngine.Object) null)
    {
      this._behaviourTree.OnBehaviorStart -= new Behavior.BehaviorHandler(this.OnBehaviorStart);
      this._behaviourTree.DisableBehavior();
      this.aiConfig?.ResetConfig();
    }
    this._behaviourTree = (BehaviorTree) null;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.target, "OnModifyStopAITree", new Action<bool>(this.EnableTree));
    this.m_aiConfig = (AIConfigData) null;
    this.target = (BaseUnit) null;
  }

  private void EnableTree(bool enable)
  {
    if (!(this.target is BeAIUnit target))
      return;
    if (target.HasState(StateFlag.Falter) || target.HasState(StateFlag.Resurgence))
      enable = false;
    this._EnableTree(enable);
  }

  private void _EnableTree(bool enable)
  {
    if ((UnityEngine.Object) this._behaviourTree == (UnityEngine.Object) null || !(this.target is BeAIUnit target) || Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle && Singleton<RoomManagerDemo>.instance.IsSkipBehavior((BeUnit) target) || !(bool) (UnityEngine.Object) target.beObject)
      return;
    if ((UnityEngine.Object) BehaviorManager.instance != (UnityEngine.Object) null && BehaviorManager.instance.IsBehaviorEnabled((Behavior) this._behaviourTree) != enable)
    {
      if (enable)
      {
        if (target.beObject.inAppearState)
          return;
        this._behaviourTree.EnableBehavior();
      }
      else
        this._behaviourTree.DisableBehavior();
    }
    else
      this._behaviourTree.enabled = enable;
  }

  private async void InitBehaviorTree()
  {
    GameEventEnemyAITree eventEnemyAiTree = this;
    int behaviourConfID = 0;
    int behaviourID = 0;
    if (!(eventEnemyAiTree.target is BeAIUnit beAIUnit))
      beAIUnit = (BeAIUnit) null;
    else if ((UnityEngine.Object) beAIUnit.beObject == (UnityEngine.Object) null)
    {
      beAIUnit = (BeAIUnit) null;
    }
    else
    {
      behaviourID = beAIUnit.GetBehaviourID();
      behaviourConfID = beAIUnit.GetBehaviourConfigID();
      eventEnemyAiTree._behaviourTree = beAIUnit.beObject.gameObject.SafeAddComponent<BehaviorTree>();
      if (beAIUnit.beObject.PreloadBehaviourID != behaviourID || (UnityEngine.Object) eventEnemyAiTree._behaviourTree.ExternalBehavior == (UnityEngine.Object) null)
      {
        beAIUnit.beObject.PreloadBehaviourID = behaviourID;
        ExternalBehavior data = Singleton<EnemyManager>.GetInstance().GetBehaviorData(behaviourID);
        if ((UnityEngine.Object) data == (UnityEngine.Object) null)
        {
          ResourceSheetMananger.GetPath(behaviourID, ref eventEnemyAiTree._behaviorPath);
          eventEnemyAiTree._behaviorPath = AssetPathUtility.GetScriptableObjectAsset(eventEnemyAiTree._behaviorPath);
          data = await ResourceManager.LoadAssetsAsync<ExternalBehavior>(eventEnemyAiTree._behaviorPath);
          if ((UnityEngine.Object) data != (UnityEngine.Object) null)
            Singleton<EnemyManager>.GetInstance().AddBehaviorData(behaviourID, data);
        }
        if ((UnityEngine.Object) data == (UnityEngine.Object) null)
        {
          LogManager.LogError("@策划 行为树路径错误" + eventEnemyAiTree._behaviorPath);
          beAIUnit = (BeAIUnit) null;
          return;
        }
        if ((UnityEngine.Object) beAIUnit.beObject == (UnityEngine.Object) null)
        {
          beAIUnit = (BeAIUnit) null;
          return;
        }
        if ((UnityEngine.Object) eventEnemyAiTree._behaviourTree == (UnityEngine.Object) null)
        {
          beAIUnit = (BeAIUnit) null;
          return;
        }
        if ((UnityEngine.Object) eventEnemyAiTree._behaviourTree.ExternalBehavior != (UnityEngine.Object) data)
        {
          eventEnemyAiTree._behaviourTree.OnBehaviorRestarted();
          eventEnemyAiTree._behaviourTree.RestartWhenComplete = true;
          eventEnemyAiTree._behaviourTree.StartWhenEnabled = false;
          eventEnemyAiTree._behaviourTree.AsynchronousLoad = false;
          eventEnemyAiTree._behaviourTree.ExternalBehavior = data;
          eventEnemyAiTree._behaviourTree.enabled = true;
          eventEnemyAiTree.m_behaviourConfID = behaviourConfID;
          eventEnemyAiTree._behaviourTree.OnBehaviorStart -= new Behavior.BehaviorHandler(eventEnemyAiTree.OnBehaviorStart);
          eventEnemyAiTree._behaviourTree.OnBehaviorStart += new Behavior.BehaviorHandler(eventEnemyAiTree.OnBehaviorStart);
        }
        else
          eventEnemyAiTree.ResetBehaviorTreeForReuse(eventEnemyAiTree._behaviourTree, behaviourConfID);
      }
      else
        eventEnemyAiTree.ResetBehaviorTreeForReuse(eventEnemyAiTree._behaviourTree, behaviourConfID);
      if ((UnityEngine.Object) BehaviorManager.instance == (UnityEngine.Object) null)
        Behavior.CreateBehaviorManager();
      if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
        eventEnemyAiTree.m_aiConfig = eventEnemyAiTree.GetAiConfig();
      if (beAIUnit.beObject.inAppearState)
      {
        beAIUnit = (BeAIUnit) null;
      }
      else
      {
        eventEnemyAiTree._behaviourTree.Start();
        eventEnemyAiTree._behaviourTree.EnableBehavior();
        if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
          beAIUnit = (BeAIUnit) null;
        else if (!Singleton<RoomManagerDemo>.instance.IsSkipBehavior((BeUnit) beAIUnit))
        {
          beAIUnit = (BeAIUnit) null;
        }
        else
        {
          eventEnemyAiTree._behaviourTree.DisableBehavior();
          beAIUnit = (BeAIUnit) null;
        }
      }
    }
  }

  private void OnBehaviorStart(Behavior behaviourTree)
  {
    GameEventEnemyAITree.SetBehaviorConfig(behaviourTree, this.m_behaviourConfID);
  }

  private void ResetBehaviorTreeForReuse(BehaviorTree behaviourTree, int behaviourConfID)
  {
    if ((UnityEngine.Object) behaviourTree == (UnityEngine.Object) null)
      return;
    behaviourTree.DisableBehavior();
    behaviourTree.OnBehaviorRestarted();
    behaviourTree.RestartWhenComplete = true;
    behaviourTree.StartWhenEnabled = false;
    behaviourTree.AsynchronousLoad = false;
    this.ResetVariables(behaviourTree);
    GameEventEnemyAITree.SetBehaviorConfig((Behavior) behaviourTree, behaviourConfID);
    behaviourTree.enabled = true;
  }

  private void ResetVariables(BehaviorTree behaviourTree)
  {
    if ((UnityEngine.Object) behaviourTree.ExternalBehavior == (UnityEngine.Object) null)
      return;
    BehaviorSource behaviorSource1 = behaviourTree.ExternalBehavior.GetBehaviorSource();
    BehaviorSource behaviorSource2 = behaviourTree.GetBehaviorSource();
    if (behaviorSource1 == null || behaviorSource2 == null)
      return;
    if (behaviorSource1.Variables == null && behaviorSource1 != null)
      behaviorSource1.CheckForSerialization(true);
    if (behaviorSource1.Variables == null)
      return;
    foreach (SharedVariable variable1 in behaviorSource1.Variables)
    {
      SharedVariable variable2 = behaviorSource2.GetVariable(variable1.Name);
      if (variable2 != null)
      {
        if (variable1 is SharedAIConfig sharedAiConfig1 && variable2 is SharedAIConfig sharedAiConfig2)
        {
          if (sharedAiConfig2.Value == null)
            sharedAiConfig2.Value = new AIConfigData();
          if (sharedAiConfig1.Value != null)
          {
            sharedAiConfig2.Value.CopyFrom(sharedAiConfig1.Value);
            sharedAiConfig2.Value.Init(behaviourTree);
          }
        }
        else
          variable2.SetValue(variable1.GetValue());
      }
    }
  }

  private AIConfigData GetAiConfig()
  {
    if (this.target is BeAIUnit target)
    {
      if (target.Invalid())
        return (AIConfigData) null;
      if (!(bool) (UnityEngine.Object) this._behaviourTree)
        return (AIConfigData) null;
      List<SharedVariable> allVariables = this._behaviourTree.GetAllVariables();
      if (LinqExtensions.IsNullOrEmpty<SharedVariable>((IList<SharedVariable>) allVariables))
        return (AIConfigData) null;
      foreach (SharedVariable sharedVariable in allVariables)
      {
        if (sharedVariable is SharedAIConfig sharedAiConfig)
        {
          if (sharedAiConfig.GetValue() == null)
            sharedAiConfig.Value = new AIConfigData();
          if (target is EnemyUnit enemyUnit)
            sharedAiConfig.Value.jumpHeight = (float) (enemyUnit.EnemyLevelSht?.JumpHeight ?? 5.0);
          sharedAiConfig.Value.Init(this._behaviourTree);
          return sharedAiConfig.Value;
        }
      }
    }
    return (AIConfigData) null;
  }

  public static void SetBehaviorConfig(Behavior behaviourTree, int behaviourConfID)
  {
    behaviourTree.GetBehaviorSource().SetVariable("入场", (SharedVariable) (SharedBool) false);
  }
}
