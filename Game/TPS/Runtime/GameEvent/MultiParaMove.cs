// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.MultiParaMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class MultiParaMove : ParaMoveBase
{
  public CharacterUnit charaUnit;
  private Vector3 m_InitialPosition;
  private Vector3 m_InitialVelocity;
  private float m_ElapsedTime;

  public void SingleStartMove(Vector3 endPos, float gravity, float angle)
  {
    Vector3 position = this.charaUnit.beObject.transform.position;
    this.m_InitialPosition = position;
    float initialAngle = this.AngleInputValidate(position, endPos, angle);
    this.parabolaData = new ParabolaCreateData()
    {
      startPosition = position,
      endPosition = endPos,
      gravity = gravity,
      initialAngle = initialAngle
    };
    this.m_Velocity = Parabola.JobSafe_ParabolaVelocityCalc(this.parabolaData.startPosition, this.parabolaData.endPosition, initialAngle, this.parabolaData.gravity);
    if (float.IsNaN(this.m_Velocity.x) || float.IsNaN(this.m_Velocity.y) || float.IsNaN(this.m_Velocity.z))
      return;
    Vector3 vector3 = new Vector3(this.m_Velocity.x, 0.0f, this.m_Velocity.z);
    if ((double) vector3.magnitude == 0.0)
      return;
    this.timer = ((this.parabolaData.endPosition - this.parabolaData.startPosition) with
    {
      y = 0.0f
    }).magnitude / vector3.magnitude;
    this.m_InitialVelocity = this.m_Velocity;
    this.m_ElapsedTime = 0.0f;
    this.StopChara();
  }

  public void FixedUpdate(float deltaTime)
  {
    if (this.m_HasStop)
      return;
    if ((double) this.timer <= 0.0)
    {
      this.ResumeChara();
    }
    else
    {
      this.timer -= deltaTime;
      this.m_ElapsedTime += deltaTime;
      if (this.charaUnit == null || this.charaUnit.Invalid())
        return;
      this.charaUnit.beObject.CharacterLocomotion.SetPosition((this.m_InitialPosition + this.m_InitialVelocity * this.m_ElapsedTime) with
      {
        y = (float) ((double) this.m_InitialPosition.y + (double) this.m_InitialVelocity.y * (double) this.m_ElapsedTime - 0.5 * (double) this.parabolaData.gravity * (double) this.m_ElapsedTime * (double) this.m_ElapsedTime)
      }, false);
      this.m_Velocity = this.m_InitialVelocity;
      this.m_Velocity.y -= this.parabolaData.gravity * this.m_ElapsedTime;
    }
  }

  private void StopChara()
  {
    if (this.charaUnit != null && !this.charaUnit.Invalid())
    {
      this.charaUnit.AddState(StateFlag.BlockInputMove);
      this.charaUnit.beObject.SetGrounderIKEnable(false);
    }
    this.m_HasStop = false;
  }

  private void ResumeChara()
  {
    if (this.charaUnit != null && !this.charaUnit.Invalid())
    {
      this.charaUnit.RemoveState(StateFlag.BlockInputMove);
      this.charaUnit.beObject.SetGrounderIKEnable(true);
    }
    this.m_HasStop = true;
  }
}
