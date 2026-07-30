// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Items.ThirdPersonMeleeWeaponProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Items;

public class ThirdPersonMeleeWeaponProperties : 
  ThirdPersonWeaponProperties,
  IMeleeWeaponPerspectiveProperties
{
  [Tooltip("An array of hitboxes that the MeleeWeapon detects collisions with.")]
  [SerializeField]
  protected MeleeWeapon.MeleeHitbox[] m_Hitboxes;
  [Tooltip("The location that the melee weapon trail is spawned at.")]
  [SerializeField]
  protected Transform m_TrailLocation;

  public MeleeWeapon.MeleeHitbox[] Hitboxes
  {
    get => this.m_Hitboxes;
    set => this.m_Hitboxes = value;
  }

  public Transform TrailLocation
  {
    get => this.m_TrailLocation;
    set => this.m_TrailLocation = value;
  }

  protected override void Awake()
  {
    base.Awake();
    for (int index = 0; index < this.m_Hitboxes.Length; ++index)
    {
      if (!this.m_Hitboxes[index].Initialize(this.m_CharacterTransform))
        Debug.LogError((object) $"Error: Unable to initialize {this.name}. Ensure the weapon has a collider.", (Object) this);
    }
  }
}
