// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ObjectIdentifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

public class ObjectIdentifier : MonoBehaviour
{
  [Tooltip("The value of the identifier.")]
  [SerializeField]
  protected uint m_ID;

  public uint ID
  {
    get => this.m_ID;
    set => this.m_ID = value;
  }
}
