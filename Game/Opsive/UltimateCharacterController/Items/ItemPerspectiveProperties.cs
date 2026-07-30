// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.ItemPerspectiveProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.StateSystem;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items;

public abstract class ItemPerspectiveProperties : StateBehavior
{
  [Tooltip("The corresponding ID of the action component that this object belongs to.")]
  [SerializeField]
  protected int m_ActionID;
  protected GameObject m_Object;
  protected GameObject m_Character;
  protected UltimateCharacterLocomotion m_CharacterLocomotion;
  protected Transform m_CharacterTransform;

  [NonSerialized]
  public int ActionID
  {
    get => this.m_ActionID;
    set => this.m_ActionID = value;
  }

  public abstract bool FirstPersonItem { get; }

  protected override void Awake()
  {
    base.Awake();
    PerspectiveItem[] components = this.GetComponents<PerspectiveItem>();
    for (int index = 0; index < components.Length; ++index)
    {
      if (components[index].FirstPersonItem == this.FirstPersonItem)
      {
        this.m_Object = components[index].Object;
        break;
      }
    }
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(this.gameObject);
    this.m_Character = this.m_CharacterLocomotion.gameObject;
    this.m_CharacterTransform = this.m_Character.transform;
  }
}
