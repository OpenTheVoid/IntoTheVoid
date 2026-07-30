// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.CameraZoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultInputName("Mouse ScrollWheel")]
[DefaultStartType(Ability.AbilityStartType.Axis)]
[DefaultStopType(Ability.AbilityStopType.Axis)]
[DefaultAbilityIndex(1001)]
public class CameraZoom : Ability
{
  public override bool IsConcurrent => true;

  public override void Awake() => base.Awake();

  public override void Initialize(GameObject gameObject) => base.Initialize(gameObject);

  public override void Update()
  {
    if (!(bool) (Object) this.m_characterObject)
      return;
    this.InputRigZoom(this.m_characterObject.CharacterLocomotionHandler.getPlayerInput.GetAxis("Mouse ScrollWheel"));
  }

  public override void OnDestroy() => base.OnDestroy();

  public override bool CanStartAbility() => base.CanStartAbility();

  protected override void AbilityStarted() => base.AbilityStarted();

  private void InputRigZoom(float zoom)
  {
    if ((double) Mathf.Abs(zoom) < 0.0099999997764825821 || !(Singleton<CameraManager>.instance.CameraController.ActiveViewType is ThirdPerson activeViewType))
      return;
    activeViewType.OnStepZoom(zoom);
  }
}
