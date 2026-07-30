// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.SingleParaMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class SingleParaMove : ParaMoveBase
{
  public void SingleStartMove(Vector3 endPos, float gravity, float angle)
  {
    Vector3 position = Singleton<CharacterManager>.instance.CharacterObj.transform.position;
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
      SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
      if ((Object) characterObj == (Object) null)
        return;
      Vector3 position = characterObj.transform.position + this.m_Velocity * deltaTime;
      characterObj.CharacterLocomotion.SetPosition(position, false);
      this.m_Velocity.y -= this.parabolaData.gravity * deltaTime;
    }
  }

  private void StopChara()
  {
    foreach (CharacterUnit self in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      if (!self.Invalid())
      {
        self.AddState(StateFlag.BlockInputMove);
        self.beObject.SetGrounderIKEnable(false);
      }
    }
    this.m_HasStop = false;
  }

  private void ResumeChara()
  {
    foreach (CharacterUnit self in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      if (!self.Invalid())
      {
        self.RemoveState(StateFlag.BlockInputMove);
        self.beObject.SetGrounderIKEnable(true);
      }
    }
    this.m_HasStop = true;
  }
}
