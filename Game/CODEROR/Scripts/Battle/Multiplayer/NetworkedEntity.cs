// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.NetworkedEntity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class NetworkedEntity
{
  private static Dictionary<BeUnit, NetworkedEntity> dic = new Dictionary<BeUnit, NetworkedEntity>();
  public readonly CODEROR.Scripts.Battle.Multiplayer.AsyncObj<GameObject> AsyncObj = new CODEROR.Scripts.Battle.Multiplayer.AsyncObj<GameObject>();
  private AnimatorMonitor animatorMonitor;
  private Action<GameObject> onInitCallBack;
  private Action<GameObject> onDestroyCallBack;
  public Dictionary<AttributeType, float> SharedAttributes = new Dictionary<AttributeType, float>();

  public int NetworkedId { private set; get; }

  public static NetworkedEntity GetNetworkedEntity(BeUnit unit) => NetworkedEntity.dic[unit];

  public BeUnit unit { get; }

  public NetworkedEntityStatus status { get; }

  private NetworkedAIAgent aiAgent { get; set; }

  public NetworkedEntity(int id, BeUnit unit)
  {
    this.NetworkedId = id;
    NetworkedEntity.dic[unit] = this;
    this.unit = unit;
    this.Init();
    this.AfterInit();
    this.status = new NetworkedEntityStatus();
    this.InitHp();
  }

  public void OnInitCB(Action<GameObject> foo) => this.onInitCallBack = foo;

  public void OnDestroyCB(Action<GameObject> foo) => this.onDestroyCallBack = foo;

  private async void AfterInit()
  {
    GameObject gameObject = await this.AsyncObj.UntilLoadVal();
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    Action<GameObject> onInitCallBack = this.onInitCallBack;
    if (onInitCallBack == null)
      return;
    onInitCallBack(gameObject);
  }

  private async void AfterDestroy()
  {
    GameObject gameObject = await this.AsyncObj.UntilLoadVal();
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    Action<GameObject> onDestroyCallBack = this.onDestroyCallBack;
    if (onDestroyCallBack == null)
      return;
    onDestroyCallBack(gameObject);
  }

  public async void Init()
  {
    if (!await this.AsyncObj.UntilLoadOk() || this.unit == null || (UnityEngine.Object) this.unit.beObject == (UnityEngine.Object) null)
      return;
    this.animatorMonitor = this.unit.beObject.GetComponent<AnimatorMonitor>();
    if (!((UnityEngine.Object) this.animatorMonitor != (UnityEngine.Object) null))
      return;
    this.aiAgent = new NetworkedAIAgent(this.NetworkedId, this.unit, this.animatorMonitor);
  }

  public async void UpdatePos(Vector3 dest, Vector3 curPos, Vector3 rot, float speed)
  {
    if ((UnityEngine.Object) await this.AsyncObj.UntilLoadVal() == (UnityEngine.Object) null || this.aiAgent == null)
      return;
    if (curPos != Vector3.zero && !curPos.IsNaN())
      this.aiAgent.OnReceiveCurNetPos(curPos);
    if (dest != Vector3.zero && !dest.IsNaN())
      this.aiAgent.SetDestination(dest, speed);
    if (!(rot != Vector3.zero) || rot.IsNaN())
      return;
    this.aiAgent.SetDestRotation(rot);
  }

  public void OnUpdate()
  {
    if (this.unit == null || !(this.unit is EnemyUnit) || RoomManagerDemo.IsAiOnThisMachine(this.NetworkedId))
      return;
    this.aiAgent?.UpdatePosition();
    this.aiAgent?.UpdateRotation();
    this.aiAgent?.UpdateDest();
    this.aiAgent?.UpdateAnimation();
  }

  private void InitHp()
  {
    this.status.hp = (int) this.unit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false);
  }

  public void SetSharedAttribute(AttributeType type, float v) => this.SharedAttributes[type] = v;

  public void SetMaxHp(int v)
  {
    if (this.unit is EntityUnit)
      return;
    this.unit.SetAttrValue(AttributeType.MaxHp, (float) v);
    this.unit.AddLuaDirty(LuaDirty.Hp);
  }

  public void SetHp(int v)
  {
    this.status.hp = v;
    if (this.unit is EntityUnit)
      return;
    this.unit.SetAttrValue(AttributeType.CurHp, (float) this.status.hp);
    this.unit.AddLuaDirty(LuaDirty.Hp);
    if (this.status.hp <= 0)
    {
      if (this.unit is CharacterUnit)
        return;
      this.SetDead();
    }
    else
      this.unit.ServerMarkDead = false;
  }

  public void SetHpByDelta(int delta)
  {
    this.status.hp += delta;
    if (this.unit is EntityUnit)
      return;
    this.unit.SetAttrValue(AttributeType.CurHp, (float) this.status.hp);
    this.unit.AddLuaDirty(LuaDirty.Hp);
    if (this.status.hp > 0 || this.unit is CharacterUnit)
      return;
    this.SetDead();
  }

  public void StopBehaviorTree()
  {
    Singleton<NetworkedBehaviorTreeManager>.GetInstance().RmNetworkedBehaviorTree(this.NetworkedId);
    Singleton<NetworkedBehaviorTreeManager>.GetInstance().Stop(this.NetworkedId);
  }

  public void SetDead()
  {
    this.unit.ServerMarkDead = true;
    this.StopBehaviorTree();
  }

  public void OnDestroy()
  {
    this.onInitCallBack = (Action<GameObject>) null;
    this.AfterDestroy();
    this.unit.OnDestroy();
    if (this.unit is EntityUnit unit)
    {
      unit.DestroyProgress(DestroyType.All, 0, 0.0f);
      Singleton<EntityManager>.instance.RemoveUnit(unit);
    }
    EntityExtension.HideEntityWithLoading(this.unit.UID);
  }
}
