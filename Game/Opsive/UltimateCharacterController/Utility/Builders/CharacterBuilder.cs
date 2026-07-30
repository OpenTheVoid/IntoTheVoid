// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.Builders.CharacterBuilder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.AI;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Character.Identifiers;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.ThirdPersonController.Character;
using Opsive.UltimateCharacterController.Traits;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility.Builders;

public static class CharacterBuilder
{
  private const string c_MovingStateGUID = "527d884c54f1a4b4a82fed73411305a8";

  public static void BuildCharacter(
    GameObject character,
    bool addAnimator,
    RuntimeAnimatorController animatorController,
    string firstPersonMovementType,
    string thirdPersonMovementType,
    bool startFirstPersonPerspective,
    GameObject[] firstPersonHiddenObjects,
    Material invisibleShadowCasterMaterial,
    bool aiAgent)
  {
    if (firstPersonHiddenObjects != null)
    {
      for (int index1 = 0; index1 < firstPersonHiddenObjects.Length; ++index1)
      {
        if (!((UnityEngine.Object) firstPersonHiddenObjects[index1] == (UnityEngine.Object) null))
        {
          if (string.IsNullOrEmpty(thirdPersonMovementType))
          {
            Renderer[] components = firstPersonHiddenObjects[index1].GetComponents<Renderer>();
            for (int index2 = 0; index2 < components.Length; ++index2)
            {
              Material[] sharedMaterials = components[index2].sharedMaterials;
              for (int index3 = 0; index3 < sharedMaterials.Length; ++index3)
                sharedMaterials[index3] = invisibleShadowCasterMaterial;
              components[index2].sharedMaterials = sharedMaterials;
            }
          }
          else
            firstPersonHiddenObjects[index1].AddComponent<ThirdPersonObject>();
        }
      }
    }
    CharacterBuilder.AddEssentials(character, addAnimator, animatorController, !string.IsNullOrEmpty(firstPersonMovementType) && !string.IsNullOrEmpty(thirdPersonMovementType), invisibleShadowCasterMaterial, aiAgent);
    if (startFirstPersonPerspective)
    {
      if (!string.IsNullOrEmpty(thirdPersonMovementType))
        CharacterBuilder.AddMovementType(character, thirdPersonMovementType);
      if (string.IsNullOrEmpty(firstPersonMovementType))
        return;
      CharacterBuilder.AddMovementType(character, firstPersonMovementType);
    }
    else
    {
      if (!string.IsNullOrEmpty(firstPersonMovementType))
        CharacterBuilder.AddMovementType(character, firstPersonMovementType);
      if (string.IsNullOrEmpty(thirdPersonMovementType))
        return;
      CharacterBuilder.AddMovementType(character, thirdPersonMovementType);
    }
  }

  public static void AddEssentials(
    GameObject character,
    bool addAnimator,
    RuntimeAnimatorController animatorController,
    bool addPerspectiveMonitor,
    Material invisibleShadowCasterMaterial,
    bool aiAgent)
  {
    if (!aiAgent)
      character.tag = "Player";
    character.layer = LayerManager.Character;
    if ((UnityEngine.Object) character.GetComponent<CharacterLayerManager>() == (UnityEngine.Object) null)
      character.AddComponent<CharacterLayerManager>();
    Rigidbody rigidbody = character.GetComponent<Rigidbody>();
    if ((UnityEngine.Object) rigidbody == (UnityEngine.Object) null)
      rigidbody = character.AddComponent<Rigidbody>();
    rigidbody.useGravity = false;
    rigidbody.isKinematic = true;
    rigidbody.constraints = RigidbodyConstraints.FreezeAll;
    GameObject gameObject1 = (GameObject) null;
    if ((UnityEngine.Object) character.GetComponent<CharacterColliderBaseIdentifier>() == (UnityEngine.Object) null)
    {
      GameObject gameObject2 = new GameObject("Colliders");
      gameObject2.layer = LayerManager.Character;
      gameObject2.transform.SetParentOrigin(character.transform);
      gameObject1 = new GameObject("CapsuleCollider");
      gameObject1.layer = LayerManager.Character;
      gameObject1.transform.SetParentOrigin(gameObject2.transform);
      CapsuleCollider capsuleCollider = gameObject1.AddComponent<CapsuleCollider>();
      capsuleCollider.center = new Vector3(0.0f, 1f, 0.0f);
      capsuleCollider.height = 2f;
      capsuleCollider.radius = 0.4f;
    }
    if (addAnimator)
      CharacterBuilder.AddAnimator(character, animatorController, aiAgent);
    if ((UnityEngine.Object) character.GetComponent<UltimateCharacterLocomotion>() == (UnityEngine.Object) null)
      character.AddComponent<UltimateCharacterLocomotion>();
    if ((UnityEngine.Object) gameObject1 != (UnityEngine.Object) null)
    {
      CapsuleColliderPositioner colliderPositioner = gameObject1.AddComponent<CapsuleColliderPositioner>();
      colliderPositioner.FirstEndCapTarget = character.transform;
      Animator component = character.GetComponent<Animator>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      {
        Transform boneTransform = component.GetBoneTransform(HumanBodyBones.Head);
        if ((UnityEngine.Object) boneTransform != (UnityEngine.Object) null)
        {
          colliderPositioner.SecondEndCapTarget = boneTransform;
          colliderPositioner.RotationBone = colliderPositioner.PositionBone = component.GetBoneTransform(HumanBodyBones.Hips);
        }
      }
    }
    if (aiAgent)
    {
      CharacterBuilder.AddAIAgent(character);
    }
    else
    {
      CharacterBuilder.AddUnityInput(character);
      if ((UnityEngine.Object) character.GetComponent<UltimateCharacterLocomotionHandler>() == (UnityEngine.Object) null)
        character.AddComponent<UltimateCharacterLocomotionHandler>();
    }
    if (addPerspectiveMonitor && (UnityEngine.Object) character.GetComponent<PerspectiveMonitor>() == (UnityEngine.Object) null)
    {
      PerspectiveMonitor perspectiveMonitor = character.AddComponent<PerspectiveMonitor>();
      if ((UnityEngine.Object) perspectiveMonitor.InvisibleMaterial == (UnityEngine.Object) null)
        perspectiveMonitor.InvisibleMaterial = invisibleShadowCasterMaterial;
    }
    CharacterBuilder.SetRecursiveLayer(character, LayerManager.SubCharacter, LayerManager.Character);
  }

  public static void AddAnimator(
    GameObject character,
    RuntimeAnimatorController animatorController,
    bool aiAgent)
  {
    Animator animator;
    if ((UnityEngine.Object) (animator = character.GetComponent<Animator>()) == (UnityEngine.Object) null)
      animator = character.AddComponent<Animator>();
    animator.runtimeAnimatorController = animatorController;
    if (!aiAgent)
      animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
    if (!((UnityEngine.Object) character.GetComponent<AnimatorMonitor>() == (UnityEngine.Object) null))
      return;
    character.AddComponent<AnimatorMonitor>();
  }

  public static void RemoveAnimator(GameObject character)
  {
    Animator component1 = character.GetComponent<Animator>();
    if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component1, true);
    AnimatorMonitor component2 = character.GetComponent<AnimatorMonitor>();
    if (!((UnityEngine.Object) component2 != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component2, true);
  }

  private static void SetRecursiveLayer(GameObject gameObject, int layer, int characterLayer)
  {
    int childCount = gameObject.transform.childCount;
    for (int index = 0; index < gameObject.transform.childCount; ++index)
    {
      Transform child = gameObject.transform.GetChild(index);
      if (child.gameObject.layer != characterLayer && !((UnityEngine.Object) child.GetComponent<ItemPlacement>() != (UnityEngine.Object) null))
      {
        child.gameObject.layer = layer;
        CharacterBuilder.SetRecursiveLayer(child.gameObject, layer, characterLayer);
      }
    }
  }

  public static void RemoveEssentials(GameObject character)
  {
    Rigidbody component1 = character.GetComponent<Rigidbody>();
    if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component1, true);
    CharacterColliderBaseIdentifier component2 = character.GetComponent<CharacterColliderBaseIdentifier>();
    if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component2, true);
    UltimateCharacterLocomotion component3 = character.GetComponent<UltimateCharacterLocomotion>();
    if ((UnityEngine.Object) component3 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component3, true);
    UltimateCharacterLocomotionHandler component4 = character.GetComponent<UltimateCharacterLocomotionHandler>();
    if ((UnityEngine.Object) component4 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component4, true);
    LocalLookSource component5 = character.GetComponent<LocalLookSource>();
    if ((UnityEngine.Object) component5 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component5, true);
    CharacterLayerManager component6 = character.GetComponent<CharacterLayerManager>();
    if ((UnityEngine.Object) component6 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component6, true);
    PerspectiveMonitor component7 = character.GetComponent<PerspectiveMonitor>();
    if (!((UnityEngine.Object) component7 != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component7, true);
  }

  public static void AddMovementType(GameObject character, string movementType)
  {
    UltimateCharacterLocomotion component = character.GetComponent<UltimateCharacterLocomotion>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    System.Type type = System.Type.GetType(movementType);
    component.DeserializeMovementTypes();
    MovementType[] movementTypes = component.MovementTypes;
    bool flag = true;
    if (movementTypes != null)
    {
      for (int index = 0; index < movementTypes.Length; ++index)
      {
        if (movementTypes[index].GetType() == type)
          flag = false;
      }
    }
    if (flag)
    {
      List<MovementType> movementTypeList = new List<MovementType>();
      if (movementTypes != null)
        movementTypeList.AddRange((IEnumerable<MovementType>) movementTypes);
      MovementType instance = Activator.CreateInstance(type) as MovementType;
      movementTypeList.Add(instance);
      component.MovementTypes = movementTypeList.ToArray();
      component.MovementTypeData = Serialization.Serialize<MovementType>((IList<MovementType>) movementTypeList);
      if (Application.isPlaying)
      {
        instance.Initialize(component);
        instance.Awake();
      }
    }
    component.SetMovementType(type);
  }

  public static void BuildCharacterComponents(
    GameObject character,
    bool aiAgent,
    bool addItems,
    ItemCollection itemCollection,
    bool firstPersonItems,
    bool addHealth,
    bool addUnityIK,
    bool addFootEffects,
    bool addStandardAbilities,
    bool addNavMeshAgent)
  {
    if (addItems)
      CharacterBuilder.AddItemSupport(character, itemCollection, aiAgent, firstPersonItems);
    if (addHealth)
      CharacterBuilder.AddHealth(character);
    if (addUnityIK)
      CharacterBuilder.AddUnityIK(character);
    if (addFootEffects)
      CharacterBuilder.AddFootEffects(character);
    if (addStandardAbilities)
    {
      UltimateCharacterLocomotion component = character.GetComponent<UltimateCharacterLocomotion>();
      AbilityBuilder.AddAbility(component, typeof (Jump));
      AbilityBuilder.AddAbility(component, typeof (Fall));
      AbilityBuilder.AddAbility(component, typeof (MoveTowards));
      AbilityBuilder.AddAbility(component, typeof (SpeedChange));
      AbilityBuilder.AddAbility(component, typeof (HeightChange));
      if (aiAgent)
      {
        Ability[] abilities = component.GetAbilities<Ability>();
        for (int index = 0; index < abilities.Length; ++index)
        {
          if (abilities[index].StartType != Ability.AbilityStartType.Automatic && abilities[index].StartType != Ability.AbilityStartType.Manual)
            abilities[index].StartType = Ability.AbilityStartType.Manual;
          if (abilities[index].StopType != Ability.AbilityStopType.Automatic && abilities[index].StopType != Ability.AbilityStopType.Manual)
            abilities[index].StopType = Ability.AbilityStopType.Manual;
          if (abilities[index] is Use)
            abilities[index].StopType = Ability.AbilityStopType.Manual;
        }
        AbilityBuilder.SerializeAbilities(component);
      }
    }
    if (addNavMeshAgent)
    {
      UltimateCharacterLocomotion component1 = character.GetComponent<UltimateCharacterLocomotion>();
      Ability[] abilities = component1.Abilities;
      int index1 = abilities != null ? abilities.Length : 0;
      if (abilities != null)
      {
        for (int index2 = 0; index2 < abilities.Length; ++index2)
        {
          if (abilities[index2] is SpeedChange)
          {
            index1 = index2;
            break;
          }
        }
      }
      AbilityBuilder.AddAbility(component1, typeof (NavMeshAgentMovement), index1);
      NavMeshAgent component2 = character.GetComponent<NavMeshAgent>();
      if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
        component2.stoppingDistance = 0.1f;
    }
    if (!addItems)
      return;
    UltimateCharacterLocomotion component3 = character.GetComponent<UltimateCharacterLocomotion>();
    AbilityBuilder.AddItemAbility(component3, typeof (Reload));
    AbilityBuilder.AddItemAbility(component3, typeof (Use));
    AbilityBuilder.AddItemAbility(component3, typeof (EquipUnequip));
    AbilityBuilder.AddItemAbility(component3, typeof (ToggleEquip));
    AbilityBuilder.AddItemAbility(component3, typeof (EquipNext));
    AbilityBuilder.AddItemAbility(component3, typeof (EquipPrevious));
    AbilityBuilder.AddItemAbility(component3, typeof (EquipScroll));
    AbilityBuilder.AddItemAbility(component3, typeof (Aim));
    if (aiAgent)
    {
      ItemAbility[] abilities = component3.GetAbilities<ItemAbility>();
      for (int index = 0; index < abilities.Length; ++index)
      {
        if (abilities[index].StartType != Ability.AbilityStartType.Automatic && abilities[index].StartType != Ability.AbilityStartType.Manual)
          abilities[index].StartType = Ability.AbilityStartType.Manual;
        if (abilities[index].StopType != Ability.AbilityStopType.Automatic && abilities[index].StopType != Ability.AbilityStopType.Manual)
          abilities[index].StopType = Ability.AbilityStopType.Manual;
      }
      AbilityBuilder.SerializeItemAbilities(component3);
    }
    AbilityBuilder.AddAbility(component3, typeof (ItemEquipVerifier));
    AbilityBuilder.SerializeAbilities(component3);
  }

  public static void AddAIAgent(GameObject character)
  {
    if ((UnityEngine.Object) character.GetComponent<LocalLookSource>() == (UnityEngine.Object) null)
      character.AddComponent<LocalLookSource>();
    UltimateCharacterLocomotionHandler component1 = character.GetComponent<UltimateCharacterLocomotionHandler>();
    if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component1, true);
    ItemHandler component2 = character.GetComponent<ItemHandler>();
    if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component2, true);
    CharacterBuilder.RemoveUnityInput(character);
  }

  public static void RemoveAIAgent(GameObject character)
  {
    LocalLookSource component1 = character.GetComponent<LocalLookSource>();
    if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component1, true);
    if ((UnityEngine.Object) character.GetComponent<UltimateCharacterLocomotionHandler>() == (UnityEngine.Object) null)
      character.AddComponent<UltimateCharacterLocomotionHandler>();
    if ((UnityEngine.Object) character.GetComponent<ItemHandler>() == (UnityEngine.Object) null)
      character.AddComponent<ItemHandler>();
    CharacterBuilder.AddUnityInput(character);
    AbilityBuilder.RemoveAbility<NavMeshAgentMovement>(character.GetComponent<UltimateCharacterLocomotion>());
    NavMeshAgent component2 = character.GetComponent<NavMeshAgent>();
    if (!((UnityEngine.Object) component2 != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component2, true);
  }

  public static void AddUnityInput(GameObject character)
  {
    if (!((UnityEngine.Object) character.GetComponent<UnityInput>() == (UnityEngine.Object) null))
      return;
    character.AddComponent<UnityInput>();
  }

  public static void RemoveUnityInput(GameObject character)
  {
    UnityInput component = character.GetComponent<UnityInput>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component, true);
  }

  public static void AddItemSupport(
    GameObject character,
    ItemCollection itemCollection,
    bool aiAgent,
    bool firstPersonItems)
  {
    if ((UnityEngine.Object) character.GetComponent<AnimatorMonitor>() == (UnityEngine.Object) null)
      character.AddComponent<AnimatorMonitor>();
    if ((UnityEngine.Object) character.GetComponentInChildren<ItemPlacement>() == (UnityEngine.Object) null)
      new GameObject("Items")
      {
        transform = {
          parent = character.transform
        }
      }.AddComponent<ItemPlacement>();
    Animator component = character.GetComponent<Animator>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null && (UnityEngine.Object) component.GetBoneTransform(HumanBodyBones.Head) != (UnityEngine.Object) null)
    {
      Transform boneTransform1 = component.GetBoneTransform(HumanBodyBones.LeftHand);
      Transform boneTransform2 = component.GetBoneTransform(HumanBodyBones.RightHand);
      if ((UnityEngine.Object) boneTransform1 != (UnityEngine.Object) null && (UnityEngine.Object) boneTransform2 != (UnityEngine.Object) null)
      {
        if ((UnityEngine.Object) boneTransform1.GetComponentInChildren<ItemSlot>() == (UnityEngine.Object) null)
        {
          GameObject gameObject = new GameObject("Items");
          gameObject.transform.SetParentOrigin(boneTransform1.transform);
          gameObject.AddComponent<ItemSlot>().ID = 1;
        }
        if ((UnityEngine.Object) boneTransform2.GetComponentInChildren<ItemSlot>() == (UnityEngine.Object) null)
        {
          GameObject gameObject = new GameObject("Items");
          gameObject.transform.SetParentOrigin(boneTransform2.transform);
          gameObject.AddComponent<ItemSlot>();
        }
      }
    }
    if ((UnityEngine.Object) character.GetComponent<Opsive.UltimateCharacterController.Inventory.Inventory>() == (UnityEngine.Object) null)
      character.AddComponent<Opsive.UltimateCharacterController.Inventory.Inventory>();
    ItemSetManager itemSetManager;
    if ((UnityEngine.Object) (itemSetManager = character.GetComponent<ItemSetManager>()) == (UnityEngine.Object) null)
      itemSetManager = character.AddComponent<ItemSetManager>();
    itemSetManager.ItemCollection = itemCollection;
    if (aiAgent || !((UnityEngine.Object) character.GetComponent<ItemHandler>() == (UnityEngine.Object) null))
      return;
    character.AddComponent<ItemHandler>();
  }

  public static void RemoveItemSupport(GameObject character)
  {
    if ((UnityEngine.Object) character.GetComponent<ItemHandler>() != (UnityEngine.Object) null && (UnityEngine.Object) character.GetComponent<Animator>() == (UnityEngine.Object) null)
      character.AddComponent<Animator>();
    ItemHandler component1 = character.GetComponent<ItemHandler>();
    if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component1, true);
    ItemPlacement componentInChildren = character.GetComponentInChildren<ItemPlacement>();
    if ((UnityEngine.Object) componentInChildren != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) componentInChildren.gameObject, true);
    ItemSlot[] componentsInChildren = character.GetComponentsInChildren<ItemSlot>();
    if (componentsInChildren != null && componentsInChildren.Length != 0)
    {
      for (int index = componentsInChildren.Length - 1; index >= 0; --index)
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) componentsInChildren[index].gameObject, true);
    }
    Opsive.UltimateCharacterController.Inventory.Inventory component2 = character.GetComponent<Opsive.UltimateCharacterController.Inventory.Inventory>();
    if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component2, true);
    ItemSetManager component3 = character.GetComponent<ItemSetManager>();
    if (!((UnityEngine.Object) component3 != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component3, true);
  }

  public static void AddHealth(GameObject character)
  {
    if ((UnityEngine.Object) character.GetComponent<AttributeManager>() == (UnityEngine.Object) null)
      character.AddComponent<AttributeManager>();
    if ((UnityEngine.Object) character.GetComponent<CharacterHealth>() == (UnityEngine.Object) null)
      character.AddComponent<CharacterHealth>();
    if (!((UnityEngine.Object) character.GetComponent<CharacterRespawner>() == (UnityEngine.Object) null))
      return;
    character.AddComponent<CharacterRespawner>();
  }

  public static void RemoveHealth(GameObject character)
  {
    CharacterHealth component1 = character.GetComponent<CharacterHealth>();
    if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component1, true);
    AttributeManager component2 = character.GetComponent<AttributeManager>();
    if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component2, true);
    CharacterRespawner component3 = character.GetComponent<CharacterRespawner>();
    if (!((UnityEngine.Object) component3 != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component3, true);
  }

  public static void AddUnityIK(GameObject character)
  {
    if (!((UnityEngine.Object) character.GetComponent<CharacterIK>() == (UnityEngine.Object) null))
      return;
    character.AddComponent<CharacterIK>();
  }

  public static void RemoveUnityIK(GameObject character)
  {
    CharacterIK component = character.GetComponent<CharacterIK>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component, true);
  }

  public static void AddFootEffects(GameObject character)
  {
    if (!((UnityEngine.Object) character.GetComponent<CharacterFootEffects>() == (UnityEngine.Object) null))
      return;
    character.AddComponent<CharacterFootEffects>().InitializeHumanoidFeet();
  }

  public static void RemoveFootEffects(GameObject character)
  {
    CharacterFootEffects component = character.GetComponent<CharacterFootEffects>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) component, true);
  }
}
