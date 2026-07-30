// Decompiled with JetBrains decompiler
// Type: CommonCharacterAddForce
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using DrawSystem;
using GameFramework;
using MEC;
using Opsive.UltimateCharacterController.Character;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonCharacterAddForce : CommonComponentBase
{
  public SharedPBeUnitList CharaUnitList;
  public SharedPBeUnit CharaUnit;
  public SharedPVector3 Dir;
  public SharedPFloat Force;
  public SharedPBool SetRotation;
  public SharedPBool ResetForce;
  public SharedPBool ResetOnExit;
  public SharedPBool EnableCurveScaling;
  public AnimationCurve ForceScalingCurve = AnimationCurve.Linear(0.0f, 1f, 60f, 1f);
  public SharedPInt CurveDurationFrames;
  public CommonCharacterAddForce.BackDir EDirType;
  private Vector3 _force = Vector3.zero;
  private UltimateCharacterLocomotion _characterLocomotion;
  private List<CommonCharacterAddForce.ForceData> _activeForces = new List<CommonCharacterAddForce.ForceData>();
  private bool _isCurveActive;
  private CoroutineHandle _curveUpdateHandle;
  private DrawSystemMesh _forceDirectionLine;

  public override void EditorInit()
  {
    this.Dir = SharedPVector3.Acquire();
    this.Force = SharedPFloat.Acquire();
    this.SetRotation = SharedPBool.Acquire();
    this.ResetForce = SharedPBool.Acquire();
    this.ResetOnExit = SharedPBool.Acquire();
    this.EnableCurveScaling = SharedPBool.Acquire();
    this.CurveDurationFrames = SharedPInt.EditorAcquire(60);
  }

  public override void OnAwake(int uid)
  {
    this.CharaUnit?.SafeSetReferenceID(uid);
    this.Dir?.SafeSetReferenceID(uid);
    this.Force?.SafeSetReferenceID(uid);
    this.SetRotation?.SafeSetReferenceID(uid);
    this.ResetForce?.SafeSetReferenceID(uid);
    this.ResetOnExit?.SafeSetReferenceID(uid);
    this.EnableCurveScaling?.SafeSetReferenceID(uid);
    this.CurveDurationFrames?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCharacterAddForce characterAddForce = ReferencePool.Acquire<CommonCharacterAddForce>();
    characterAddForce.CharaUnitList = this.CharaUnitList?.Copy();
    characterAddForce.CharaUnit = this.CharaUnit?.Copy();
    characterAddForce.Dir = this.Dir?.Copy();
    characterAddForce.Force = this.Force?.Copy();
    characterAddForce.SetRotation = this.SetRotation?.Copy();
    characterAddForce.ResetForce = this.ResetForce?.Copy();
    characterAddForce.ResetOnExit = this.ResetOnExit?.Copy();
    characterAddForce.EnableCurveScaling = this.EnableCurveScaling?.Copy();
    characterAddForce.CurveDurationFrames = this.CurveDurationFrames?.Copy();
    characterAddForce.EDirType = this.EDirType;
    if (this.ForceScalingCurve != null)
      characterAddForce.ForceScalingCurve = new AnimationCurve(this.ForceScalingCurve.keys);
    return (IComponent) characterAddForce;
  }

  public override void Clear()
  {
    SharedPBeUnitList charaUnitList = this.CharaUnitList;
    if (charaUnitList != null)
      ((IReference) charaUnitList).Release();
    SharedPBeUnit charaUnit = this.CharaUnit;
    if (charaUnit != null)
      ((IReference) charaUnit).Release();
    SharedPVector3 dir = this.Dir;
    if (dir != null)
      ((IReference) dir).Release();
    SharedPFloat force = this.Force;
    if (force != null)
      ((IReference) force).Release();
    SharedPBool setRotation = this.SetRotation;
    if (setRotation != null)
      ((IReference) setRotation).Release();
    SharedPBool resetForce = this.ResetForce;
    if (resetForce != null)
      ((IReference) resetForce).Release();
    SharedPBool resetOnExit = this.ResetOnExit;
    if (resetOnExit != null)
      ((IReference) resetOnExit).Release();
    SharedPBool enableCurveScaling = this.EnableCurveScaling;
    if (enableCurveScaling != null)
      ((IReference) enableCurveScaling).Release();
    SharedPInt curveDurationFrames = this.CurveDurationFrames;
    if (curveDurationFrames == null)
      return;
    ((IReference) curveDurationFrames).Release();
  }

  public override bool OnEnter()
  {
    float force = this.Force.Value;
    SharedPBool setRotation1 = this.SetRotation;
    bool setRotation2 = setRotation1 != null && setRotation1.Value;
    SharedPBool enableCurveScaling = this.EnableCurveScaling;
    bool enableCurve = enableCurveScaling != null && enableCurveScaling.Value;
    Vector3 vector3 = Vector3.zero;
    if (this.EDirType == CommonCharacterAddForce.BackDir.自定义方向)
    {
      if (this.Dir == null)
        return false;
      vector3 = this.Dir.Value.normalized;
    }
    if (this.CharaUnitList != null)
    {
      foreach (BeUnit beUnit in this.CharaUnitList.Value)
      {
        if (beUnit != null)
        {
          if (this.EDirType == CommonCharacterAddForce.BackDir.相对角色方向)
            vector3 = -beUnit.beObject.transform.forward;
          else if (this.EDirType == CommonCharacterAddForce.BackDir.相对实体方向)
          {
            vector3 = beUnit.beObject.transform.position - this.Owner.beObject.transform.position;
            vector3 = vector3.normalized;
            vector3 = vector3.WithY(0.0f);
          }
          if (beUnit is CharacterUnit characterUnit)
            this.AddForce(characterUnit.beObject.CharacterLocomotion, setRotation2, vector3, force, enableCurve);
        }
      }
    }
    CharacterUnit characterUnit1 = !Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle ? (CharacterUnit) Singleton<CharacterManager>.instance.Character : (this.CharaUnit != null ? this.CharaUnit.Value as CharacterUnit : this.Caster as CharacterUnit);
    if (characterUnit1 == null)
      return false;
    this._characterLocomotion = characterUnit1.beObject.CharacterLocomotion;
    if (this.EDirType == CommonCharacterAddForce.BackDir.相对角色方向)
      vector3 = -characterUnit1.beObject.transform.forward;
    else if (this.EDirType == CommonCharacterAddForce.BackDir.相对实体方向)
      vector3 = (characterUnit1.beObject.transform.position - this.Owner.beObject.transform.position).normalized.WithY(0.0f);
    this.AddForce(this._characterLocomotion, setRotation2, vector3, force, enableCurve);
    if (enableCurve && this._activeForces.Count > 0)
    {
      this._isCurveActive = true;
      if (this._curveUpdateHandle.IsValid)
        Timing.KillCoroutines(this._curveUpdateHandle);
      this._curveUpdateHandle = Timing.RunCoroutine(this.UpdateCurveForces());
    }
    return true;
  }

  private void AddForce(
    UltimateCharacterLocomotion locomotion,
    bool setRotation,
    Vector3 dir,
    float force,
    bool enableCurve)
  {
    if (setRotation)
    {
      Quaternion rotation = Quaternion.LookRotation(dir.WithY(0.0f), Vector3.up);
      locomotion.SetRotation(rotation, false);
    }
    SharedPBool resetForce = this.ResetForce;
    if ((resetForce != null ? (resetForce.Value ? 1 : 0) : 0) != 0)
    {
      locomotion.GravityAmount = 0.0f;
      locomotion.AddForce(-locomotion.ExternalForce, 0, false, false);
    }
    Vector3 force1 = dir * force;
    if (enableCurve && this.ForceScalingCurve != null)
    {
      SharedPInt curveDurationFrames = this.CurveDurationFrames;
      int frames = curveDurationFrames != null ? curveDurationFrames.Value : 60;
      this._activeForces.Add(new CommonCharacterAddForce.ForceData(locomotion, force1, dir, frames, this.ForceScalingCurve));
      float num = this.ForceScalingCurve.Evaluate(0.0f);
      Vector3 force2 = force1 * num;
      locomotion.AddForce(force2, 0, false, false);
      this._force = force2;
    }
    else
    {
      this._force = force1;
      locomotion.AddForce(this._force, 0, false, false);
    }
    if (!GlobalConfig.instance.drawGizmos)
      return;
    this.DrawForceDirection(locomotion.gameObject.transform.position, dir, force);
  }

  private IEnumerator<float> UpdateCurveForces()
  {
    while (this._isCurveActive && this._activeForces.Count > 0)
    {
      for (int index = this._activeForces.Count - 1; index >= 0; --index)
      {
        CommonCharacterAddForce.ForceData activeForce = this._activeForces[index];
        if (!activeForce.isActive || (Object) activeForce.locomotion == (Object) null)
        {
          this._activeForces.RemoveAt(index);
        }
        else
        {
          ++activeForce.currentFrame;
          if (activeForce.currentFrame >= activeForce.totalFrames)
          {
            this._activeForces.RemoveAt(index);
          }
          else
          {
            float num1 = activeForce.scalingCurve.Evaluate((float) activeForce.currentFrame);
            float num2 = activeForce.scalingCurve.Evaluate((float) (activeForce.currentFrame - 1));
            Vector3 vector3_1 = activeForce.baseForce * num1;
            Vector3 vector3_2 = activeForce.baseForce * num2;
            Vector3 force = vector3_1 - vector3_2;
            if ((double) force.magnitude > 1.0 / 1000.0)
              activeForce.locomotion.AddForce(force, 0, false, false);
            if ((Object) activeForce.locomotion == (Object) this._characterLocomotion)
              this._force = vector3_1;
          }
        }
      }
      yield return float.NegativeInfinity;
    }
    this._isCurveActive = false;
  }

  private void DrawForceDirection(Vector3 startPosition, Vector3 direction, float force)
  {
    if (this._forceDirectionLine != null)
    {
      Singleton<DrawSystemPool>.GetInstance().HideDrawMesh(MeshType.Line, this._forceDirectionLine);
      this._forceDirectionLine = (DrawSystemMesh) null;
    }
    float num = Mathf.Max(1f, force * 0.01f);
    Vector3 end = startPosition + direction * num;
    this._forceDirectionLine = DrawInGame.DrawLine(startPosition, end, Color.red);
    if (this._forceDirectionLine == null || !((Object) this._forceDirectionLine.obj != (Object) null))
      return;
    this._forceDirectionLine.obj.name = "ForceDirection";
  }

  public override bool OnExit()
  {
    this._isCurveActive = false;
    for (int index = 0; index < this._activeForces.Count; ++index)
      this._activeForces[index].isActive = false;
    this._activeForces.Clear();
    SharedPBool resetOnExit = this.ResetOnExit;
    if ((resetOnExit != null ? (resetOnExit.Value ? 1 : 0) : 0) != 0 && (Object) this._characterLocomotion != (Object) null)
      this._characterLocomotion.AddForce(-this._force, 0, false, false);
    if (this._curveUpdateHandle.IsValid)
      Timing.KillCoroutines(this._curveUpdateHandle);
    return true;
  }

  public void StopCurveForces()
  {
    this._isCurveActive = false;
    for (int index = 0; index < this._activeForces.Count; ++index)
      this._activeForces[index].isActive = false;
    this._activeForces.Clear();
  }

  public enum BackDir : byte
  {
    自定义方向,
    相对角色方向,
    相对实体方向,
  }

  private class ForceData
  {
    public UltimateCharacterLocomotion locomotion;
    public Vector3 baseForce;
    public Vector3 direction;
    public int currentFrame;
    public int totalFrames;
    public AnimationCurve scalingCurve;
    public bool isActive;

    public ForceData(
      UltimateCharacterLocomotion loc,
      Vector3 force,
      Vector3 dir,
      int frames,
      AnimationCurve curve)
    {
      this.locomotion = loc;
      this.baseForce = force;
      this.direction = dir;
      this.currentFrame = 0;
      this.totalFrames = frames;
      this.scalingCurve = curve;
      this.isActive = true;
    }
  }
}
