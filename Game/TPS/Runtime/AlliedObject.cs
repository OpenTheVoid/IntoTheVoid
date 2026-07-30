// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AlliedObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using Opsive.UltimateCharacterController.Utility;
using Pathfinding;
using Pathfinding.RVO;
using System;
using System.Collections.Generic;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AlliedObject : BeAIObject, IBeObjectConfig<AlliedAsset>
{
  private List<IAlliedComponent> AlliedComponents;
  private int m_behaviourConfID;

  public AlliedAsset ObjectConfig { get; set; }

  public override ScriptableObject objectAsset => (ScriptableObject) this.ObjectConfig;

  public string AssetPath => AssetPathUtility.GetAlliedAssetPath(this.beUnit.ExcelID);

  public override float ResurgenceEndDelay
  {
    get
    {
      return (UnityEngine.Object) this.ObjectConfig != (UnityEngine.Object) null ? this.ObjectConfig.ResurgenceEndClipTime / 1000f : 0.0f;
    }
  }

  public AlliedUnit beUnit
  {
    get => (AlliedUnit) base.beUnit;
    set => base.beUnit = (BeAIUnit) value;
  }

  protected internal override void OnPreLoad(object userData)
  {
    base.OnPreLoad(userData);
    this.BindBeUnit(userData);
    this.PreLoadAnim();
    this.PreLoadBehaviorTree();
  }

  private async void PreLoadBehaviorTree()
  {
    AlliedObject alliedObject = this;
    AlliedLevelSht levelSht;
    if (alliedObject.beUnit == null)
    {
      levelSht = (AlliedLevelSht) null;
    }
    else
    {
      int behaviourConfID = 0;
      string path = "";
      levelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(alliedObject.beUnit.AlliedLevelID);
      if (levelSht == null)
      {
        levelSht = (AlliedLevelSht) null;
      }
      else
      {
        alliedObject.PreloadBehaviourID = levelSht.BehaviorID;
        ExternalBehavior data = Singleton<EnemyManager>.GetInstance().GetBehaviorData(levelSht.BehaviorID);
        if ((UnityEngine.Object) data == (UnityEngine.Object) null && ResourceSheetMananger.GetPath(levelSht.BehaviorID, ref path))
        {
          data = await ResourceManager.LoadAssetsAsync<ExternalBehavior>(AssetPathUtility.GetScriptableObjectAsset(path));
          if ((UnityEngine.Object) data != (UnityEngine.Object) null)
            Singleton<EnemyManager>.GetInstance().AddBehaviorData(levelSht.BehaviorID, data);
        }
        if ((UnityEngine.Object) data == (UnityEngine.Object) null)
          levelSht = (AlliedLevelSht) null;
        else if (alliedObject.beUnit == null)
          levelSht = (AlliedLevelSht) null;
        else if ((UnityEngine.Object) alliedObject.beUnit.beObject == (UnityEngine.Object) null)
        {
          levelSht = (AlliedLevelSht) null;
        }
        else
        {
          alliedObject.behaviorTree.DisableBehavior();
          alliedObject.behaviorTree.OnBehaviorRestarted();
          alliedObject.behaviorTree.RestartWhenComplete = true;
          alliedObject.behaviorTree.StartWhenEnabled = false;
          alliedObject.behaviorTree.AsynchronousLoad = false;
          if ((UnityEngine.Object) alliedObject.behaviorTree.ExternalBehavior != (UnityEngine.Object) data)
            alliedObject.behaviorTree.ExternalBehavior = data;
          alliedObject.m_behaviourConfID = behaviourConfID;
          alliedObject.behaviorTree.OnBehaviorStart -= new Behavior.BehaviorHandler(alliedObject.OnBehaviorStart);
          alliedObject.behaviorTree.OnBehaviorStart += new Behavior.BehaviorHandler(alliedObject.OnBehaviorStart);
          if (!((UnityEngine.Object) BehaviorManager.instance == (UnityEngine.Object) null))
          {
            levelSht = (AlliedLevelSht) null;
          }
          else
          {
            Behavior.CreateBehaviorManager();
            levelSht = (AlliedLevelSht) null;
          }
        }
      }
    }
  }

  private void OnBehaviorStart(Behavior behaviourTree)
  {
    GameEventEnemyAITree.SetBehaviorConfig(behaviourTree, this.m_behaviourConfID);
  }

  protected override void FindComponent()
  {
    base.FindComponent();
    this.SetGrounderIKEnable(false);
  }

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    if (!((UnityEngine.Object) this.HurtBox != (UnityEngine.Object) null))
      return;
    this.HurtBox.gameObject.CustomActive(false);
  }

  protected internal override void OnShow(object userData)
  {
    this.BindBeUnit(userData);
    base.OnShow(userData);
    this.beUnit.OnInit();
    this.SetPosition();
    this.beUnit.OnCreate();
    this.OnObjectCreate();
    this.beUnit.OnShowCallBack((BeObject) this);
    if ((UnityEngine.Object) this.AnimStateController != (UnityEngine.Object) null)
      this.AnimStateController.Resume();
    this.SetAlliedComponents();
    this.Visible = this.beUnit.Visible;
    this.ChangeBehaviorTreeState(this.Visible);
    Singleton<EffectManager>.instance.ShowOrHideFollowTargetEffects((BeUnit) this.beUnit, this.Visible);
    this.SetAStart();
    this.SyncAttr();
  }

  public void SyncAttr(AttributeType attr = AttributeType.MaxCount)
  {
    this.UpdateMoveSpd(this.beUnit.CalculateMoveSpd());
    if (!((UnityEngine.Object) this.DropCollider != (UnityEngine.Object) null))
      return;
    this.DropCollider.gameObject.SetActive(false);
  }

  private void SetAlliedComponents()
  {
    this.AlliedComponents?.ForEach((Action<IAlliedComponent>) (x => x?.Dispose()));
    if (this.AlliedComponents == null)
      this.AlliedComponents = new List<IAlliedComponent>();
    this.AlliedComponents.Clear();
    if (!(this.beUnit is PetUnit))
      return;
    AlliedPetComponent alliedPetComponent = new AlliedPetComponent();
    alliedPetComponent.Init(this.beUnit);
    this.AlliedComponents.Add((IAlliedComponent) alliedPetComponent);
    alliedPetComponent.LoadEntity();
  }

  private void SetPosition()
  {
    if (this.beUnit.AlliedSht.FollowTarget == 1)
    {
      this.ChangeAStartState(false);
      this.transform.SetPositionAndRotation(this.beUnit.BornPos, this.beUnit.BornQuaternion);
    }
    else if (this.beUnit.AlliedSht.AlliedType == CampType.Tower)
    {
      Vector3 bornPos = this.beUnit.BornPos;
      if ((bool) (UnityEngine.Object) AstarPath.active)
      {
        GraphNode node = AstarPath.active.GetNearest(bornPos).node;
        if (node != null)
        {
          Vector3 vector3 = node.ClosestPointOnNode(bornPos);
          bornPos.y = vector3.y;
        }
      }
      this.transform.SetPositionAndRotation(bornPos, this.beUnit.BornQuaternion);
    }
    else
      this.transform.SetPositionAndRotation(this.beUnit.BornPos.AstarPosFixed(false), this.beUnit.BornQuaternion);
  }

  public override void AfterBorn()
  {
    base.AfterBorn();
    if (this.beUnit.AlliedSht.FollowTarget != 1 || !((UnityEngine.Object) this.AI != (UnityEngine.Object) null))
      return;
    ((Behaviour) this.AI).enabled = false;
  }

  protected override void SetAStart()
  {
    base.SetAStart();
    if ((UnityEngine.Object) this.seeker != (UnityEngine.Object) null)
    {
      this.seeker.SetSelfLinkJumpHeight((ILinkUnitOwner) this.beUnit);
      this.seeker.RegisterModifier((IPathModifier) this);
    }
    this.InitFly();
  }

  protected override void InternalSetVisible(bool visible)
  {
    this.ChangeBehaviorTreeState(visible);
    this.VisibleEvent(visible);
    base.InternalSetVisible(visible);
  }

  protected override void ResetAnimator()
  {
    if (!((UnityEngine.Object) this.AnimatorMonitor != (UnityEngine.Object) null))
      return;
    this.AnimatorMonitor.SetDead(false);
  }

  private void BindBeUnit(object userData)
  {
    this.beUnit = userData as AlliedUnit;
    this.beUnit.beObject = this;
  }

  protected override void RefreshBeObject()
  {
    base.RefreshBeObject();
    this.transform.localScale = this.beUnit.AlliedSht.Size * Vector3.one;
    this.BeObjectPoint?.SetNormalPoint(this.beUnit.AlliedSht.HitSkeleton);
  }

  protected override void LoadScriptableObject()
  {
    if (string.IsNullOrEmpty(this.AssetPath))
      return;
    AlliedAsset data = Singleton<AlliedManager>.GetInstance().GetData(this.beUnit.ExcelID);
    if ((UnityEngine.Object) data == (UnityEngine.Object) null)
      ResourceManager.LoadAsset<AlliedAsset>(this.AssetPath, (CallBack<AlliedAsset>) (asset =>
      {
        Singleton<AlliedManager>.GetInstance().AddData(this.beUnit.ExcelID, asset);
        this.OnLoadAsset(asset);
      }));
    else
      this.OnLoadAsset(data);
  }

  public override void OnBeforeDestroy()
  {
    base.OnBeforeDestroy();
    this.AlliedComponents?.ForEach((Action<IAlliedComponent>) (x => x?.RecycleEntity()));
    if (this.beUnit == null || !this.beUnit.HasPerformanceState(PerformFlag.WeaponPrefab))
      return;
    Singleton<CharacterManager>.GetInstance().RecycleShowCharacterWeapons((BaseObject) this);
    this.beUnit.RemovePerformanceState(PerformFlag.WeaponPrefab);
  }

  public void OnLoadAsset(AlliedAsset asset)
  {
    this.ObjectConfig = asset;
    if ((UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null)
      return;
    this.SetLocalScale(this.ObjectConfig.scale * this.transform.localScale);
    if ((UnityEngine.Object) this.ObjectConfig != (UnityEngine.Object) null && this.ObjectConfig.homingMaterialValueType != null)
      EffectTools.ChangeMaterial((BeObject) this, this.ObjectConfig.homingMaterialValueType);
    if ((bool) (UnityEngine.Object) this.AI)
    {
      this.AI.radius = this.ObjectConfig.richAIData.Radius;
      this.AI.height = this.ObjectConfig.richAIData.Height;
      this.AI.wallDist = this.ObjectConfig.richAIData.Radius;
      this.AI.PerFrame = this.ObjectConfig.richAIData.PerFrame;
      this.AI.wallForce = 100f;
    }
    if (!(bool) (UnityEngine.Object) this.rvo)
      return;
    this.rvo.priority = this.ObjectConfig.RVOCtrlData.priority;
    this.rvo.maxNeighbours = this.ObjectConfig.RVOCtrlData.maxNeighbours;
    this.rvo.layer = this.ObjectConfig.RVOCtrlData.layer;
    this.rvo.collidesWith = this.ObjectConfig.RVOCtrlData.collidesWith;
    this.rvo.agentTimeHorizon = this.ObjectConfig.RVOCtrlData.AgentTimeHorizon;
    this.rvo.obstacleTimeHorizon = this.ObjectConfig.RVOCtrlData.ObstacleTimeHorizon;
    RVOController rvo1 = this.rvo;
    rvo1.layer = (RVOLayer) ((int) rvo1.layer | 512 /*0x0200*/);
    RVOController rvo2 = this.rvo;
    rvo2.collidesWith = (RVOLayer) ((int) rvo2.collidesWith & -513);
  }

  public override void OnObjectRecycle()
  {
    base.OnObjectRecycle();
    this.AlliedComponents?.ForEach((Action<IAlliedComponent>) (x => x?.Dispose()));
    if (this.Entity.Id <= 0)
      return;
    EntityExtension.HideEntityWithLoading(this.Entity.Id);
  }

  public override float GetEffectScale()
  {
    return (UnityEngine.Object) this.ObjectConfig == (UnityEngine.Object) null || (double) this.ObjectConfig.effectScale == 0.0 ? 1f : this.ObjectConfig.effectScale;
  }

  public override bool SingleCast(
    Vector3 direction,
    Vector3 offset,
    int layers,
    ref RaycastHit hitInfo,
    QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore)
  {
    CapsuleCollider hurtCollider = this.HurtBox.hurtCollider as CapsuleCollider;
    Vector3 firstEndCap;
    Vector3 secondEndCap;
    MathUtility.CapsuleColliderEndCaps(hurtCollider, this.transform.position, this.transform.rotation, out firstEndCap, out secondEndCap);
    float radius = hurtCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) hurtCollider);
    return Physics.CapsuleCast(firstEndCap + offset, secondEndCap + offset, radius, direction.normalized, out hitInfo, direction.magnitude, layers, triggerInteraction);
  }

  public override string GetVisualPath()
  {
    return $"Data/VisualData/VisualGraphs/Allied/RuntimeData/Visual_{this.beUnit.ExcelID}";
  }
}
