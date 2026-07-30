// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.ILookSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public interface ILookSource
{
  GameObject GameObject { get; }

  Transform Transform { get; }

  float LookDirectionDistance { get; }

  float Pitch { get; }

  Vector3 LookPosition();

  Vector3 LookDirection(bool characterLookDirection);

  Vector3 LookDirection(
    Vector3 lookPosition,
    bool characterLookDirection,
    int layerMask,
    bool useRecoil);
}
