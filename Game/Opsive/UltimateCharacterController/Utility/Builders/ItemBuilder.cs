// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.Builders.ItemBuilder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Character.Identifiers;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.Objects.ItemAssist;
using Opsive.UltimateCharacterController.ThirdPersonController.Items;
using Opsive.UltimateCharacterController.Traits;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility.Builders;

public class ItemBuilder
{
  public static GameObject BuildItem(
    string name,
    ItemDefinitionBase itemDefinition,
    int animatorItemID,
    GameObject character,
    int slotID,
    bool addToDefaultLoadout,
    bool addFirstPersonPerspective,
    GameObject firstPersonObject,
    RuntimeAnimatorController firstPersonObjectAnimatorController,
    GameObject firstPersonVisibleItem,
    ItemSlot firstPersonItemSlot,
    RuntimeAnimatorController firstPersonVisibleItemAnimatorController,
    bool addThirdPersonPerspective,
    GameObject thirdPersonObject,
    ItemSlot thirdPersonItemSlot,
    RuntimeAnimatorController thirdPersonObjectAnimatorController,
    Material invisibleShadowCasterMaterial,
    ItemBuilder.ActionType actionType,
    ItemDefinitionBase actionItemDefinition)
  {
    GameObject itemGameObject = new GameObject(name);
    int slotID1 = (UnityEngine.Object) character == (UnityEngine.Object) null || (UnityEngine.Object) firstPersonItemSlot == (UnityEngine.Object) null && (UnityEngine.Object) thirdPersonItemSlot == (UnityEngine.Object) null ? slotID : ((UnityEngine.Object) firstPersonItemSlot != (UnityEngine.Object) null ? firstPersonItemSlot.ID : thirdPersonItemSlot.ID);
    if ((UnityEngine.Object) character != (UnityEngine.Object) null)
    {
      ItemPlacement componentInChildren = character.GetComponentInChildren<ItemPlacement>();
      if ((UnityEngine.Object) componentInChildren == (UnityEngine.Object) null)
      {
        Debug.LogError((object) $"Error: Unable to find the ItemPlacement component within {character.name}.");
        return (GameObject) null;
      }
      itemGameObject.transform.SetParentOrigin(componentInChildren.transform);
      if ((UnityEngine.Object) itemDefinition != (UnityEngine.Object) null & addToDefaultLoadout)
      {
        Opsive.UltimateCharacterController.Inventory.Inventory component1 = character.GetComponent<Opsive.UltimateCharacterController.Inventory.Inventory>();
        ItemDefinitionAmount[] array = component1.DefaultLoadout ?? new ItemDefinitionAmount[0];
        bool flag1 = false;
        for (int index = 0; index < array.Length; ++index)
        {
          if ((UnityEngine.Object) array[index].ItemDefinition == (UnityEngine.Object) itemDefinition)
          {
            ++array[index].Amount;
            flag1 = true;
            break;
          }
        }
        if (!flag1)
        {
          Array.Resize<ItemDefinitionAmount>(ref array, array.Length + 1);
          array[array.Length - 1] = new ItemDefinitionAmount(itemDefinition, 1);
        }
        if ((UnityEngine.Object) actionItemDefinition != (UnityEngine.Object) null)
        {
          bool flag2 = false;
          for (int index = 0; index < array.Length; ++index)
          {
            if ((UnityEngine.Object) array[index].ItemDefinition == (UnityEngine.Object) actionItemDefinition)
            {
              flag2 = true;
              break;
            }
          }
          if (!flag2)
          {
            Array.Resize<ItemDefinitionAmount>(ref array, array.Length + 1);
            array[array.Length - 1] = new ItemDefinitionAmount(actionItemDefinition, 100);
          }
        }
        component1.DefaultLoadout = array;
        ItemSetManager component2 = character.GetComponent<ItemSetManager>();
        if ((UnityEngine.Object) component2 != (UnityEngine.Object) null && itemDefinition.GetItemCategory() != null)
        {
          component2.Initialize(false);
          int index1 = component2.CategoryToIndex(itemDefinition.GetItemCategory());
          if (index1 > -1)
          {
            CategoryItemSet categoryItemSet = component2.CategoryItemSets[index1];
            bool flag3 = false;
            for (int index2 = 0; index2 < categoryItemSet.ItemSetList.Count; ++index2)
            {
              if ((UnityEngine.Object) categoryItemSet.ItemSetList[index2].Slots[slotID1] == (UnityEngine.Object) itemDefinition)
              {
                flag3 = true;
                break;
              }
            }
            if (!flag3)
              categoryItemSet.ItemSetList.Add(new ItemSet(Mathf.Max(component1.SlotCount, slotID1 + 1), slotID1, itemDefinition, (IItemIdentifier) null, string.Empty));
          }
        }
      }
    }
    Item obj = itemGameObject.AddComponent<Item>();
    obj.ItemDefinition = itemDefinition;
    obj.SlotID = slotID1;
    obj.AnimatorItemID = animatorItemID;
    if (addThirdPersonPerspective)
      ItemBuilder.AddThirdPersonObject(character, name, itemGameObject, ref thirdPersonObject, thirdPersonItemSlot, thirdPersonObjectAnimatorController, invisibleShadowCasterMaterial, !addFirstPersonPerspective || (UnityEngine.Object) firstPersonObject != (UnityEngine.Object) null || (UnityEngine.Object) firstPersonVisibleItem != (UnityEngine.Object) null);
    ItemBuilder.AddAction(itemGameObject, firstPersonObject, firstPersonVisibleItem, thirdPersonObject, actionType, actionItemDefinition);
    return itemGameObject;
  }

  private static Transform CreateGameObject(string name, Transform parent)
  {
    GameObject gameObject = new GameObject(name);
    gameObject.transform.SetParentOrigin(parent);
    return gameObject.transform;
  }

  public static void AddThirdPersonObject(
    GameObject character,
    string name,
    GameObject itemGameObject,
    ref GameObject thirdPersonObject,
    ItemSlot thirdPersonItemSlot,
    RuntimeAnimatorController thirdPersonObjectAnimatorController,
    Material invisibleShadowCasterMaterial,
    bool defaultAddThirdPersonObject)
  {
    ThirdPersonPerspectiveItem personPerspectiveItem = itemGameObject.AddComponent<ThirdPersonPerspectiveItem>();
    if ((UnityEngine.Object) thirdPersonObject != (UnityEngine.Object) null)
    {
      thirdPersonObject = UnityEngine.Object.Instantiate<GameObject>(thirdPersonObject);
      thirdPersonObject.name = ((UnityEngine.Object) character == (UnityEngine.Object) null ? "Third Person " : "") + name;
      personPerspectiveItem.Object = thirdPersonObject;
      bool flag = defaultAddThirdPersonObject;
      if ((UnityEngine.Object) character != (UnityEngine.Object) null && !flag)
      {
        UltimateCharacterLocomotion component = character.GetComponent<UltimateCharacterLocomotion>();
        MovementType[] serializedMovementTypes = component.GetSerializedMovementTypes();
        if (serializedMovementTypes != null)
        {
          for (int index = 0; index < serializedMovementTypes.Length; ++index)
          {
            if (component.MovementTypes[index].GetType().FullName.Contains("ThirdPerson"))
            {
              flag = true;
              break;
            }
          }
        }
      }
      if (flag)
      {
        thirdPersonObject.AddComponent<ThirdPersonObject>();
      }
      else
      {
        Renderer[] componentsInChildren = thirdPersonObject.GetComponentsInChildren<Renderer>();
        for (int index1 = 0; index1 < componentsInChildren.Length; ++index1)
        {
          Material[] sharedMaterials = componentsInChildren[index1].sharedMaterials;
          for (int index2 = 0; index2 < sharedMaterials.Length; ++index2)
            sharedMaterials[index2] = invisibleShadowCasterMaterial;
          componentsInChildren[index1].sharedMaterials = sharedMaterials;
        }
      }
      if ((UnityEngine.Object) thirdPersonObject.GetComponent<AudioSource>() == (UnityEngine.Object) null)
      {
        AudioSource audioSource = thirdPersonObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.maxDistance = 20f;
      }
      if ((UnityEngine.Object) thirdPersonObjectAnimatorController != (UnityEngine.Object) null)
      {
        Animator animator;
        if ((UnityEngine.Object) (animator = thirdPersonObject.GetComponent<Animator>()) == (UnityEngine.Object) null)
          animator = thirdPersonObject.AddComponent<Animator>();
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        animator.runtimeAnimatorController = thirdPersonObjectAnimatorController;
        if ((UnityEngine.Object) thirdPersonObject.GetComponent<ChildAnimatorMonitor>() == (UnityEngine.Object) null)
          thirdPersonObject.AddComponent<ChildAnimatorMonitor>();
      }
      Transform parent = !((UnityEngine.Object) character != (UnityEngine.Object) null) ? itemGameObject.transform : thirdPersonItemSlot.transform;
      thirdPersonObject.transform.SetParentOrigin(parent);
      thirdPersonObject.transform.SetLayerRecursively(LayerManager.SubCharacter);
    }
    ItemBuilder.AddPropertiesToActions(itemGameObject, (GameObject) null, (GameObject) null, thirdPersonObject);
  }

  private static void AddPropertiesToActions(
    GameObject itemGameObject,
    GameObject firstPersonObject,
    GameObject firstPersonVisibleItem,
    GameObject thirdPersonObject)
  {
    ItemAction[] components = itemGameObject.GetComponents<ItemAction>();
    for (int index = 0; index < components.Length; ++index)
    {
      if (components[index] is ShootableWeapon)
        ItemBuilder.AddShootableWeaponProperties(itemGameObject, components[index].ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
      else if (components[index] is MeleeWeapon)
        ItemBuilder.AddMeleeWeaponProperties(itemGameObject, components[index].ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
      else if (components[index] is GrenadeItem)
        ItemBuilder.AddGrenadeItemProperties(itemGameObject, components[index].ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
      else if (components[index] is ThrowableItem)
        ItemBuilder.AddThrowableItemProperties(itemGameObject, components[index].ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
      else if (components[index] is Flashlight)
        ItemBuilder.AddFlashlightProperties(itemGameObject, components[index].ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
    }
  }

  public static void RemoveThirdPersonObject(ThirdPersonPerspectiveItem thirdPersonVisibleItem)
  {
    ThirdPersonItemProperties[] components = thirdPersonVisibleItem.GetComponents<ThirdPersonItemProperties>();
    for (int index = components.Length - 1; index > -1; --index)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) components[index], true);
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) thirdPersonVisibleItem.Object, true);
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) thirdPersonVisibleItem, true);
  }

  public static void AddAction(
    GameObject itemGameObject,
    GameObject firstPersonObject,
    GameObject firstPersonVisibleItem,
    GameObject thirdPersonObject,
    ItemBuilder.ActionType actionType,
    ItemDefinitionBase actionItemDefinition)
  {
    int num = -1;
    ItemAction[] components = itemGameObject.GetComponents<ItemAction>();
    for (int index = 0; index < components.Length; ++index)
    {
      if (components[index].ID > num)
        num = components[index].ID;
    }
    switch (actionType)
    {
      case ItemBuilder.ActionType.ShootableWeapon:
        ShootableWeapon shootableWeapon = itemGameObject.AddComponent<ShootableWeapon>();
        shootableWeapon.ID = num + 1;
        ItemBuilder.AddShootableWeaponProperties(itemGameObject, shootableWeapon.ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
        break;
      case ItemBuilder.ActionType.MeleeWeapon:
        MeleeWeapon meleeWeapon = itemGameObject.AddComponent<MeleeWeapon>();
        meleeWeapon.ID = num + 1;
        meleeWeapon.FaceTarget = false;
        ItemBuilder.AddMeleeWeaponProperties(itemGameObject, meleeWeapon.ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
        break;
      case ItemBuilder.ActionType.Shield:
        Shield shield = itemGameObject.AddComponent<Shield>();
        shield.ID = num + 1;
        itemGameObject.AddComponent<AttributeManager>().Attributes[0].Name = "Durability";
        ItemBuilder.AddShieldProperties(shield, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
        UltimateCharacterLocomotion componentInParent = itemGameObject.GetComponentInParent<UltimateCharacterLocomotion>();
        if (!((UnityEngine.Object) componentInParent != (UnityEngine.Object) null) || componentInParent.GetAbility<Block>() != null)
          break;
        AbilityBuilder.AddAbility(componentInParent, typeof (Block));
        break;
      case ItemBuilder.ActionType.MagicItem:
        MagicItem magicItem = itemGameObject.AddComponent<MagicItem>();
        Item component = itemGameObject.GetComponent<Item>();
        component.EquipEvent = new AnimationEventTrigger(false, 0.0f);
        component.UnequipEvent = new AnimationEventTrigger(false, 0.0f);
        ItemBuilder.AddMagicItemProperties(itemGameObject, magicItem.ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
        break;
      case ItemBuilder.ActionType.ThrowableItem:
        ThrowableItem throwableItem = itemGameObject.AddComponent<ThrowableItem>();
        throwableItem.ID = num + 1;
        throwableItem.CanEquipEmptyItem = false;
        ItemBuilder.AddThrowableItemProperties(itemGameObject, throwableItem.ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
        break;
      case ItemBuilder.ActionType.GrenadeItem:
        GrenadeItem grenadeItem = itemGameObject.AddComponent<GrenadeItem>();
        grenadeItem.ID = num + 1;
        grenadeItem.CanEquipEmptyItem = false;
        ItemBuilder.AddGrenadeItemProperties(itemGameObject, grenadeItem.ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
        break;
      case ItemBuilder.ActionType.Flashlight:
        Flashlight flashlight = itemGameObject.AddComponent<Flashlight>();
        flashlight.ID = num + 1;
        flashlight.UseEvent = new AnimationEventTrigger(false, 0.0f);
        flashlight.UseCompleteEvent = new AnimationEventTrigger(false, 0.0f);
        itemGameObject.AddComponent<AttributeManager>().Attributes[0].Name = "Battery";
        ItemBuilder.AddFlashlightProperties(itemGameObject, flashlight.ID, firstPersonObject, firstPersonVisibleItem, thirdPersonObject);
        break;
    }
  }

  private static void AddShootableWeaponProperties(
    GameObject itemGameObject,
    int actionID,
    GameObject firstPersonObject,
    GameObject firstPersonVisibleItem,
    GameObject thirdPersonObject)
  {
    if (!((UnityEngine.Object) thirdPersonObject != (UnityEngine.Object) null))
      return;
    ThirdPersonShootableWeaponProperties weaponProperties = itemGameObject.AddComponent<ThirdPersonShootableWeaponProperties>();
    weaponProperties.ActionID = actionID;
    weaponProperties.FirePointLocation = ItemBuilder.CreateGameObject("Fire Point", thirdPersonObject.transform);
    weaponProperties.MuzzleFlashLocation = ItemBuilder.CreateGameObject("Muzzle Flash", thirdPersonObject.transform);
    weaponProperties.ShellLocation = ItemBuilder.CreateGameObject("Shell Eject Point", thirdPersonObject.transform);
  }

  private static void AddMeleeWeaponProperties(
    GameObject itemGameObject,
    int actionID,
    GameObject firstPersonObject,
    GameObject firstPersonVisibleItem,
    GameObject thirdPersonObject)
  {
    UltimateCharacterLocomotion componentInParent = itemGameObject.GetComponentInParent<UltimateCharacterLocomotion>();
    if (!((UnityEngine.Object) thirdPersonObject != (UnityEngine.Object) null) && (!((UnityEngine.Object) componentInParent != (UnityEngine.Object) null) || !((UnityEngine.Object) componentInParent.GetComponent<Animator>() != (UnityEngine.Object) null)))
      return;
    ThirdPersonMeleeWeaponProperties weaponProperties = itemGameObject.AddComponent<ThirdPersonMeleeWeaponProperties>();
    weaponProperties.ActionID = actionID;
    if (!((UnityEngine.Object) thirdPersonObject != (UnityEngine.Object) null))
      return;
    BoxCollider boxCollider;
    if ((UnityEngine.Object) (boxCollider = thirdPersonObject.GetComponent<BoxCollider>()) == (UnityEngine.Object) null)
      boxCollider = thirdPersonObject.AddComponent<BoxCollider>();
    weaponProperties.Hitboxes = new MeleeWeapon.MeleeHitbox[1]
    {
      new MeleeWeapon.MeleeHitbox((Collider) boxCollider)
    };
  }

  private static void AddShieldProperties(
    Shield shield,
    GameObject firstPersonObject,
    GameObject firstPersonVisibleItem,
    GameObject thirdPersonObject)
  {
    if (!((UnityEngine.Object) thirdPersonObject != (UnityEngine.Object) null))
      return;
    thirdPersonObject.AddComponent<ShieldCollider>().Shield = shield;
    if (!((UnityEngine.Object) thirdPersonObject.GetComponent<BoxCollider>() == (UnityEngine.Object) null))
      return;
    thirdPersonObject.AddComponent<BoxCollider>();
  }

  private static void AddMagicItemProperties(
    GameObject itemGameObject,
    int actionID,
    GameObject firstPersonObject,
    GameObject firstPersonVisibleItem,
    GameObject thirdPersonObject)
  {
    UltimateCharacterLocomotion componentInParent = itemGameObject.GetComponentInParent<UltimateCharacterLocomotion>();
    if (!((UnityEngine.Object) thirdPersonObject != (UnityEngine.Object) null) && (!((UnityEngine.Object) componentInParent != (UnityEngine.Object) null) || !((UnityEngine.Object) componentInParent.GetComponent<Animator>() != (UnityEngine.Object) null)))
      return;
    ThirdPersonMagicItemProperties magicItemProperties = itemGameObject.AddComponent<ThirdPersonMagicItemProperties>();
    magicItemProperties.ActionID = actionID;
    magicItemProperties.OriginLocation = ItemBuilder.CreateGameObject("Origin", thirdPersonObject.transform);
  }

  private static void AddThrowableItemProperties(
    GameObject itemGameObject,
    int actionID,
    GameObject firstPersonObject,
    GameObject firstPersonVisibleItem,
    GameObject thirdPersonObject)
  {
    if ((UnityEngine.Object) thirdPersonObject != (UnityEngine.Object) null)
    {
      ThirdPersonThrowableItemProperties throwableItemProperties = itemGameObject.AddComponent<ThirdPersonThrowableItemProperties>();
      throwableItemProperties.ActionID = actionID;
      Transform transform1;
      Transform transform2 = transform1 = thirdPersonObject.transform;
      throwableItemProperties.TrajectoryLocation = transform1;
      throwableItemProperties.ThrowLocation = transform2;
    }
    itemGameObject.GetComponent<Item>().FullInventoryDrop = true;
  }

  private static void AddGrenadeItemProperties(
    GameObject itemGameObject,
    int actionID,
    GameObject firstPersonObject,
    GameObject firstPersonVisibleItem,
    GameObject thirdPersonObject)
  {
    if ((UnityEngine.Object) thirdPersonObject != (UnityEngine.Object) null)
    {
      ThirdPersonGrenadeItemProperties grenadeItemProperties = itemGameObject.AddComponent<ThirdPersonGrenadeItemProperties>();
      grenadeItemProperties.ActionID = actionID;
      Transform transform1;
      Transform transform2 = transform1 = thirdPersonObject.transform;
      grenadeItemProperties.TrajectoryLocation = transform1;
      grenadeItemProperties.ThrowLocation = transform2;
      if ((UnityEngine.Object) thirdPersonObject.GetComponent<Grenade>() != (UnityEngine.Object) null)
      {
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) thirdPersonObject.GetComponent<Grenade>(), true);
        if ((UnityEngine.Object) thirdPersonObject.GetComponent<Collider>() != (UnityEngine.Object) null)
          UnityEngine.Object.DestroyImmediate((UnityEngine.Object) thirdPersonObject.GetComponent<Collider>(), true);
      }
    }
    itemGameObject.GetComponent<Item>().FullInventoryDrop = true;
  }

  private static void AddFlashlightProperties(
    GameObject itemGameObject,
    int actionID,
    GameObject firstPersonObject,
    GameObject firstPersonVisibleItem,
    GameObject thirdPersonObject)
  {
    if (!((UnityEngine.Object) thirdPersonObject != (UnityEngine.Object) null))
      return;
    ThirdPersonFlashlightProperties flashlightProperties = itemGameObject.AddComponent<ThirdPersonFlashlightProperties>();
    flashlightProperties.ActionID = actionID;
    GameObject gameObject = new GameObject("Light", new System.Type[1]
    {
      typeof (Light)
    });
    gameObject.transform.SetParentOrigin(thirdPersonObject.transform);
    flashlightProperties.Light = gameObject;
  }

  public static void AddAction(
    GameObject itemGameObject,
    ItemBuilder.ActionType actionType,
    ItemDefinitionBase actionItemDefinition)
  {
    GameObject firstPersonObject = (GameObject) null;
    GameObject firstPersonVisibleItemGameObject = (GameObject) null;
    GameObject thirdPersonObject = (GameObject) null;
    ItemBuilder.PopulatePerspectiveObjects(itemGameObject, ref firstPersonObject, ref firstPersonVisibleItemGameObject, ref thirdPersonObject);
    ItemBuilder.AddAction(itemGameObject, firstPersonObject, firstPersonVisibleItemGameObject, thirdPersonObject, actionType, actionItemDefinition);
  }

  private static void PopulatePerspectiveObjects(
    GameObject itemGameObject,
    ref GameObject firstPersonObject,
    ref GameObject firstPersonVisibleItemGameObject,
    ref GameObject thirdPersonObject)
  {
    ThirdPersonPerspectiveItem component = itemGameObject.GetComponent<ThirdPersonPerspectiveItem>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    thirdPersonObject = component.Object;
  }

  public static void RemoveAction(ItemAction itemAction)
  {
    ItemBuilder.RemovePerspectiveProperties(itemAction.gameObject, itemAction.ID);
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) itemAction, true);
  }

  private static void RemovePerspectiveProperties(GameObject itemGameObject, int actionID)
  {
    ItemPerspectiveProperties[] components = itemGameObject.GetComponents<ItemPerspectiveProperties>();
    for (int index = components.Length - 1; index > -1; --index)
    {
      if (components[index].ActionID == actionID)
      {
        if (components[index] is IShootableWeaponPerspectiveProperties perspectiveProperties)
        {
          Transform firePointLocation = perspectiveProperties.FirePointLocation;
          if ((UnityEngine.Object) firePointLocation != (UnityEngine.Object) null)
            UnityEngine.Object.DestroyImmediate((UnityEngine.Object) firePointLocation.gameObject, true);
          Transform muzzleFlashLocation = perspectiveProperties.MuzzleFlashLocation;
          if ((UnityEngine.Object) muzzleFlashLocation != (UnityEngine.Object) null)
            UnityEngine.Object.DestroyImmediate((UnityEngine.Object) muzzleFlashLocation.gameObject, true);
          Transform shellLocation = perspectiveProperties.ShellLocation;
          if ((UnityEngine.Object) shellLocation != (UnityEngine.Object) null)
            UnityEngine.Object.DestroyImmediate((UnityEngine.Object) shellLocation.gameObject, true);
          Transform smokeLocation = perspectiveProperties.SmokeLocation;
          if ((UnityEngine.Object) smokeLocation != (UnityEngine.Object) null)
            UnityEngine.Object.DestroyImmediate((UnityEngine.Object) smokeLocation.gameObject, true);
        }
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) components[index], true);
      }
    }
  }

  public enum ActionType
  {
    ShootableWeapon,
    MeleeWeapon,
    Shield,
    MagicItem,
    ThrowableItem,
    GrenadeItem,
    Flashlight,
    Nothing,
  }
}
