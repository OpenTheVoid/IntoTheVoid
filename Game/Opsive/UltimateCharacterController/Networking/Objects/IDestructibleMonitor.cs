// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Networking.Objects.IDestructibleMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Networking.Objects;

public interface IDestructibleMonitor
{
  void Destruct(Vector3 hitPosition, Vector3 hitNormal);
}
