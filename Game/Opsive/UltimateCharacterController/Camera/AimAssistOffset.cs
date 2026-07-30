// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Camera.AimAssistOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Camera;

public class AimAssistOffset : MonoBehaviour
{
  [Tooltip("The amount of offset to apply to the object.")]
  [SerializeField]
  protected Vector3 m_Offset;

  public Vector3 Offset => this.m_Offset;
}
