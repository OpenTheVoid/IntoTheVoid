// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventEnemyAddFalterBuff
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework.Pool;
using MEC;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using TPS.RunTime.Movement;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventEnemyAddFalterBuff : IGameEvent
{
  private EnemyUnit _enemyUnit;
  private List<GameObject> pointObj;
  private CoroutineHandle _beatBackAnim;
  private CoroutineHandle _updateHandle;
  private int _allFrame;
  private int _deadFalterFrame;
  private int _curFrame;
  private int _curDeadFrame;
  private float[] _falterArray;
  private float[] _deadFalterArray;
  private float _falterCd;
  private float _falterCostFrame;
  private float _deadFalterCostFrame;
  private float _falterTimer;
  private bool _inBeatBack;
  private bool _curState;
  private bool _inFalterCd;
  private bool _lastState;
  private float _lastResult;
  private bool _interrupte;
  private float _cachedFalterSum;
  private float _cachedDeadFalterSum;
  private const float LOG_THRESHOLD = 0.01f;
  private const float BEAT_BACK_INTERVAL = 0.3f;
  private const int DEFAULT_FRAME_RATE = 60;
  private const float MILLISECONDS_TO_SECONDS = 1000f;

  public override string GameEventTag => nameof (GameEventEnemyAddFalterBuff);

  public override bool AllowMultiple => false;

  public override void Init(BaseUnit baseUnit)
  {
    if (baseUnit == null)
    {
      LogManager.LogError("[GameEventEnemyAddFalterBuff] Init with null baseUnit");
    }
    else
    {
      this.target = baseUnit;
      this._enemyUnit = baseUnit as EnemyUnit;
      if (this._enemyUnit == null)
      {
        LogManager.LogError("[GameEventEnemyAddFalterBuff] baseUnit is not EnemyUnit");
      }
      else
      {
        this._lastResult = 0.0f;
        this.AddAudioDic(this._enemyUnit);
        this.InitFalterTimer();
        this.RegisterEvents();
      }
    }
  }

  private void RegisterEvents()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) this._enemyUnit, this.GameEventTag, new Action<DamageProcessInfo>(this.CalCostValue));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "InterrupteFalter", new Action(this.InterrupteFalter));
  }

  private void UnregisterEvents()
  {
    if (this._enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) this._enemyUnit, this.GameEventTag, new Action<DamageProcessInfo>(this.CalCostValue));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._enemyUnit, "InterrupteFalter", new Action(this.InterrupteFalter));
  }

  private void InterrupteFalter() => this._interrupte = true;

  public override void UnInit()
  {
    this.ResetValues();
    this.UnregisterEvents();
    this.KillAllCoroutines();
    this.ReleaseArrays();
    this._enemyUnit = (EnemyUnit) null;
    this.pointObj?.Clear();
    this.pointObj = (List<GameObject>) null;
  }

  private void ResetValues()
  {
    this._falterCostFrame = 0.0f;
    this._deadFalterCostFrame = 0.0f;
    this._curFrame = 0;
    this._curDeadFrame = 0;
    this._curState = false;
    this._inBeatBack = false;
    this._cachedFalterSum = 0.0f;
    this._cachedDeadFalterSum = 0.0f;
  }

  private void KillAllCoroutines()
  {
    Timing.KillCoroutines(this._beatBackAnim);
    Timing.KillCoroutines(this._updateHandle);
  }

  private void ReleaseArrays()
  {
    if (this._falterArray != null)
    {
      GameFramework.Pool.ArrayPool<float>.Shared.Return(this._falterArray, true);
      this._falterArray = (float[]) null;
    }
    if (this._deadFalterArray == null)
      return;
    GameFramework.Pool.ArrayPool<float>.Shared.Return(this._deadFalterArray, true);
    this._deadFalterArray = (float[]) null;
  }

  private void InitFalterTimer()
  {
    if (this._enemyUnit == null || this._enemyUnit.EnemyLevelSht == null)
    {
      LogManager.LogError("[GameEventEnemyAddFalterBuff] EnemyUnit or EnemyLevelSht is null");
    }
    else
    {
      this._falterTimer = this._enemyUnit.EnemyLevelSht.FalterTime / 1000f;
      float duration = this._enemyUnit.EnemyLevelSht.FalterClock / 1000f;
      float dieLimitTime = this.GetDieLimitTime();
      this.CalculateFrames(duration, dieLimitTime);
      this.ValidateFrameCount(duration);
      this.AllocateArrays();
      this._falterCd = this._enemyUnit.EnemyLevelSht.FalterCD / 1000f;
      this._updateHandle = Timing.CallContinuously((float) int.MaxValue, new Action(this.Update));
    }
  }

  private void CalculateFrames(float duration, float duration2)
  {
    if ((double) duration == 0.0)
      LogManager.LogError($"EnemyLevelSht.FalterClock == 0 id:{this._enemyUnit.ExcelID}");
    if ((double) duration2 == 0.0)
      LogManager.LogError($"GetDieLimitTime== 0  id:{this._enemyUnit.ExcelID}");
    int frameRate = GameEntry.Base.FrameRate;
    if (frameRate <= 0)
    {
      this._allFrame = (int) ((double) duration * 60.0);
      this._deadFalterFrame = Math.Max(1, (int) ((double) duration2 * 60.0));
    }
    else
    {
      this._allFrame = (int) ((double) duration * (double) frameRate);
      this._deadFalterFrame = Math.Max(1, (int) ((double) duration2 * (double) frameRate));
    }
  }

  private void ValidateFrameCount(float duration)
  {
    if (this._allFrame > 0)
      return;
    LogManager.LogError($"_enemyUnit.EnemyLevelSht.FalterClock <= 0 id：{this._enemyUnit.ExcelID} FalterClock：{this._enemyUnit.EnemyLevelSht.FalterClock} _allFrame:{this._allFrame} _deadFalterFrame{this._deadFalterFrame} GameEntry.Base.FrameRate{GameEntry.Base.FrameRate}");
    if ((double) duration <= 0.0)
    {
      this._allFrame = 60;
    }
    else
    {
      if (GameEntry.Base.FrameRate > 0)
        return;
      this._allFrame = (int) duration;
    }
  }

  private void AllocateArrays()
  {
    this._falterArray = GameFramework.Pool.ArrayPool<float>.Shared.Rent(this._allFrame);
    Array.Clear((Array) this._falterArray, 0, this._allFrame);
    this._deadFalterArray = GameFramework.Pool.ArrayPool<float>.Shared.Rent(this._deadFalterFrame);
    Array.Clear((Array) this._deadFalterArray, 0, this._deadFalterFrame);
    this._cachedFalterSum = 0.0f;
    this._cachedDeadFalterSum = 0.0f;
  }

  private float GetDieLimitTime()
  {
    float dieLimitTime = 0.48f;
    switch (this._enemyUnit.EnemyLevelSht.EnmType)
    {
      case EnmType.Elite:
      case EnmType.Epic:
        dieLimitTime = 0.48f;
        break;
    }
    return dieLimitTime;
  }

  private void Update()
  {
    if ((double) this._enemyUnit.TimeScale == 0.0)
      return;
    if (this.StopCondition())
    {
      Timing.KillCoroutines(this._updateHandle);
    }
    else
    {
      this.UpdateCalDeadFalter();
      this.UpdateFalterState();
      if (this._inFalterCd)
        this._falterCd = this.UpdateFalterCD(this._falterCd);
      else
        this.UpdateFalterValue();
    }
  }

  private void UpdateFalterState()
  {
    if (this._lastState == this._curState)
      return;
    if ((UnityEngine.Object) this._enemyUnit?.beObject != (UnityEngine.Object) null)
      this._enemyUnit.beObject.OnFalter(this._curState);
    this._lastState = this._curState;
  }

  private void UpdateFalterValue()
  {
    float attrValue = this._enemyUnit.GetAttrValue(AttributeType.MaxFalter, AttributeStateType.Final, false);
    if (this._curState)
    {
      this.HandleCurrentFalterState(attrValue);
    }
    else
    {
      float num = this.CalFalterValue();
      if ((double) Math.Abs(this._lastResult - num) < 0.0099999997764825821)
        return;
      this._lastResult = num;
      if ((double) num >= (double) attrValue)
        this.TriggerFalterState(attrValue);
      else
        this._enemyUnit.SetAttrValue(AttributeType.CurFalter, num);
    }
  }

  private void HandleCurrentFalterState(float maxFalter)
  {
    if (this._interrupte)
    {
      this.InterruptFalterState();
    }
    else
    {
      if (this.InFaltering(maxFalter))
        return;
      this.EndFalterState();
    }
  }

  private void InterruptFalterState()
  {
    this._curState = false;
    this._inFalterCd = true;
    this._interrupte = false;
    this.EndFalter();
    Timing.KillCoroutines(this._beatBackAnim);
  }

  private void EndFalterState()
  {
    this._curState = false;
    this._inFalterCd = true;
    this.EndFalter();
  }

  private void TriggerFalterState(float maxFalter)
  {
    this._curState = true;
    this._enemyUnit.SetAttrValue(AttributeType.CurFalter, maxFalter);
    this.BeginFalter();
    this.BeatBack();
  }

  private void UpdateCalDeadFalter()
  {
    ++this._curDeadFrame;
    this._curDeadFrame %= this._deadFalterFrame;
    float deadFalter = this._deadFalterArray[this._curDeadFrame];
    this._deadFalterArray[this._curDeadFrame] = this._deadFalterCostFrame;
    this._cachedDeadFalterSum += this._deadFalterCostFrame - deadFalter;
    if ((double) this._cachedDeadFalterSum < 0.0)
      this._cachedDeadFalterSum = 0.0f;
    this._deadFalterCostFrame = 0.0f;
    float cachedDeadFalterSum = this._cachedDeadFalterSum;
    if (this._enemyUnit == null)
      return;
    this._enemyUnit.RecordFalter(cachedDeadFalterSum);
  }

  private float CalFalterValue()
  {
    ++this._curFrame;
    this._curFrame %= this._allFrame;
    this.AddExtraFalterValue();
    float falter = this._falterArray[this._curFrame];
    this._falterArray[this._curFrame] = this._falterCostFrame;
    this._cachedFalterSum += this._falterCostFrame - falter;
    if ((double) this._cachedFalterSum < 0.0)
      this._cachedFalterSum = 0.0f;
    this._falterCostFrame = 0.0f;
    return this._cachedFalterSum;
  }

  private void AddExtraFalterValue()
  {
    float attrValue = this._enemyUnit.GetAttrValue(AttributeType.ExtraFalter, AttributeStateType.Final, false);
    this._falterCostFrame += attrValue;
    if ((double) attrValue == 0.0)
      return;
    this._enemyUnit.AddAttrValue(AttributeType.ExtraFalter, -attrValue);
  }

  private bool StopCondition()
  {
    return this._enemyUnit == null || (UnityEngine.Object) this._enemyUnit.beObject == (UnityEngine.Object) null;
  }

  private void BeginFalter()
  {
    this._falterCostFrame = 0.0f;
    this._curFrame = 0;
    this.NotifyFalterBegin();
    this.PlayFalterAudio();
  }

  private void NotifyFalterBegin()
  {
    DamageProcessInfo lastDamageInfo = this._enemyUnit?.LastDamageInfo;
    if (lastDamageInfo == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._enemyUnit, "OnBeginFalter");
    MultiplayerDamageReporter.EnemyFalterEvent((BeUnit) this._enemyUnit, 1);
    CharacterManager instance = Singleton<CharacterManager>.GetInstance();
    if (instance != null)
    {
      foreach (CharacterUnit enumerateAllUnit in instance.EnumerateAllUnits())
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) enumerateAllUnit, "OnEnemyBeginFalter");
        MultiplayerDamageReporter.EnemyFalterEvent((BeUnit) enumerateAllUnit, 3);
      }
    }
    if (!(lastDamageInfo.Attacker is CharacterUnit attacker))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("EnemyFalter", attacker.WeaponItemID, 0, 0, 0, 0);
  }

  private void EndFalter()
  {
    if (this._enemyUnit.LastDamageInfo != null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._enemyUnit, "OnFalterEnd");
    MultiplayerDamageReporter.EnemyFalterEvent((BeUnit) this._enemyUnit, 2);
  }

  private float UpdateFalterCD(float falterCd)
  {
    falterCd -= Time.deltaTime * this._enemyUnit.TimeScale;
    if ((double) falterCd <= 0.0)
      falterCd = this.EndFalterCd();
    return falterCd;
  }

  private float EndFalterCd()
  {
    this._falterTimer = this._enemyUnit.EnemyLevelSht.FalterTime / 1000f;
    double num = (double) this._enemyUnit.EnemyLevelSht.FalterCD / 1000.0;
    this._inFalterCd = false;
    this._falterCostFrame = 0.0f;
    this.ClearFalter();
    return (float) num;
  }

  private bool InFaltering(float maxFalter)
  {
    this._falterTimer -= Time.deltaTime * this._enemyUnit.TimeScale;
    if ((double) this._falterTimer <= 0.0)
    {
      this._enemyUnit.AddAttrValue(AttributeType.CurFalter, -this._enemyUnit.GetAttrValue(AttributeType.CurFalter, AttributeStateType.Final, false));
      return false;
    }
    this._enemyUnit.AddAttrValue(AttributeType.CurFalter, (float) -((double) maxFalter / (double) this._enemyUnit.EnemyLevelSht.FalterTime * 1000.0) * Time.deltaTime * this._enemyUnit.TimeScale);
    return true;
  }

  private void ClearFalter()
  {
    float attrValue = this._enemyUnit.GetAttrValue(AttributeType.ExtraFalter, AttributeStateType.Final, false);
    if ((double) attrValue != 0.0)
      this._enemyUnit.AddAttrValue(AttributeType.ExtraFalter, -attrValue);
    for (int index = 0; index < this._falterArray.Length; ++index)
      this._falterArray[index] = 0.0f;
    this._cachedFalterSum = 0.0f;
  }

  private void BeginBeatBack()
  {
    if (this._enemyUnit == null || this._enemyUnit.Invalid())
      return;
    BeUnit attacker = this._enemyUnit.LastDamageInfo?.Attacker;
    if (attacker == null || attacker.Invalid() || attacker == this._enemyUnit || !(this._enemyUnit.beObject.objectAsset is EnemyAsset objectAsset) || !objectAsset.lookAt)
      return;
    this._enemyUnit.beObject.transform.rotation = this.GetLookAtEuler(this._enemyUnit.beObject.transform, attacker.beObject.transform.position, true);
  }

  private Quaternion GetLookAtEuler(Transform originalObj, Vector3 targetPoint, bool lockY)
  {
    Vector3 vector3 = targetPoint - originalObj.position;
    if (lockY)
      vector3 = vector3.WithY(0.0f);
    return Quaternion.LookRotation(vector3);
  }

  private void BeatBack()
  {
    this.BeginBeatBack();
    if (this._inBeatBack)
      return;
    this._inBeatBack = true;
    if (this._enemyUnit == null || this._enemyUnit.Invalid())
    {
      this._inBeatBack = false;
    }
    else
    {
      DamageProcessInfo lastDamageInfo = this._enemyUnit.LastDamageInfo;
      if (lastDamageInfo == null)
      {
        this._inBeatBack = false;
      }
      else
      {
        BeUnit attacker = lastDamageInfo.Attacker;
        if (attacker == null)
          this._inBeatBack = false;
        else if ((UnityEngine.Object) this._enemyUnit.beObject.objectAsset == (UnityEngine.Object) null)
          this._inBeatBack = false;
        else if (!(this._enemyUnit.beObject.objectAsset is EnemyAsset objectAsset))
        {
          this._inBeatBack = false;
        }
        else
        {
          float hitBackDistance = objectAsset.hitBackDistance;
          if ((double) hitBackDistance == 0.0)
          {
            this._inBeatBack = false;
          }
          else
          {
            Timing.KillCoroutines(this._beatBackAnim);
            this._beatBackAnim = Timing.CallDelayed(this._falterTimer, (Action) (() => this._inBeatBack = false));
            Vector3 vector3_1 = (!((UnityEngine.Object) attacker.beObject != (UnityEngine.Object) null) ? -this._enemyUnit.beObject.transform.forward : this._enemyUnit.beObject.transform.position - attacker.beObject.transform.position).normalized * hitBackDistance;
            Vector3 vector3_2 = this._enemyUnit.beObject.transform.InverseTransformDirection(vector3_1.normalized);
            AnimatorMonitor cachedComponent = GameObjectExtensions.GetCachedComponent<AnimatorMonitor>(this._enemyUnit.beObject.gameObject);
            cachedComponent.SetBeHitHorizontalMovementParameter(vector3_2.x, 1f);
            cachedComponent.SetBeHitForwardMovementParameter(vector3_2.z, 1f);
            Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAIUnit, MoveData>("GameEventEnemyMove", (BeAIUnit) this._enemyUnit, new MoveData()
            {
              direction = vector3_1,
              lifeTime = (int) ((double) this._falterTimer * 1000.0),
              stop = (LayerMask) (1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject | 1 << LayerManager.Character),
              stuck = (LayerMask) (1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject | 1 << LayerManager.Character),
              stickOnGround = true,
              MoveByCurve = true,
              animationCurve = objectAsset.animationCurve,
              FromFalter = true,
              Priority = 0
            });
          }
        }
      }
    }
  }

  private void PlayFalterAudio()
  {
    if (this._enemyUnit == null || (UnityEngine.Object) this._enemyUnit.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this._enemyUnit.beObject.gameObject == (UnityEngine.Object) null)
      return;
    Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250233, this._enemyUnit.ExcelID, this._enemyUnit.beObject.gameObject);
    Singleton<AudioManager>.instance.PlayStopBeUnitVoice(61250281, this._enemyUnit.ExcelID, this._enemyUnit.beObject.gameObject);
    DamageProcessInfo lastDamageInfo = this._enemyUnit.LastDamageInfo;
    if (lastDamageInfo != null && lastDamageInfo.Attacker is CharacterUnit attacker && (UnityEngine.Object) attacker.beObject != (UnityEngine.Object) null && (bool) (UnityEngine.Object) attacker.beObject.gameObject)
    {
      if (lastDamageInfo.isShootSkill)
        Singleton<AudioManager>.instance.PlayHitFreezeVoice(61250252, attacker.ExcelID, attacker.beObject.gameObject);
      Singleton<AudioManager>.instance.PlayBeUnitVoice(61255011, attacker.ExcelID, attacker.beObject.gameObject);
    }
    if (this._enemyUnit.EnemySht != null && this._enemyUnit.EnemyLevelSht != null)
      Singleton<AudioManager>.instance.SetSwitch("enemy_material", this._enemyUnit.EnemyLevelSht.EnmMaterial.ToString(), this._enemyUnit.beObject.gameObject);
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250004, this._enemyUnit.ExcelID, this._enemyUnit.beObject.gameObject);
  }

  private void CalCostValue(DamageProcessInfo damageProcessInfo)
  {
    if ((double) damageProcessInfo.costHitPrice > 0.0)
    {
      float num = !damageProcessInfo.hitWeakness ? damageProcessInfo.costHitPrice : damageProcessInfo.costHitPrice * damageProcessInfo.falterAdd;
      this._falterCostFrame += num;
      this._deadFalterCostFrame += num;
    }
    if (GlobalConfig.instance.falterShoot)
    {
      this._falterCostFrame += 99999f;
      this._deadFalterCostFrame += 99999f;
    }
    if (!this._enemyUnit.IsDead)
      return;
    this.UpdateCalDeadFalter();
  }

  public static TPSData.PointType[] PointTypes => (TPSData.PointType[]) Enum.GetValues(typeof (TPSData.PointType));

  private void AddAudioDic(EnemyUnit enemyUnit)
  {
    this.pointObj = new List<GameObject>();
    foreach (TPSData.PointType pointType in GameEventEnemyAddFalterBuff.PointTypes)
    {
      GameObject pointGameObject = enemyUnit.beObject.GetPointGameObject(pointType);
      if ((UnityEngine.Object) pointGameObject != (UnityEngine.Object) null)
        this.pointObj.Add(pointGameObject);
    }
  }
}
