// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventPendulum
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventPendulum : IGameEvent
{
  private GameEventPendulum.State _state;
  private InteractiveUnit _interactiveUnit;
  private GameEventPendulum.PendulumData _data;
  private CoroutineHandle _updateHandle;
  private int _rotationDirection = 1;
  private float _currentAngle;
  private Transform RotatingObject;

  public override string GameEventTag => nameof (GameEventPendulum);

  public override bool AllowMultiple => false;

  public void SetState(GameEventPendulum.State state) => this._state = state;

  public void InitData(GameEventPendulum.PendulumData data) => this._data = data;

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this.RotatingObject == (UnityEngine.Object) null)
      this.RotatingObject = !this._data.RotatingSelf ? this._interactiveUnit.beObject.transform.Find(this._data.RotatingObjectName) : this._interactiveUnit.beObject.transform;
    if ((UnityEngine.Object) this.RotatingObject == (UnityEngine.Object) null)
    {
      LogManager.LogError($"未找到指定名称的旋转物体: isSelf{this._data.RotatingSelf} name:{this._data.RotatingObjectName}");
    }
    else
    {
      this._state = GameEventPendulum.State.Ready;
      this._updateHandle = Timing.CallContinuously((float) int.MaxValue, new Action(this.Update));
    }
  }

  public override void UnInit() => Timing.KillCoroutines(this._updateHandle);

  private void Update()
  {
    if (this._state != GameEventPendulum.State.Playing || !((UnityEngine.Object) this.RotatingObject != (UnityEngine.Object) null))
      return;
    float num = this._data.RotationSpeed * Time.deltaTime;
    this.RotatingObject.Rotate(this._data.RotationAxis, (float) this._rotationDirection * num);
    if (!this._data.LimitedRotation)
      return;
    this._currentAngle += (float) this._rotationDirection * num;
    if ((double) this._currentAngle >= (double) this._data.MaxAngle)
    {
      this._currentAngle = this._data.MaxAngle;
      this._rotationDirection = -1;
    }
    else
    {
      if ((double) this._currentAngle > (double) this._data.MinAngle)
        return;
      this._currentAngle = this._data.MinAngle;
      this._rotationDirection = 1;
    }
  }

  public struct PendulumData
  {
    public bool RotatingSelf;
    public string RotatingObjectName;

    public float RotationSpeed { get; set; }

    public Vector3 RotationAxis { get; set; }

    public bool LimitedRotation { get; set; }

    public float MaxAngle { get; set; }

    public float MinAngle { get; set; }
  }

  public enum State
  {
    None,
    Ready,
    Playing,
    Stop,
  }
}
