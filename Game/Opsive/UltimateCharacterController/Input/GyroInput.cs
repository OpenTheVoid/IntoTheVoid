// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.GyroInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Input;

public class GyroInput
{
  public static float speedX = 40f;
  public static float speedY = 48f;
  public static float Limit = 100f;
  public static float ValidateHorizonBigInput = 10f;
  public static float ValidateHorizonSmallInput = 2f;
  public static bool OpenLog = false;
  private int verticalScale = 1;
  private int gyroSensitive;
  private int gyroSensitiveFocus;
  private int gyroSensitiveSniperFocus2half;
  private int gyroSensitiveSniperFocus3;
  private int gyroSensitiveSniperFocus4;
  private int gyroSensitiveSniperFocus6;
  private int gyroFireSensitive;
  private int gyroFireSensitiveFocus;
  private int gyroFireSensitiveSniperFocus2half;
  private int gyroFireSensitiveSniperFocus3;
  private int gyroFireSensitiveSniperFocus4;
  private int gyroFireSensitiveSniperFocus6;
  private int gyroFlagH = 1;
  private int gyroFlagV = 1;
  private bool _open;
  private GyroInput.IGyroInputMove lastMove = (GyroInput.IGyroInputMove) new GyroInput.SmallMove();
  private GyroInput.InputState state;
  private List<GameSettingManager.GameSettingFieldObserver> observers;

  private void Log(string msg)
  {
    if (!GyroInput.OpenLog)
      return;
    Debug.Log((object) msg);
  }

  private Vector3 GetMoveEuler(Vector3 deltaEuler) => deltaEuler;

  public GyroInput() => this.Init();

  public void Init()
  {
    if (this.observers == null)
      this.observers = IPool<GameSettingManager.GameSettingFieldObserver>.Get();
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 17, (Action<object>) (value => this.InitOpen((bool) value))));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 32 /*0x20*/, (Action<object>) (value => this.verticalScale = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 26, (Action<object>) (value => this.gyroFireSensitive = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 27, (Action<object>) (value => this.gyroFireSensitiveFocus = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 28, (Action<object>) (value => this.gyroFireSensitiveSniperFocus2half = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 29, (Action<object>) (value => this.gyroFireSensitiveSniperFocus3 = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 29, (Action<object>) (value => this.gyroFireSensitiveSniperFocus4 = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 31 /*0x1F*/, (Action<object>) (value => this.gyroFireSensitiveSniperFocus6 = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 20, (Action<object>) (value => this.gyroSensitive = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 21, (Action<object>) (value => this.gyroSensitiveFocus = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 22, (Action<object>) (value => this.gyroSensitiveSniperFocus2half = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 23, (Action<object>) (value => this.gyroSensitiveSniperFocus3 = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 24, (Action<object>) (value => this.gyroSensitiveSniperFocus4 = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 25, (Action<object>) (value => this.gyroSensitiveSniperFocus6 = (int) value)));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 18, (Action<object>) (value =>
    {
      if ((bool) value)
        this.gyroFlagH = -1;
      else
        this.gyroFlagH = 1;
    })));
    this.observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Control, 19, (Action<object>) (value =>
    {
      if ((bool) value)
        this.gyroFlagV = -1;
      else
        this.gyroFlagV = 1;
    })));
  }

  public void Dispose()
  {
    if (this.observers == null)
      return;
    foreach (GameSettingManager.GameSettingFieldObserver observer in this.observers)
      observer?.Release();
    IPool<GameSettingManager.GameSettingFieldObserver>.Release(this.observers);
    this.observers = (List<GameSettingManager.GameSettingFieldObserver>) null;
  }

  private void InitOpen(bool open)
  {
    this._open = open;
    this.lastMove = (GyroInput.IGyroInputMove) new GyroInput.SmallMove();
    UnityEngine.Input.gyro.enabled = open;
  }

  private float ClampAngle(float angle)
  {
    angle = Mathf.Repeat(angle + 180f, 360f) - 180f;
    return angle;
  }

  private int GetFactor()
  {
    TeamUnit teamUnit = Singleton<TeamManager>.instance.TeamUnit;
    if (teamUnit == null)
      return this.gyroSensitive;
    bool flag1 = teamUnit.HasFlag(TeamStateFlag.FocusState);
    bool flag2 = teamUnit.HasFlag(TeamStateFlag.Fire);
    if (!flag2 && !flag1)
      return this.gyroSensitive;
    if (flag2 && !flag1)
      return this.gyroFireSensitive;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if ((character != null ? (character.WeaponIsSniper ? 1 : 0) : 0) == 0)
      return !flag2 ? this.gyroSensitiveFocus : this.gyroFireSensitiveFocus;
    float attrValue = character.GetAttrValue(AttributeType.OpticalMagnification, AttributeStateType.Final, false);
    if ((double) attrValue <= 3.0)
    {
      if ((double) attrValue != 2.5)
      {
        if ((double) attrValue == 3.0)
          return !flag2 ? this.gyroSensitiveSniperFocus3 : this.gyroFireSensitiveSniperFocus3;
      }
      else
        return !flag2 ? this.gyroSensitiveSniperFocus2half : this.gyroFireSensitiveSniperFocus2half;
    }
    else if ((double) attrValue != 4.0)
    {
      if ((double) attrValue == 6.0)
        return !flag2 ? this.gyroSensitiveSniperFocus6 : this.gyroFireSensitiveSniperFocus6;
    }
    else
      return !flag2 ? this.gyroSensitiveSniperFocus4 : this.gyroFireSensitiveSniperFocus4;
    LogManager.LogError($"@策划 GyroInput：未实现倍镜类型 {attrValue}倍镜, weaponID{character.WeaponID}");
    return !flag2 ? this.gyroSensitiveSniperFocus4 : this.gyroFireSensitiveSniperFocus4;
  }

  public void TakeEffect(ref Vector2 input)
  {
    if (!this._open)
      return;
    Vector3 rotationRateUnbiased = UnityEngine.Input.gyro.rotationRateUnbiased;
    int factor = this.GetFactor();
    float x = (float) ((double) this.gyroFlagH * -(double) rotationRateUnbiased.y / 10.0 * (double) GyroInput.speedX * 5.0 * (double) factor / 100.0);
    float y = (float) ((double) this.gyroFlagV * (double) rotationRateUnbiased.x / 10.0 * (double) GyroInput.speedY * (double) factor / 100.0 * (double) this.verticalScale / 100.0);
    input += new Vector2(x, y);
  }

  private interface IGyroInputMove
  {
    static GyroInput.IGyroInputMove GetMoveData(Vector3 deltaEuler)
    {
      GyroInput.IGyroInputMove moveData = (GyroInput.IGyroInputMove) null;
      if ((double) Mathf.Abs(deltaEuler.z) > (double) GyroInput.ValidateHorizonBigInput)
      {
        moveData = (GyroInput.IGyroInputMove) new GyroInput.BigMove(deltaEuler);
      }
      else
      {
        GyroInput.SmallMove smallMove = new GyroInput.SmallMove(deltaEuler);
        if ((double) Mathf.Abs(deltaEuler.z) < (double) GyroInput.ValidateHorizonSmallInput)
        {
          smallMove.VerySmall = true;
          moveData = (GyroInput.IGyroInputMove) smallMove;
        }
      }
      return moveData;
    }
  }

  private struct SmallMove(Vector3 euler) : GyroInput.IGyroInputMove
  {
    public Vector3 Euler = euler;
    public bool VerySmall = false;
  }

  private struct BigMove(Vector3 euler) : GyroInput.IGyroInputMove
  {
    public Vector3 Euler = euler;
    public bool ShouldWaitForNextFrame = false;
  }

  private enum InputState
  {
    Small,
    WaitForNextFrame,
    Big,
  }
}
