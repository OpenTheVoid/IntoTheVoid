// Decompiled with JetBrains decompiler
// Type: TPS.RunTimed.SetCameraCollisionLayerMasK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTimed;

public class SetCameraCollisionLayerMasK : SkillControlComponent
{
  public MyLayerMask m_ImpactLayers = (MyLayerMask) LayerManager.Default;
  private bool _isRadiusModified;
  private MyLayerMask ImpactLayers = (MyLayerMask) LayerManager.Default;

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (skillUnit.GetOwner.IsNetworkedPlayer() || !(Singleton<CameraManager>.instance.CameraController.ActiveViewType is ThirdPerson activeViewType))
      return;
    if (this.IsStartFrame(curFrame))
    {
      if (this._isRadiusModified)
        return;
      this.ImpactLayers = this.m_ImpactLayers;
      if (this.ImpactLayers.Enum == LayerEnum.BeUnitObstacle)
      {
        this.ImpactLayers.Enum = LayerEnum.BeUnitObstacle | LayerEnum.AirWall;
        this.ImpactLayers.value = (int) GameLayerManager.ToLayer(this.ImpactLayers.Enum);
      }
      activeViewType.ImpactLayers = this.ImpactLayers;
      this._isRadiusModified = true;
    }
    else
    {
      if (!this.IsEndFrame(curFrame) || !this._isRadiusModified)
        return;
      activeViewType.ImpactLayers = (MyLayerMask) LayerManager.Default;
      this._isRadiusModified = false;
    }
  }

  public override void Stop(SkillUnitBase skillUnit, int curFrame)
  {
    if (skillUnit.GetOwner.IsNetworkedPlayer() || !(Singleton<CameraManager>.instance.CameraController.ActiveViewType is ThirdPerson activeViewType) || !this._isRadiusModified)
      return;
    activeViewType.ImpactLayers = (MyLayerMask) LayerManager.Default;
    this._isRadiusModified = false;
  }
}
