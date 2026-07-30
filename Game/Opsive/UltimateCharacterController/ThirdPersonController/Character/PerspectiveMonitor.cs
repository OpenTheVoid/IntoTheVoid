// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Character.PerspectiveMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Identifiers;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Character;

public class PerspectiveMonitor : StateBehavior
{
  [Tooltip("The material used to make the object invisible but still cast shadows.")]
  [SerializeField]
  protected Material m_InvisibleMaterial;
  [Tooltip("Specifies which objects should be visible when the character dies in a first person view.")]
  [SerializeField]
  protected PerspectiveMonitor.ObjectDeathVisiblity m_DeathVisibility = PerspectiveMonitor.ObjectDeathVisiblity.AllVisible;
  private GameObject m_GameObject;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private InventoryBase m_Inventory;
  private bool m_FirstPersonPerspective;
  private List<Renderer> m_Renderers = new List<Renderer>();
  private List<ThirdPersonObject> m_RendererThirdPersonObjects = new List<ThirdPersonObject>();
  private List<Material[]> m_OriginalMaterials = new List<Material[]>();
  private List<Material[]> m_InvisibleMaterials = new List<Material[]>();
  private HashSet<Renderer> m_RegisteredRenderers = new HashSet<Renderer>();
  private List<int> m_ThirdPersonRenderers = new List<int>();

  public Material InvisibleMaterial
  {
    get => this.m_InvisibleMaterial;
    set => this.m_InvisibleMaterial = value;
  }

  public PerspectiveMonitor.ObjectDeathVisiblity DeathVisiblity
  {
    get => this.m_DeathVisibility;
    set => this.m_DeathVisibility = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_GameObject);
    Renderer[] componentsInChildren = this.m_GameObject.GetComponentsInChildren<Renderer>(true);
    if (componentsInChildren != null)
    {
      for (int index = 0; index < componentsInChildren.Length; ++index)
      {
        Renderer renderer = componentsInChildren[index];
        if (!this.m_RegisteredRenderers.Contains(renderer))
          this.CacheRendererMaterials(renderer);
      }
    }
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCameraChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item>((object) this.m_GameObject, "OnInventoryAddItem", new Action<Item>(this.OnAddItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnWillRespawn", new Action(this.OnWillRespawn));
  }

  private void Start()
  {
    this.m_Inventory = GameObjectExtensions.GetCachedComponent<InventoryBase>(this.m_GameObject);
    this.m_FirstPersonPerspective = this.m_CharacterLocomotion.FirstPersonPerspective;
  }

  private void CacheRendererMaterials(Renderer renderer)
  {
    ThirdPersonObject componentInParent = GameObjectExtensions.GetCachedInactiveComponentInParent<ThirdPersonObject>(renderer.gameObject);
    if ((UnityEngine.Object) componentInParent != (UnityEngine.Object) null)
      this.m_ThirdPersonRenderers.Add(this.m_Renderers.Count);
    this.m_Renderers.Add(renderer);
    this.m_RendererThirdPersonObjects.Add(componentInParent);
    this.m_RegisteredRenderers.Add(renderer);
    this.m_OriginalMaterials.Add(renderer.materials);
    Material[] materialArray = new Material[renderer.materials.Length];
    for (int index = 0; index < renderer.materials.Length; ++index)
      materialArray[index] = this.m_InvisibleMaterial;
    this.m_InvisibleMaterials.Add(materialArray);
  }

  private void OnChangePerspectives(bool firstPersonPerspective)
  {
    this.m_FirstPersonPerspective = firstPersonPerspective;
    if (!this.m_GameObject.activeSelf)
      return;
    this.UpdateThirdPersonMaterials(false);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.m_GameObject, "OnCharacterChangePerspectives", firstPersonPerspective);
  }

  public void UpdateThirdPersonMaterials(bool forceThirdPerson)
  {
    for (int index = 0; index < this.m_ThirdPersonRenderers.Count; ++index)
    {
      int thirdPersonRenderer = this.m_ThirdPersonRenderers[index];
      this.m_Renderers[thirdPersonRenderer].materials = !this.m_FirstPersonPerspective || this.m_RendererThirdPersonObjects[thirdPersonRenderer].ForceVisible || forceThirdPerson ? this.m_OriginalMaterials[thirdPersonRenderer] : this.m_InvisibleMaterials[thirdPersonRenderer];
    }
  }

  private void OnAddItem(Item item)
  {
    PerspectiveItem[] components = item.GetComponents<PerspectiveItem>();
    PerspectiveItem perspectiveItem = (PerspectiveItem) null;
    for (int index = 0; index < components.Length; ++index)
    {
      if (!components[index].FirstPersonItem)
      {
        perspectiveItem = components[index];
        break;
      }
    }
    if (!((UnityEngine.Object) perspectiveItem != (UnityEngine.Object) null) || !((UnityEngine.Object) perspectiveItem.Object != (UnityEngine.Object) null))
      return;
    ThirdPersonObject component = perspectiveItem.Object.GetComponent<ThirdPersonObject>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    Renderer[] componentsInChildren = component.GetComponentsInChildren<Renderer>(true);
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if (!this.m_RegisteredRenderers.Contains(componentsInChildren[index]))
      {
        this.CacheRendererMaterials(componentsInChildren[index]);
        if (this.m_CharacterLocomotion.FirstPersonPerspective)
          componentsInChildren[index].materials = this.m_InvisibleMaterials[this.m_InvisibleMaterials.Count - 1];
      }
    }
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.TryUpdateDeathMaterials(true);
  }

  private bool TryUpdateDeathMaterials(bool fromDeathEvent)
  {
    if (this.m_CharacterLocomotion.FirstPersonPerspective)
    {
      for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
      {
        if ((UnityEngine.Object) this.m_Inventory.GetActiveItem(slotID) != (UnityEngine.Object) null)
        {
          if (fromDeathEvent)
            Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryUnequipItem", new Action<Item, int>(this.OnUnequipItem));
          return false;
        }
      }
    }
    for (int index = 0; index < this.m_Renderers.Count; ++index)
    {
      bool flag = false;
      if (this.m_DeathVisibility == PerspectiveMonitor.ObjectDeathVisiblity.AllInvisible)
        flag = this.m_CharacterLocomotion.FirstPersonPerspective;
      else if (this.m_DeathVisibility == PerspectiveMonitor.ObjectDeathVisiblity.ThirdPersonObjectDetermined)
      {
        ThirdPersonObject thirdPersonObject = this.m_RendererThirdPersonObjects[index];
        flag = this.m_CharacterLocomotion.FirstPersonPerspective && (UnityEngine.Object) thirdPersonObject != (UnityEngine.Object) null && !thirdPersonObject.FirstPersonVisibleOnDeath && !thirdPersonObject.ForceVisible;
      }
      this.m_Renderers[index].materials = flag ? this.m_InvisibleMaterials[index] : this.m_OriginalMaterials[index];
    }
    return true;
  }

  private void OnUnequipItem(Item item, int slotID)
  {
    if (!this.TryUpdateDeathMaterials(false))
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryUnequipItem", new Action<Item, int>(this.OnUnequipItem));
  }

  private void OnWillRespawn()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_GameObject, "OnInventoryUnequipItem", new Action<Item, int>(this.OnUnequipItem));
    for (int index = 0; index < this.m_Renderers.Count; ++index)
      this.m_Renderers[index].materials = !this.m_CharacterLocomotion.FirstPersonPerspective || (UnityEngine.Object) this.m_RendererThirdPersonObjects[index] == (UnityEngine.Object) null ? this.m_OriginalMaterials[index] : this.m_InvisibleMaterials[index];
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCameraChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item>((object) this.m_GameObject, "OnInventoryAddItem", new Action<Item>(this.OnAddItem));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnWillRespawn", new Action(this.OnWillRespawn));
  }

  public enum ObjectDeathVisiblity
  {
    AllInvisible,
    ThirdPersonObjectDetermined,
    AllVisible,
  }
}
