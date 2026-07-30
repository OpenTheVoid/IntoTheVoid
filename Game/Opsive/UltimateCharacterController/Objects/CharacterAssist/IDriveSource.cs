// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.IDriveSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public interface IDriveSource
{
  GameObject GameObject { get; }

  Transform Transform { get; }

  Transform DriverLocation { get; }

  int AnimatorID { get; }

  void EnterVehicle(GameObject character);

  void EnteredVehicle(GameObject character);

  void ExitVehicle(GameObject character);

  void ExitedVehicle(GameObject character);
}
