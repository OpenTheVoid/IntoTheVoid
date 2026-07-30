// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Items.ThirdPersonThrowableItemProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Items;

public class ThirdPersonThrowableItemProperties : 
  ThirdPersonWeaponProperties,
  IThrowableItemPerspectiveProperties
{
  [Tooltip("The location to throw the object from.")]
  [SerializeField]
  protected Transform m_ThrowLocation;
  [Tooltip("The location of the trajectory curve.")]
  [SerializeField]
  protected Transform m_TrajectoryLocation;

  [NonSerialized]
  public Transform ThrowLocation
  {
    get => this.m_ThrowLocation;
    set => this.m_ThrowLocation = value;
  }

  [NonSerialized]
  public Transform TrajectoryLocation
  {
    get => this.m_TrajectoryLocation;
    set => this.m_TrajectoryLocation = value;
  }
}
