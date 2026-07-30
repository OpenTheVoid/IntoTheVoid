// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Items.ThirdPersonMagicItemProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Items;

public class ThirdPersonMagicItemProperties : 
  ThirdPersonItemProperties,
  IMagicItemPerspectiveProperties
{
  [Tooltip("The location that the magic originates from.")]
  [SerializeField]
  protected Transform m_OriginLocation;

  public Transform OriginLocation
  {
    get => this.m_OriginLocation;
    set => this.m_OriginLocation = value;
  }
}
