// Decompiled with JetBrains decompiler
// Type: BeatBackEnemyComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Movement;
using TPSData;
using UnityEngine;

#nullable disable
public class BeatBackEnemyComponent : EntityComponentBase
{
  public ICommonBeUnitList InputBeUnitList;
  public SharedPFloat range;
  public SharedPBool bBeatBack;
  public BeatBackEnemyComponent.BackDir dir;
  public SharedPVector3 R_Dir;
  public SharedPVector3 T_Position;
  public SharedPInt LifeTime;
  public MyLayerMask StopLayers;
  public MyLayerMask StuckButNotStopLayers;
  public SharedPBool m_NotStickOnGround;

  public override void EditorInit()
  {
    this.range = SharedPFloat.Acquire();
    this.bBeatBack = SharedPBool.Acquire();
    this.dir = BeatBackEnemyComponent.BackDir.自定义方向;
    this.R_Dir = SharedPVector3.Acquire();
    this.T_Position = SharedPVector3.Acquire();
    this.LifeTime = SharedPInt.Acquire();
    this.m_NotStickOnGround = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.InputBeUnitList?.SafeSetReferenceID(uid);
    this.range?.SafeSetReferenceID(uid);
    this.bBeatBack?.SafeSetReferenceID(uid);
    this.R_Dir?.SafeSetReferenceID(uid);
    this.T_Position?.SafeSetReferenceID(uid);
    this.LifeTime?.SafeSetReferenceID(uid);
    this.m_NotStickOnGround?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BeatBackEnemyComponent backEnemyComponent = ReferencePool.Acquire<BeatBackEnemyComponent>();
    backEnemyComponent.InputBeUnitList = this.InputBeUnitList?.Copy();
    backEnemyComponent.range = this.range?.Copy();
    backEnemyComponent.bBeatBack = this.bBeatBack?.Copy();
    backEnemyComponent.dir = this.dir;
    backEnemyComponent.R_Dir = this.R_Dir?.Copy();
    backEnemyComponent.T_Position = this.T_Position?.Copy();
    backEnemyComponent.LifeTime = this.LifeTime?.Copy();
    backEnemyComponent.StopLayers = this.StopLayers;
    backEnemyComponent.StuckButNotStopLayers = this.StuckButNotStopLayers;
    backEnemyComponent.m_NotStickOnGround = this.m_NotStickOnGround?.Copy();
    return (IComponent) backEnemyComponent;
  }

  public override void Clear()
  {
    ICommonBeUnitList inputBeUnitList = this.InputBeUnitList;
    if (inputBeUnitList != null)
      ((IReference) inputBeUnitList).Release();
    SharedPFloat range = this.range;
    if (range != null)
      ((IReference) range).Release();
    SharedPBool bBeatBack = this.bBeatBack;
    if (bBeatBack != null)
      ((IReference) bBeatBack).Release();
    SharedPVector3 rDir = this.R_Dir;
    if (rDir != null)
      ((IReference) rDir).Release();
    SharedPVector3 tPosition = this.T_Position;
    if (tPosition != null)
      ((IReference) tPosition).Release();
    SharedPInt lifeTime = this.LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPBool notStickOnGround = this.m_NotStickOnGround;
    if (notStickOnGround == null)
      return;
    ((IReference) notStickOnGround).Release();
  }

  public override bool OnEnter()
  {
    List<BeUnit> list = IPool<BeUnit>.Get();
    ICommonBeUnitList inputBeUnitList = this.InputBeUnitList;
    if ((inputBeUnitList != null ? (inputBeUnitList.Invoke(ref list) ? 1 : 0) : 0) != 0)
    {
      SharedPFloat range = this.range;
      float rangeValue = range != null ? range.Value : 0.0f;
      if (list == null)
        return false;
      foreach (BeUnit beUnit1 in list)
      {
        if (beUnit1 != null && !beUnit1.HasState(StateFlag.DontBeBeatBack) && !((Object) beUnit1.beObject == (Object) null) && !((Object) beUnit1.beObject.HurtBox == (Object) null))
        {
          if (beUnit1 is InteractiveUnit beUnit2)
            this.BeatbackInteractiveUnit(beUnit2, rangeValue);
          else
            this.BeatbackEnemy(beUnit1, rangeValue);
        }
      }
    }
    IPool<BeUnit>.Release(list);
    return base.OnEnter();
  }

  private void BeatbackInteractiveUnit(InteractiveUnit beUnit, float rangeValue)
  {
    Vector3 position = beUnit.beObject.transform.position;
    Vector3 vector3_1 = Vector3.zero;
    if (this.dir == BeatBackEnemyComponent.BackDir.相对实体方向)
      vector3_1 = position - this.m_Entity.beObject.gameObject.transform.position;
    else if (this.dir == BeatBackEnemyComponent.BackDir.自定义方向)
    {
      SharedPVector3 rDir = this.R_Dir;
      vector3_1 = rDir != null ? rDir.Value : position - this.m_Entity.OriginalCreator.beObject.gameObject.transform.position;
    }
    else if (this.dir == BeatBackEnemyComponent.BackDir.相对角色方向)
      vector3_1 = position - this.m_Entity.OriginalCreator.beObject.gameObject.transform.position;
    Vector3 normalized = vector3_1.normalized;
    SharedPInt lifeTime = this.LifeTime;
    if (lifeTime == null)
    {
      double deltaTime = (double) Time.deltaTime;
    }
    else
    {
      int num1 = lifeTime.Value;
    }
    SharedPBool notStickOnGround = this.m_NotStickOnGround;
    if (notStickOnGround != null)
    {
      int num2 = notStickOnGround.Value ? 1 : 0;
    }
    Vector3 vector3_2 = (this.bBeatBack.Value ? -normalized : normalized) * rangeValue;
    Vector3 vector3_3 = (this.bBeatBack.Value ? -normalized : normalized) * rangeValue + position;
    if (this.dir == BeatBackEnemyComponent.BackDir.指定位置)
    {
      if (this.T_Position == null)
      {
        LogManager.LogError("[击退]  指定位置 T_Position == null");
      }
      else
      {
        Vector3 vector3_4 = this.T_Position.Value - beUnit.beObject.gameObject.transform.position;
      }
    }
    Debug.DrawLine(position, vector3_3, Color.black, 5f, false);
    beUnit.BeatBack(vector3_3);
  }

  private void BeatbackEnemy(BeUnit beUnit, float rangeValue)
  {
    if (!(beUnit is EnemyUnit enemyUnit) || enemyUnit.Camp != CampType.Enemy)
      return;
    Vector3 position = enemyUnit.beObject.transform.position;
    Vector3 vector3_1;
    switch (this.dir)
    {
      case BeatBackEnemyComponent.BackDir.自定义方向:
        Vector3 vector3_2;
        if (this.m_Entity.OriginalCreator == null || !((Object) this.m_Entity.OriginalCreator.beObject != (Object) null))
        {
          vector3_2 = position - this.m_Entity.beObject.gameObject.transform.position;
        }
        else
        {
          SharedPVector3 rDir = this.R_Dir;
          vector3_2 = rDir != null ? rDir.Value : position - this.m_Entity.OriginalCreator.beObject.gameObject.transform.position;
        }
        vector3_1 = vector3_2;
        break;
      case BeatBackEnemyComponent.BackDir.相对角色方向:
        vector3_1 = this.m_Entity.OriginalCreator == null || !((Object) this.m_Entity.OriginalCreator.beObject != (Object) null) ? position - this.m_Entity.beObject.gameObject.transform.position : position - this.m_Entity.OriginalCreator.beObject.gameObject.transform.position;
        break;
      case BeatBackEnemyComponent.BackDir.相对实体方向:
        vector3_1 = position - this.m_Entity.beObject.gameObject.transform.position;
        break;
      default:
        vector3_1 = Vector3.zero;
        break;
    }
    Vector3 normalized = vector3_1.normalized;
    SharedPInt lifeTime = this.LifeTime;
    int num = lifeTime != null ? lifeTime.Value : (int) ((double) Time.deltaTime * 1000.0);
    SharedPBool notStickOnGround = this.m_NotStickOnGround;
    bool flag = (notStickOnGround != null ? (notStickOnGround.Value ? 1 : 0) : 0) == 0;
    Vector3 vector3_3 = (this.bBeatBack.Value ? -normalized : normalized) * rangeValue;
    if (this.dir == BeatBackEnemyComponent.BackDir.指定位置)
    {
      if (this.T_Position == null)
        LogManager.LogError("[击退]  指定位置 T_Position == null");
      else
        vector3_3 = this.T_Position.Value - enemyUnit.beObject.gameObject.transform.position;
    }
    Vector3 end = (this.bBeatBack.Value ? -normalized : normalized) * rangeValue + position;
    Debug.DrawLine(position, end, Color.black, 5f, false);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAIUnit, MoveData>("GameEventEnemyMove", (BeAIUnit) enemyUnit, new MoveData()
    {
      direction = vector3_3,
      lifeTime = num,
      stop = (LayerMask) (int) this.StopLayers,
      stuck = (LayerMask) (int) this.StuckButNotStopLayers,
      stickOnGround = flag,
      Priority = 1
    });
  }

  public enum BackDir : byte
  {
    自定义方向,
    相对角色方向,
    指定位置,
    相对实体方向,
  }
}
