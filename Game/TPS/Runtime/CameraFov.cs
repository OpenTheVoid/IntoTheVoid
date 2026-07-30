// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraFov
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CameraFov : FloatLerpEffectComponent
{
  public int Priority;
  private ThirdPerson _thirdPerson;
  private PriorityFloat data;
  private bool reset;

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void OnSkillEnd(GameObject ownerObj, SkillUnitBase skillUnitBase)
  {
    if (this.reset)
    {
      this.TryGetActiveViewType();
      this._thirdPerson?.ResetFieldOfView2Tween();
      this.reset = false;
    }
    this.UnInit();
  }

  public override void OnComplete(GameObject effectOwner) => this.UnInit();

  public override void OnKill(GameObject effectOwner) => this.UnInit();

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    this.TryGetActiveViewType();
    if (this._thirdPerson == null)
      return;
    base.TakeEffect(ownerObj, speed);
    this.reset = true;
    if (this.data != null)
    {
      this.data.value = this._thirdPerson.FieldOfView2;
    }
    else
    {
      this.data = ReferencePool.Acquire<PriorityFloat>();
      this.data.priority = this.Priority;
      this.data.value = this._thirdPerson.FieldOfView2;
      this._thirdPerson.AddFieldOfView2(this.SkillID, this.data);
      this._thirdPerson.KillFieldOfView2Tween();
    }
  }

  private void TryGetActiveViewType()
  {
    if (this._thirdPerson != null && (Object) this._thirdPerson.GameObject != (Object) null)
      return;
    this._thirdPerson = (ThirdPerson) Singleton<CameraManager>.instance.CameraController.ActiveViewType;
  }

  public override float Getter()
  {
    PriorityFloat data = this.data;
    return data == null ? 0.0f : data.value;
  }

  public override void Setter(float val)
  {
    if (this.data == null)
      return;
    this.data.value = val;
  }

  private void UnInit()
  {
    if (this.data == null)
      return;
    this.TryGetActiveViewType();
    this._thirdPerson?.RemoveFieldOfView2(this.data);
    PriorityFloat data = this.data;
    if (data != null)
      ((IReference) data).Release();
    this.data = (PriorityFloat) null;
  }
}
