// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ObjectForwardFaces
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

public class ObjectForwardFaces : MonoBehaviour
{
  [Tooltip("The number of forward facing sides the object has.")]
  [SerializeField]
  protected int m_ForwardFaceCount = 1;

  public int ForwardFaceCount
  {
    get => this.m_ForwardFaceCount;
    set => this.m_ForwardFaceCount = value;
  }
}
