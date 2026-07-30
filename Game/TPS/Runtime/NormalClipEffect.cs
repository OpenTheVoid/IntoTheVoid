// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NormalClipEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class NormalClipEffect : ClipEffectNode
{
  public bool effectFollow;
  public PointType Point;

  public override EffectData TakeEffect(AnimatorMonitor monitor)
  {
    if ((Object) monitor == (Object) null || monitor.BeUnit == null || (Object) monitor.BeUnit.beObject == (Object) null)
      return (EffectData) null;
    GameObject pointGameObject = monitor.BeUnit.beObject.GetPointGameObject(this.Point);
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = this.EffectID,
      Position = pointGameObject.transform.position,
      Rotation = Quaternion.identity,
      Independent = true,
      ForceFollow = this.effectFollow,
      FollowRotation = this.effectFollow,
      Parent = (GameObject) null,
      ForceFollowObject = pointGameObject,
      DurationTime = -1f,
      OriginalCreator = (BeUnit) null,
      Scale = Vector3.one
    };
    return Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }
}
