// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFromAimTargetDistance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Camera;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlFromAimTargetDistance : EditorControlFromCharacter<float>
{
  public override void Init()
  {
  }

  public override bool TryGetValue(out float value)
  {
    value = 0.0f;
    if (this._characterUnit == null || this._characterUnit.Invalid())
      return false;
    Opsive.UltimateCharacterController.Camera.CameraController cameraController = Singleton<CameraManager>.instance.CameraController;
    if ((Object) cameraController == (Object) null)
      return false;
    Vector3 hitPos = this._characterUnit.beObject.HitPos;
    value = Mathf.Min(Vector3.Distance(hitPos, cameraController.transform.position), 999.9f);
    return true;
  }
}
