// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.AimTargetDistance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class AimTargetDistance : EffectFromBase
{
  private CharacterUnit _characterUnit;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override EffectFromBase Copy()
  {
    return (EffectFromBase) ReferencePool.Acquire<AimTargetDistance>();
  }

  public override void Clear()
  {
  }

  public override void Init(CharacterUnit characterUnit)
  {
    base.Init(characterUnit);
    this._characterUnit = characterUnit;
  }

  public override void UnInit() => this._characterUnit = (CharacterUnit) null;

  public override bool Invoke(out float value)
  {
    value = 0.0f;
    Opsive.UltimateCharacterController.Camera.CameraController cameraController = Singleton<CameraManager>.instance.CameraController;
    CharacterObject beObject = this._characterUnit?.beObject;
    if ((Object) beObject != (Object) null && (Object) cameraController != (Object) null)
    {
      Vector3 hitPos = beObject.HitPos;
      value = Mathf.Min(Vector3.Distance(hitPos, cameraController.transform.position), 999.9f);
    }
    if ((double) Mathf.Abs(this.oldValue - value) < 0.0099999997764825821)
      return false;
    this.oldValue = value;
    return true;
  }
}
