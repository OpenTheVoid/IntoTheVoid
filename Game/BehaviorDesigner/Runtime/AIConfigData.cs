// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.AIConfigData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

[Serializable]
public class AIConfigData
{
  [Header("link点高度")]
  public float jumpHeight = 3f;
  [Header("link点抛物线高度")]
  public float parabolaHeight = 1.5f;
  [Header("link点抛物线重力")]
  public float parabolaGravity = -30f;
  [Header("link点转速")]
  public float rotationSpeed = 300f;
  [Header("Tether最小距离限制")]
  public float idealRangeMin;
  [Header("Tether最大距离限制")]
  public float idealRangeMax = 10f;
  public TetherPoint targetTether;
  public TetherPoint curentTether;
  [Header("是否可以使用Link点")]
  public bool canLink = true;
  [Header("Consideration curve采样key列表")]
  [SerializeField]
  public List<int> evaCurveKeyList;
  [Header("攻击目标")]
  [SerializeField]
  private SharedBeUnit Shared_AttackTarget;
  [Header("仇恨目标")]
  [SerializeField]
  private SharedGameObject Shared_ThreatTarget;
  [Header("共享目标")]
  [SerializeField]
  private SharedGameObject Shared_GameObject;
  [Header("技能目标点")]
  [SerializeField]
  private SharedVector3 Shared_SkillTargetPos = (SharedVector3) Vector3.zero;
  [Header("目标实体")]
  [SerializeField]
  private SharedGameObject Shared_TargetEntity;
  [Header("比较布尔值")]
  [SerializeField]
  private SharedBool Shared_CompBool = (SharedBool) false;
  [Header("Int值1")]
  [SerializeField]
  private SharedInt Shared_IntVal1;
  private Dictionary<string, SharedVariable> variableDict;
  private BehaviorTree behaviorTree;
  public static string IntVal1 = nameof (Shared_IntVal1);
  public static string SkillTargetPos = nameof (Shared_SkillTargetPos);

  public void Init(BehaviorTree behaviorTree)
  {
    this.behaviorTree = behaviorTree;
    this.SetSkillTargetPos(this.Shared_SkillTargetPos.Value);
    if (this.Shared_CompBool != null)
    {
      SharedBool sharedCompBool = this.Shared_CompBool;
      this.SetCompBool(sharedCompBool != null && sharedCompBool.Value);
    }
    if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return;
    this.SetAttackTarget((BeUnit) null);
    this.SetTargetEntity((EntityUnit) null);
  }

  public void SetShared_FloatVal1(int fVal1)
  {
    this.Shared_IntVal1.Value = fVal1;
    if (!(bool) (UnityEngine.Object) this.behaviorTree)
      return;
    if (this.variableDict == null)
      this.variableDict = new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue(AIConfigData.IntVal1, out variable))
    {
      variable = this.behaviorTree.GetVariable(AIConfigData.IntVal1);
      if (variable == null)
      {
        SharedInt sharedInt = new SharedInt();
        sharedInt.SetValue((object) fVal1);
        this.behaviorTree.SetVariable(AIConfigData.IntVal1, (SharedVariable) sharedInt);
        variable = this.behaviorTree.GetVariable(AIConfigData.IntVal1);
      }
      this.variableDict[AIConfigData.IntVal1] = variable;
    }
    if (variable is SharedInt sharedInt1)
      sharedInt1.Value = fVal1;
    else
      LogManager.LogError($"Dont Find variable=>{this.Shared_IntVal1},behavior={this.behaviorTree.gameObject.name}");
  }

  public float GetFloatVal1()
  {
    if (this.variableDict == null)
      this.variableDict = new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue(AIConfigData.IntVal1, out variable))
    {
      variable = this.behaviorTree.GetVariable(AIConfigData.IntVal1);
      this.variableDict[AIConfigData.IntVal1] = variable;
    }
    if (variable is SharedFloat sharedFloat)
      return sharedFloat.Value;
    LogManager.LogError($"Dont Find variable=>{this.Shared_SkillTargetPos},behavior={this.behaviorTree.gameObject.name}");
    return 0.0f;
  }

  public void SetSkillTargetPos(Vector3 pos)
  {
    this.Shared_SkillTargetPos.Value = pos;
    if (!(bool) (UnityEngine.Object) this.behaviorTree)
      return;
    if (this.variableDict == null)
      this.variableDict = new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue(AIConfigData.SkillTargetPos, out variable))
    {
      variable = this.behaviorTree.GetVariable(AIConfigData.SkillTargetPos);
      if (variable == null)
      {
        SharedVector3 sharedVector3 = new SharedVector3();
        sharedVector3.SetValue((object) pos);
        this.behaviorTree.SetVariable(AIConfigData.SkillTargetPos, (SharedVariable) sharedVector3);
        variable = this.behaviorTree.GetVariable(AIConfigData.SkillTargetPos);
      }
      this.variableDict[AIConfigData.SkillTargetPos] = variable;
    }
    if (variable is SharedVector3 sharedVector3_1)
      sharedVector3_1.Value = pos;
    else
      LogManager.LogError($"Dont Find variable=>{this.Shared_SkillTargetPos},behavior={this.behaviorTree.gameObject.name}");
  }

  public Vector3 GetSkillTargetPos()
  {
    if (this.variableDict == null)
      this.variableDict = new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue(AIConfigData.SkillTargetPos, out variable))
    {
      variable = this.behaviorTree.GetVariable(AIConfigData.SkillTargetPos);
      this.variableDict[AIConfigData.SkillTargetPos] = variable;
    }
    if (variable is SharedVector3 sharedVector3)
      return sharedVector3.Value;
    LogManager.LogError($"Dont Find variable=>{this.Shared_SkillTargetPos},behavior={this.behaviorTree.gameObject.name}");
    return new Vector3();
  }

  public void SetAttackTarget(BeUnit beUnit)
  {
    this.Shared_AttackTarget.Value = beUnit;
    if (!(bool) (UnityEngine.Object) this.behaviorTree)
      return;
    if (this.variableDict == null)
      this.variableDict = new Dictionary<string, SharedVariable>();
    SharedVariable variable1;
    if (!this.variableDict.TryGetValue("Shared_AttackTarget", out variable1) || variable1 == null)
    {
      variable1 = this.behaviorTree.GetVariable("Shared_AttackTarget");
      if (variable1 == null)
      {
        SharedBeUnit variable2 = new SharedBeUnit();
        variable2.SetValue((object) beUnit);
        this.behaviorTree.SetVariable("Shared_AttackTarget", (SharedVariable) variable2);
        variable1 = this.behaviorTree.GetVariable("Shared_AttackTarget");
        variable1.Name = "Shared_AttackTarget";
        variable1.Owner = (Behavior) this.behaviorTree;
        this.behaviorTree.DirtyVariable((SharedVariable) variable2);
      }
      this.variableDict["Shared_AttackTarget"] = variable1;
    }
    if (variable1 is SharedBeUnit sharedBeUnit)
      sharedBeUnit.Value = beUnit;
    else
      LogManager.LogError($"Dont Find variable=>{this.Shared_AttackTarget},behavior={this.behaviorTree.gameObject.name}");
  }

  public BeUnit GetAttackTarget()
  {
    this.variableDict = this.variableDict ?? new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue("Shared_AttackTarget", out variable))
    {
      variable = this.behaviorTree.GetVariable("Shared_AttackTarget");
      this.variableDict["Shared_AttackTarget"] = variable;
    }
    return variable is SharedBeUnit sharedBeUnit ? sharedBeUnit.Value : (BeUnit) null;
  }

  public void SetTargetEntity(EntityUnit entityUnit)
  {
    if (entityUnit == null || (UnityEngine.Object) entityUnit.beObject == (UnityEngine.Object) null || this.Shared_TargetEntity == null)
      return;
    this.Shared_TargetEntity.Value = entityUnit.beObject.gameObject;
    if ((UnityEngine.Object) this.behaviorTree == (UnityEngine.Object) null)
      return;
    if (this.variableDict == null)
      this.variableDict = new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue("Shared_TargetEntity", out variable))
    {
      variable = this.behaviorTree.GetVariable("Shared_TargetEntity");
      if (variable == null)
      {
        SharedGameObject sharedGameObject = new SharedGameObject();
        sharedGameObject.SetValue((object) entityUnit.beObject.gameObject);
        this.behaviorTree.SetVariable("Shared_TargetEntity", (SharedVariable) sharedGameObject);
        variable = this.behaviorTree.GetVariable("Shared_TargetEntity");
      }
      this.variableDict["Shared_TargetEntity"] = variable;
    }
    if (variable is SharedGameObject sharedGameObject1)
      sharedGameObject1.Value = entityUnit.beObject.gameObject;
    else
      LogManager.LogError("Dont Find variable=>Shared_TargetEntity,behavior=" + (this.behaviorTree.gameObject?.name ?? "Unknown"));
  }

  public GameObject GetTargetEntity()
  {
    this.variableDict = this.variableDict ?? new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue("Shared_TargetEntity", out variable))
    {
      variable = this.behaviorTree.GetVariable("Shared_TargetEntity");
      this.variableDict["Shared_TargetEntity"] = variable;
    }
    return variable is SharedGameObject sharedGameObject ? sharedGameObject.Value : (GameObject) null;
  }

  public void SetTargetObject(GameObject gameObject)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null || this.Shared_GameObject == null)
      return;
    this.Shared_GameObject = (SharedGameObject) gameObject;
    if ((UnityEngine.Object) this.behaviorTree == (UnityEngine.Object) null)
      return;
    if (this.variableDict == null)
      this.variableDict = new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue("Shared_GameObject", out variable))
    {
      variable = this.behaviorTree.GetVariable("Shared_GameObject");
      if (variable == null)
      {
        SharedGameObject sharedGameObject = new SharedGameObject();
        sharedGameObject.SetValue((object) gameObject);
        this.behaviorTree.SetVariable("Shared_GameObject", (SharedVariable) sharedGameObject);
        variable = this.behaviorTree.GetVariable("Shared_GameObject");
      }
      this.variableDict["Shared_GameObject"] = variable;
    }
    if (variable is SharedGameObject sharedGameObject1)
      sharedGameObject1.Value = gameObject;
    else
      LogManager.LogError("Dont Find variable=>Shared_GameObject,behavior=" + (this.behaviorTree.gameObject?.name ?? "Unknown"));
  }

  public GameObject GetTargetGameObject()
  {
    this.variableDict = this.variableDict ?? new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue("Shared_GameObject", out variable))
    {
      variable = this.behaviorTree.GetVariable("Shared_GameObject");
      this.variableDict["Shared_GameObject"] = variable;
    }
    return variable is SharedGameObject sharedGameObject ? sharedGameObject.Value : (GameObject) null;
  }

  public void SetCompBool(bool compBool)
  {
    this.Shared_CompBool.Value = compBool;
    if (!(bool) (UnityEngine.Object) this.behaviorTree)
      return;
    if (this.variableDict == null)
      this.variableDict = new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue("Shared_CompBool", out variable))
    {
      variable = this.behaviorTree.GetVariable("Shared_CompBool");
      if (variable == null)
      {
        SharedBool sharedBool = new SharedBool();
        sharedBool.SetValue((object) compBool);
        this.behaviorTree.SetVariable("Shared_CompBool", (SharedVariable) sharedBool);
        variable = this.behaviorTree.GetVariable("Shared_CompBool");
      }
      this.variableDict["Shared_CompBool"] = variable;
    }
    if (variable is SharedBool sharedBool1)
      sharedBool1.Value = compBool;
    else
      LogManager.LogError($"Dont Find variable=>{this.Shared_CompBool},behavior={this.behaviorTree.gameObject.name}");
  }

  public bool GetCompBool()
  {
    if (this.variableDict == null)
      this.variableDict = new Dictionary<string, SharedVariable>();
    SharedVariable variable;
    if (!this.variableDict.TryGetValue("Shared_CompBool", out variable))
    {
      variable = this.behaviorTree.GetVariable("Shared_CompBool");
      this.variableDict["Shared_CompBool"] = variable;
    }
    return variable is SharedBool sharedBool && sharedBool.Value;
  }

  public void ResetConfig()
  {
    this.targetTether = (TetherPoint) null;
    this.curentTether = (TetherPoint) null;
    this.Shared_TargetEntity = (SharedGameObject) null;
    this.Shared_CompBool = (SharedBool) null;
    this.evaCurveKeyList?.Clear();
    this.variableDict?.Clear();
    this.SetAttackTarget((BeUnit) null);
    this.SetSkillTargetPos(Vector3.zero);
  }

  public void CopyFrom(AIConfigData other)
  {
    if (other == null)
      return;
    this.jumpHeight = other.jumpHeight;
    this.parabolaHeight = other.parabolaHeight;
    this.parabolaGravity = other.parabolaGravity;
    this.rotationSpeed = other.rotationSpeed;
    this.idealRangeMin = other.idealRangeMin;
    this.idealRangeMax = other.idealRangeMax;
    this.targetTether = other.targetTether;
    this.curentTether = other.curentTether;
    this.canLink = other.canLink;
    this.evaCurveKeyList = other.evaCurveKeyList == null ? (List<int>) null : new List<int>((IEnumerable<int>) other.evaCurveKeyList);
    this.CopySharedVariable<SharedBeUnit>(ref this.Shared_AttackTarget, other.Shared_AttackTarget);
    this.CopySharedVariable<SharedGameObject>(ref this.Shared_ThreatTarget, other.Shared_ThreatTarget);
    this.CopySharedVariable<SharedVector3>(ref this.Shared_SkillTargetPos, other.Shared_SkillTargetPos);
    this.CopySharedVariable<SharedGameObject>(ref this.Shared_TargetEntity, other.Shared_TargetEntity);
    this.CopySharedVariable<SharedBool>(ref this.Shared_CompBool, other.Shared_CompBool);
    this.CopySharedVariable<SharedInt>(ref this.Shared_IntVal1, other.Shared_IntVal1);
  }

  private void CopySharedVariable<T>(ref T current, T other) where T : SharedVariable, new()
  {
    if ((object) other == null)
    {
      current = default (T);
    }
    else
    {
      if ((object) current == null)
        current = new T();
      current.SetValue(other.GetValue());
    }
  }
}
