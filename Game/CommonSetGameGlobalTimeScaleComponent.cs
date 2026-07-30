// Decompiled with JetBrains decompiler
// Type: CommonSetGameGlobalTimeScaleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using MEC;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonSetGameGlobalTimeScaleComponent : CommonComponentBase
{
  public AnimationCurve Curve;
  public SharedPFloat Duration;
  public SharedPFloat Speed;
  public SharedPBool CharacterIgnore;
  private CoroutineHandle _timer;
  private float _curveTime;
  private float _curveAmount;

  public override void EditorInit()
  {
    this.Curve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
    this.Duration = SharedPFloat.Acquire();
    this.Speed = SharedPFloat.Acquire();
    this.CharacterIgnore = SharedPBool.Acquire();
    this.Curve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  }

  public override void OnAwake(int uid)
  {
    this.Duration?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.CharacterIgnore?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetGameGlobalTimeScaleComponent timeScaleComponent = ReferencePool.Acquire<CommonSetGameGlobalTimeScaleComponent>();
    timeScaleComponent.Curve = this.Curve;
    timeScaleComponent.Duration = this.Duration?.Copy();
    timeScaleComponent.Speed = this.Speed?.Copy();
    timeScaleComponent.CharacterIgnore = this.CharacterIgnore?.Copy();
    return (IComponent) timeScaleComponent;
  }

  public override void Clear()
  {
    SharedPFloat duration = this.Duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPBool characterIgnore = this.CharacterIgnore;
    if (characterIgnore == null)
      return;
    ((IReference) characterIgnore).Release();
  }

  public override bool OnEnter()
  {
    SharedPFloat duration = this.Duration;
    float timeframe = duration != null ? duration.Value : 1f;
    SharedPFloat speed1 = this.Speed;
    float speed = (float) (speed1 != null ? (double) speed1.Value : 1.0);
    this._curveAmount = this.Curve.Evaluate(this._curveTime);
    this._timer = Timing.CallPeriodically(timeframe, 0.0f, new Action(ONUpdate));
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
      {
        SharedPBool characterIgnore1 = this.CharacterIgnore;
        characterUnit.IgnoreGlobalTimeScale = characterIgnore1 != null && characterIgnore1.Value;
        SharedPBool characterIgnore2 = this.CharacterIgnore;
        characterUnit.SystemIgnoreGlobalTimeScale = characterIgnore2 != null && characterIgnore2.Value;
      }
    }
    if (!GameGlobalManager.HasPauseFlag())
      GameGlobalManager.GlobalTimeScale = this._curveAmount;
    return true;

    void ONUpdate()
    {
      this._curveTime += Time.deltaTime * speed;
      this._curveAmount = this.Curve.Evaluate(this._curveTime);
      GameGlobalManager.GlobalTimeScale = this._curveAmount;
    }
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timer);
    GameGlobalManager.GlobalTimeScale = 1f;
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      SharedPBool characterIgnore = this.CharacterIgnore;
      if ((characterIgnore != null ? (characterIgnore.Value ? 1 : 0) : 0) != 0)
      {
        foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
        {
          characterUnit.IgnoreGlobalTimeScale = false;
          characterUnit.SystemIgnoreGlobalTimeScale = false;
        }
      }
    }
    return true;
  }
}
