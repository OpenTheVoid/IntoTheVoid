// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.PerspectiveItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.StateSystem;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items;

public abstract class PerspectiveItem : StateBehavior
{
  [Tooltip("The GameObject of the object rendered. Can be a prefab or a GameObject that is a child of the character.")]
  [SerializeField]
  protected GameObject m_Object;
  [Tooltip("If Object is a prefab, specifies the local position of the spawned object.")]
  [SerializeField]
  protected Vector3 m_LocalSpawnPosition;
  [Tooltip("If Object is a prefab, specifies the local rotation of the spawned object.")]
  [SerializeField]
  protected Vector3 m_LocalSpawnRotation;
  protected GameObject m_Character;
  protected Item m_Item;

  [NonSerialized]
  public GameObject Object
  {
    get => this.m_Object;
    set => this.m_Object = value;
  }

  public abstract bool FirstPersonItem { get; }

  public virtual bool Initialize(GameObject character)
  {
    this.m_Character = character;
    if ((UnityEngine.Object) this.m_Object != (UnityEngine.Object) null)
    {
      Item componentInParent = this.m_Object.GetComponentInParent<Item>();
      if ((UnityEngine.Object) componentInParent != (UnityEngine.Object) null)
      {
        Vector3 localScale = this.m_Object.transform.localScale;
        Transform spawnParent = this.GetSpawnParent(character, componentInParent.SlotID, false);
        if ((UnityEngine.Object) spawnParent == (UnityEngine.Object) null)
          return false;
        this.m_Object.transform.parent = spawnParent;
        this.m_Object.transform.localScale = localScale;
        this.m_Object.transform.localPosition = this.m_LocalSpawnPosition;
        this.m_Object.transform.localRotation = Quaternion.Euler(this.m_LocalSpawnRotation);
      }
      if (this.m_Object.layer == this.m_Character.layer)
        Debug.LogWarning((object) $"Warning: The item {this.name} has the same layer as the character. This will likely cause collision problems and should be changed.");
    }
    this.m_Item = GameObjectExtensions.GetCachedComponent<Item>(this.gameObject);
    return true;
  }

  protected abstract Transform GetSpawnParent(
    GameObject character,
    int slotID,
    bool parentToItemSlotID);

  public virtual void ItemStarted()
  {
  }

  public virtual bool IsActive() => this.m_Object.activeSelf;

  public virtual void SetActive(bool active) => this.m_Object.SetActive(active);

  public virtual GameObject GetVisibleObject() => this.m_Object;

  public virtual void Pickup()
  {
  }

  public virtual void StartEquip(bool immediateEquip)
  {
  }

  public virtual void Move(float horizontalMovement, float verticalMovement)
  {
  }

  public virtual void StartUnequip()
  {
  }

  public virtual void Unequip()
  {
  }

  public virtual void Remove()
  {
    if (!((UnityEngine.Object) this.m_Object != (UnityEngine.Object) null))
      return;
    this.m_Object.SetActive(false);
  }
}
