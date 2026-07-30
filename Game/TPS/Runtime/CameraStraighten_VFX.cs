// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraStraighten_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CameraStraighten_VFX : EffectComponent
{
  private ThirdPerson thirdPerson;
  public float posStiffness = 0.5f;
  public float posDamping = 0.5f;
  public float rotStiffness = 0.5f;
  public float rotDamping = 0.5f;
  public int delayFrame;

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    if (!this.CheckCamera())
      return;
    if ((double) this.posDamping == 0.0 && (double) this.rotDamping == 0.0)
      LogManager.LogError("@策划,请检查后坐力回正组件,damp = 0!!!");
    else
      this.DelayCall(this.delayFrame);
  }

  private void DelayCall(int delayFrame)
  {
    this.thirdPerson.SecondaryPositionSpring.SetDelayEvent(delayFrame, this.posStiffness, this.posDamping);
    this.thirdPerson.SecondaryRotationSpring.SetDelayEvent(delayFrame, this.rotStiffness, this.rotDamping);
  }

  private bool CheckCamera()
  {
    if (this.thirdPerson != null && !((Object) this.thirdPerson.GameObject == (Object) null) || !(Singleton<CameraManager>.instance.CameraController.ActiveViewType is ThirdPerson activeViewType))
      return true;
    this.thirdPerson = activeViewType;
    return true;
  }
}
