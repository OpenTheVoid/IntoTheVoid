// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.VR.IVRHandHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.VR;

public interface IVRHandHandler
{
  int GetSlotCount();

  GameObject GetHand(int slotID);

  Vector3 GetVelocity(int slotID);
}
