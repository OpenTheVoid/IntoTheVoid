// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.JoystickState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

public class JoystickState
{
  public JoystickConfig config;
  private float tilt;
  private float angle;
  private float safeAngle;
  private Vector2 pos;
  private Vector2 posRaw;
  private Vector2 normDir;
  private DirectionState dirState;
  private DirectionState dirState4;
  private DirectionState dirState8;
  private Dir dirLastNonNeutral4;
  private Dir dirLastNonNeutral8;
  private Vector2 nextFramePos;
  private bool nextFrameDigiU;
  private bool nextFrameDigiR;
  private bool nextFrameDigiD;
  private bool nextFrameDigiL;
  private Vector2 digiInputAnalogVecCur;
  private const float MIN_SAFE_TILT = 0.01f;
  private const float MIN_SAFE_TILT_SQ = 0.0001f;

  public JoystickState(JoystickConfig config)
  {
    this.config = config;
    this.dirState = new DirectionState();
    this.dirState4 = new DirectionState();
    this.dirState8 = new DirectionState();
    this.Reset();
  }

  public Vector2 GetVector() => this.pos;

  public Vector2 GetVectorRaw() => this.posRaw;

  public Vector2 GetVectorEx(bool squareMode)
  {
    if (this.config.clampMode == JoystickConfig.ClampMode.Square == squareMode)
      return this.GetVector();
    return !squareMode ? CFUtils.SquareToCircularJoystickVec(this.GetVector()) : CFUtils.CircularToSquareJoystickVec(this.GetVector());
  }

  public Vector2 GetVectorRawEx(bool squareMode)
  {
    if (this.config.clampMode == JoystickConfig.ClampMode.Square == squareMode)
      return this.GetVectorRaw();
    return !squareMode ? CFUtils.SquareToCircularJoystickVec(this.GetVectorRaw()) : CFUtils.CircularToSquareJoystickVec(this.GetVectorRaw());
  }

  public float GetAngle() => this.angle;

  public float GetTilt() => this.tilt;

  public DirectionState GetDirState() => this.dirState;

  public DirectionState GetDirState4() => this.dirState4;

  public DirectionState GetDirState8() => this.dirState8;

  public Dir GetDir() => this.dirState.GetCur();

  public Dir GetDir4() => this.dirState4.GetCur();

  public Dir GetDir8() => this.dirState8.GetCur();

  public bool JustPressedDir(Dir dir) => this.dirState.JustPressed(dir);

  public bool JustPressedDir4(Dir dir) => this.dirState4.JustPressed(dir);

  public bool JustPressedDir8(Dir dir) => this.dirState8.JustPressed(dir);

  public bool JustReleasedDir(Dir dir) => this.dirState.JustReleased(dir);

  public bool JustReleasedDir4(Dir dir) => this.dirState4.JustReleased(dir);

  public bool JustReleasedDir8(Dir dir) => this.dirState8.JustReleased(dir);

  public void SetConfig(JoystickConfig config) => this.config = config;

  public void Reset()
  {
    this.normDir = Vector2.up;
    this.safeAngle = 0.0f;
    this.dirState.Reset();
    this.dirState4.Reset();
    this.dirState8.Reset();
    this.nextFrameDigiD = this.nextFrameDigiL = this.nextFrameDigiR = this.nextFrameDigiU = false;
    this.nextFramePos = Vector2.zero;
    this.digiInputAnalogVecCur = Vector2.zero;
    this.angle = 0.0f;
    this.dirLastNonNeutral4 = Dir.N;
    this.dirLastNonNeutral8 = Dir.N;
    this.normDir = new Vector2(0.0f, 1f);
    this.pos = this.posRaw = Vector2.zero;
  }

  public void ApplyUnclampedVec(Vector2 v)
  {
    v = this.config.clampMode != JoystickConfig.ClampMode.Circle ? CFUtils.ClampInsideUnitSquare(v) : CFUtils.ClampInsideUnitCircle(v);
    this.nextFramePos.x = CFUtils.ApplyDeltaInput(this.nextFramePos.x, v.x);
    this.nextFramePos.y = CFUtils.ApplyDeltaInput(this.nextFramePos.y, v.y);
  }

  public void ApplyClampedVec(Vector2 v, JoystickConfig.ClampMode clampMode)
  {
    if (clampMode != this.config.clampMode)
      v = this.config.clampMode != JoystickConfig.ClampMode.Circle ? CFUtils.CircularToSquareJoystickVec(v) : CFUtils.SquareToCircularJoystickVec(v);
    this.nextFramePos.x = CFUtils.ApplyDeltaInput(this.nextFramePos.x, v.x);
    this.nextFramePos.y = CFUtils.ApplyDeltaInput(this.nextFramePos.y, v.y);
  }

  public void ApplyDir(Dir dir)
  {
    this.ApplyDigital(dir == Dir.U || dir == Dir.UL || dir == Dir.UR, dir == Dir.R || dir == Dir.UR || dir == Dir.DR, dir == Dir.D || dir == Dir.DL || dir == Dir.DR, dir == Dir.L || dir == Dir.UL || dir == Dir.DL);
  }

  public void ApplyDigital(bool digiU, bool digiR, bool digiD, bool digiL)
  {
    if (digiU)
      this.nextFrameDigiU = true;
    if (digiR)
      this.nextFrameDigiR = true;
    if (digiD)
      this.nextFrameDigiD = true;
    if (!digiL)
      return;
    this.nextFrameDigiL = true;
  }

  public void ApplyState(JoystickState state)
  {
    if (this.config.stickMode == JoystickConfig.StickMode.Analog)
      this.ApplyClampedVec(state.GetVectorRaw(), state.config.clampMode);
    else if (this.config.stickMode == JoystickConfig.StickMode.Digital4)
      this.ApplyDir(state.GetDir4());
    else
      this.ApplyDir(state.GetDir8());
  }

  public void Update()
  {
    this.digiInputAnalogVecCur = this.config.AnimateDirToAnalogVec(this.digiInputAnalogVecCur, CFUtils.DigitalToDir(this.nextFrameDigiU, this.nextFrameDigiR, this.nextFrameDigiD, this.nextFrameDigiL));
    this.posRaw.x = CFUtils.ApplyDeltaInput(this.nextFramePos.x, this.digiInputAnalogVecCur.x);
    this.posRaw.y = CFUtils.ApplyDeltaInput(this.nextFramePos.y, this.digiInputAnalogVecCur.y);
    this.nextFramePos = Vector2.zero;
    this.nextFrameDigiU = false;
    this.nextFrameDigiR = false;
    this.nextFrameDigiD = false;
    this.nextFrameDigiL = false;
    if (this.config.blockX)
      this.posRaw.x = 0.0f;
    if (this.config.blockY)
      this.posRaw.y = 0.0f;
    Vector2 posRaw = this.posRaw;
    this.posRaw = this.config.ClampNormalizedPos(this.posRaw);
    float rawVal = this.posRaw.magnitude;
    float ang = this.safeAngle;
    if ((double) this.posRaw.sqrMagnitude < 9.9999997473787516E-05)
    {
      rawVal = 0.0f;
      this.tilt = 0.0f;
    }
    else
    {
      this.normDir = this.posRaw.normalized;
      this.tilt = rawVal;
      ang = CFUtils.NormalizeAnglePositive(Mathf.Atan2(this.normDir.x, this.normDir.y) * 57.29578f);
    }
    Dir dir4 = this.GetDir4();
    Dir dir8 = this.GetDir8();
    float a = rawVal;
    float num1 = rawVal;
    if (this.config.digitalDetectionMode == JoystickConfig.DigitalDetectionMode.Touch)
    {
      a = Mathf.Max(Mathf.Abs(posRaw.x), Mathf.Abs(posRaw.y));
      num1 = Mathf.Max(Mathf.Max(a, Mathf.Abs((float) (0.70710676908493042 * (double) posRaw.x + 0.70710676908493042 * (double) posRaw.y))), Mathf.Abs((float) (0.70710676908493042 * (double) posRaw.x - 0.70710676908493042 * (double) posRaw.y)));
    }
    if ((double) rawVal < 1.0 / 1000.0)
      this.dirLastNonNeutral4 = this.dirLastNonNeutral8 = Dir.N;
    float num2 = this.dirLastNonNeutral4 != Dir.N ? this.config.digitalEnterThresh : (float) (0.5 * ((double) this.config.digitalEnterThresh + (double) this.config.digitalLeaveThresh));
    Dir dir1 = (double) a > (double) num2 ? CFUtils.DirFromAngleEx(ang, false, this.dirLastNonNeutral4, this.config.angularMagnet) : ((double) a > (double) this.config.digitalLeaveThresh ? dir4 : Dir.N);
    float num3 = this.dirLastNonNeutral8 != Dir.N ? this.config.digitalEnterThresh : (float) (0.5 * ((double) this.config.digitalEnterThresh + (double) this.config.digitalLeaveThresh));
    Dir dir2 = (double) num1 > (double) num3 ? CFUtils.DirFromAngleEx(ang, true, this.dirLastNonNeutral8, this.config.angularMagnet) : ((double) num1 > (double) this.config.digitalLeaveThresh ? dir8 : Dir.N);
    if (dir1 != Dir.N)
      this.dirLastNonNeutral4 = dir1;
    if (dir2 != Dir.N)
      this.dirLastNonNeutral8 = dir2;
    this.dirState.BeginFrame();
    this.dirState4.BeginFrame();
    this.dirState8.BeginFrame();
    this.dirState4.SetDir(dir1, this.config.originalDirResetMode);
    this.dirState8.SetDir(dir2, this.config.originalDirResetMode);
    this.dirState.SetDir(this.config.stickMode == JoystickConfig.StickMode.Digital4 ? this.GetDir4() : this.GetDir8(), this.config.originalDirResetMode);
    switch (this.config.stickMode)
    {
      case JoystickConfig.StickMode.Analog:
        this.angle = ang;
        if (this.config.perAxisDeadzones)
        {
          this.pos.x = this.config.GetAnalogVal(this.posRaw.x);
          this.pos.y = this.config.GetAnalogVal(this.posRaw.y);
          this.tilt = this.pos.magnitude;
          break;
        }
        this.tilt = this.config.GetAnalogVal(rawVal);
        this.pos = this.normDir * this.tilt;
        if (this.config.clampMode == JoystickConfig.ClampMode.Square)
        {
          this.pos = CFUtils.CircularToSquareJoystickVec(this.pos);
          break;
        }
        break;
      case JoystickConfig.StickMode.Digital4:
      case JoystickConfig.StickMode.Digital8:
        this.pos = CFUtils.DirToVector(this.GetDir(), this.config.clampMode == JoystickConfig.ClampMode.Circle);
        this.angle = CFUtils.DirToAngle(this.GetDir());
        this.tilt = this.GetDir() == Dir.N ? 0.0f : 1f;
        if (this.GetDir() != Dir.N)
        {
          this.normDir = this.pos.normalized;
          break;
        }
        break;
    }
    this.safeAngle = this.angle;
  }
}
