// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.Builders.AbilityBuilder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility.Builders;

public static class AbilityBuilder
{
  private static Dictionary<System.Type, RequireComponent[]> s_RequiredComponents = new Dictionary<System.Type, RequireComponent[]>();
  private static Dictionary<System.Type, DefaultInputName[]> s_DefaultInputName = new Dictionary<System.Type, DefaultInputName[]>();
  private static Dictionary<System.Type, DefaultStartType> s_DefaultStartType = new Dictionary<System.Type, DefaultStartType>();
  private static Dictionary<System.Type, DefaultStopType> s_DefaultStopType = new Dictionary<System.Type, DefaultStopType>();
  private static Dictionary<System.Type, DefaultAbilityIndex> s_DefaultAbilityIndex = new Dictionary<System.Type, DefaultAbilityIndex>();
  private static Dictionary<System.Type, DefaultAbilityIntData> s_DefaultAbilityIntData = new Dictionary<System.Type, DefaultAbilityIntData>();
  private static Dictionary<System.Type, DefaultItemStateIndex> s_DefaultItemStateIndex = new Dictionary<System.Type, DefaultItemStateIndex>();
  private static Dictionary<System.Type, DefaultState> s_DefaultState = new Dictionary<System.Type, DefaultState>();
  private static Dictionary<System.Type, DefaultAllowPositionalInput> s_DefaultAllowPositionalInput = new Dictionary<System.Type, DefaultAllowPositionalInput>();
  private static Dictionary<System.Type, DefaultAllowRotationalInput> s_DefaultAllowRotationalInput = new Dictionary<System.Type, DefaultAllowRotationalInput>();
  private static Dictionary<System.Type, DefaultUseGravity> s_DefaultUseGravity = new Dictionary<System.Type, DefaultUseGravity>();
  private static Dictionary<System.Type, DefaultUseRootMotionPosition> s_DefaultUseRootMotionPosition = new Dictionary<System.Type, DefaultUseRootMotionPosition>();
  private static Dictionary<System.Type, DefaultUseRootMotionRotation> s_DefaultUseRootMotionRotation = new Dictionary<System.Type, DefaultUseRootMotionRotation>();
  private static Dictionary<System.Type, DefaultDetectHorizontalCollisions> s_DefaultDetectHorizontalCollisions = new Dictionary<System.Type, DefaultDetectHorizontalCollisions>();
  private static Dictionary<System.Type, DefaultDetectVerticalCollisions> s_DefaultDetectVerticalCollisions = new Dictionary<System.Type, DefaultDetectVerticalCollisions>();
  private static Dictionary<System.Type, DefaultObjectDetection> s_DefaultObjectDetection = new Dictionary<System.Type, DefaultObjectDetection>();
  private static Dictionary<System.Type, DefaultUseLookDirection> s_DefaultUseLookDirection = new Dictionary<System.Type, DefaultUseLookDirection>();
  private static Dictionary<System.Type, DefaultCastOffset> s_DefaultCastOffset = new Dictionary<System.Type, DefaultCastOffset>();
  private static Dictionary<System.Type, DefaultEquippedSlots> s_DefaultEquippedSlots = new Dictionary<System.Type, DefaultEquippedSlots>();
  private static Dictionary<System.Type, DefaultReequipSlots> s_DefaultReequipSlots = new Dictionary<System.Type, DefaultReequipSlots>();
  private static Dictionary<System.Type, AddState[]> s_AddStates = new Dictionary<System.Type, AddState[]>();

  public static Ability AddAbility(
    UltimateCharacterLocomotion characterLocomotion,
    System.Type abilityType)
  {
    if (typeof (ItemAbility).IsAssignableFrom(abilityType))
      return (Ability) AbilityBuilder.AddItemAbility(characterLocomotion, abilityType);
    Ability[] serializedAbilities = characterLocomotion.GetSerializedAbilities();
    int length = serializedAbilities == null ? 0 : serializedAbilities.Length;
    return AbilityBuilder.AddAbility(characterLocomotion, abilityType, length);
  }

  public static Ability AddAbility(
    UltimateCharacterLocomotion characterLocomotion,
    System.Type abilityType,
    int index)
  {
    Ability[] array = characterLocomotion.GetSerializedAbilities();
    if (array == null)
      array = new Ability[1];
    else
      Array.Resize<Ability>(ref array, array.Length + 1);
    Ability instance = Activator.CreateInstance(abilityType) as Ability;
    AbilityBuilder.SetAbilityDefaultValues(instance);
    for (int index1 = array.Length - 1; index1 > index; --index1)
      array[index1] = array[index1 - 1];
    array[index] = instance;
    characterLocomotion.Abilities = array;
    AbilityBuilder.SerializeAbilities(characterLocomotion);
    RequireComponent[] requiredComponents = AbilityBuilder.GetRequiredComponents(abilityType);
    if (requiredComponents != null && requiredComponents.Length != 0)
    {
      for (int index2 = 0; index2 < requiredComponents.Length; ++index2)
        characterLocomotion.gameObject.AddComponent(requiredComponents[index2].m_Type0);
    }
    return instance;
  }

  public static ItemAbility AddItemAbility(
    UltimateCharacterLocomotion characterLocomotion,
    System.Type abilityType)
  {
    ItemAbility[] serializedItemAbilities = characterLocomotion.GetSerializedItemAbilities();
    int length = serializedItemAbilities == null ? 0 : serializedItemAbilities.Length;
    return AbilityBuilder.AddItemAbility(characterLocomotion, abilityType, length);
  }

  public static ItemAbility AddItemAbility(
    UltimateCharacterLocomotion characterLocomotion,
    System.Type abilityType,
    int index)
  {
    ItemAbility[] array = characterLocomotion.GetSerializedItemAbilities();
    if (array == null)
      array = new ItemAbility[1];
    else
      Array.Resize<ItemAbility>(ref array, array.Length + 1);
    ItemAbility instance = Activator.CreateInstance(abilityType) as ItemAbility;
    AbilityBuilder.SetAbilityDefaultValues((Ability) instance);
    for (int index1 = array.Length - 1; index1 > index; --index1)
      array[index1] = array[index1 - 1];
    array[array.Length - 1] = instance;
    characterLocomotion.ItemAbilities = array;
    AbilityBuilder.SerializeItemAbilities(characterLocomotion);
    return instance;
  }

  public static void SerializeAbilities(UltimateCharacterLocomotion characterLocomotion)
  {
    List<Ability> abilityList = characterLocomotion.Abilities == null ? new List<Ability>() : new List<Ability>((IEnumerable<Ability>) characterLocomotion.Abilities);
    characterLocomotion.AbilityData = Serialization.Serialize<Ability>((IList<Ability>) abilityList);
    characterLocomotion.Abilities = abilityList.ToArray();
  }

  public static void SerializeItemAbilities(UltimateCharacterLocomotion characterLocomotion)
  {
    List<ItemAbility> itemAbilityList = characterLocomotion.ItemAbilities == null ? new List<ItemAbility>() : new List<ItemAbility>((IEnumerable<ItemAbility>) characterLocomotion.ItemAbilities);
    characterLocomotion.ItemAbilityData = Serialization.Serialize<ItemAbility>((IList<ItemAbility>) itemAbilityList);
    characterLocomotion.ItemAbilities = itemAbilityList.ToArray();
  }

  public static void RemoveAbility<T>(UltimateCharacterLocomotion characterLocomotion) where T : Ability
  {
    T ability = characterLocomotion.GetAbility<T>();
    if ((object) ability == null)
      return;
    AbilityBuilder.RemoveAbility(characterLocomotion, (Ability) ability);
  }

  public static void RemoveAbility(UltimateCharacterLocomotion characterLocomotion, Ability ability)
  {
    if (ability == null)
      return;
    if (typeof (ItemAbility).IsAssignableFrom(ability.GetType()))
    {
      AbilityBuilder.RemoveItemAbility(characterLocomotion, ability);
    }
    else
    {
      Ability[] abilityArray = new Ability[characterLocomotion.Abilities.Length - 1];
      int index1 = 0;
      for (int index2 = 0; index2 < characterLocomotion.Abilities.Length; ++index2)
      {
        if (characterLocomotion.Abilities[index2] != ability)
        {
          abilityArray[index1] = characterLocomotion.Abilities[index2];
          ++index1;
        }
      }
      characterLocomotion.Abilities = abilityArray;
      AbilityBuilder.SerializeAbilities(characterLocomotion);
    }
  }

  public static void RemoveItemAbility(
    UltimateCharacterLocomotion characterLocomotion,
    Ability ability)
  {
    ItemAbility[] itemAbilityArray = new ItemAbility[characterLocomotion.ItemAbilities.Length - 1];
    int index1 = 0;
    for (int index2 = 0; index2 < characterLocomotion.ItemAbilities.Length; ++index2)
    {
      if (characterLocomotion.ItemAbilities[index2] != ability)
        itemAbilityArray[index1] = characterLocomotion.ItemAbilities[index2];
    }
    characterLocomotion.ItemAbilities = itemAbilityArray;
    AbilityBuilder.SerializeItemAbilities(characterLocomotion);
  }

  private static RequireComponent[] GetRequiredComponents(System.Type type)
  {
    RequireComponent[] customAttributes;
    if (AbilityBuilder.s_RequiredComponents.TryGetValue(type, out customAttributes))
      return customAttributes;
    if (type.GetCustomAttributes(typeof (RequireComponent), true).Length != 0)
      customAttributes = type.GetCustomAttributes(typeof (RequireComponent), true) as RequireComponent[];
    AbilityBuilder.s_RequiredComponents.Add(type, customAttributes);
    return customAttributes;
  }

  private static void SetAbilityDefaultValues(Ability ability)
  {
    System.Type type = ability.GetType();
    DefaultInputName[] defaultInputNames = AbilityBuilder.GetDefaultInputNames(type);
    if (defaultInputNames != null && defaultInputNames.Length != 0)
    {
      ability.InputNames = new string[defaultInputNames.Length];
      for (int index = 0; index < defaultInputNames.Length; ++index)
        ability.InputNames[defaultInputNames[index].Index] = defaultInputNames[index].InputName;
    }
    DefaultStartType defaultStartType = AbilityBuilder.GetDefaultStartType(type);
    if (defaultStartType != null)
      ability.StartType = defaultStartType.StartType;
    DefaultStopType defaultStopType = AbilityBuilder.GetDefaultStopType(type);
    if (defaultStopType != null)
      ability.StopType = defaultStopType.StopType;
    DefaultAbilityIndex defaultAbilityIndex = AbilityBuilder.GetDefaultAbilityIndex(type);
    if (defaultAbilityIndex != null)
      ability.AbilityIndexParameter = defaultAbilityIndex.Value;
    DefaultAbilityIntData defaultAbilityIntData = AbilityBuilder.GetDefaultAbilityIntData(type);
    if (defaultAbilityIntData != null)
      ability.AbilityIntData = defaultAbilityIntData.Value;
    DefaultState defaultState = AbilityBuilder.GetDefaultState(type);
    if (defaultState != null)
      ability.State = defaultState.Value;
    if (typeof (ItemAbility).IsAssignableFrom(type))
    {
      DefaultItemStateIndex defaultItemStateIndex = AbilityBuilder.GetDefaultItemStateIndex(type);
      if (defaultItemStateIndex != null)
        (ability as ItemAbility).ItemStateIndex = defaultItemStateIndex.Value;
    }
    DefaultAllowPositionalInput allowPositionalInput = AbilityBuilder.GetDefaultAllowPositionalInput(type);
    if (allowPositionalInput != null)
      ability.AllowPositionalInput = allowPositionalInput.Value;
    DefaultAllowRotationalInput allowRotationalInput = AbilityBuilder.GetDefaultAllowRotationalInput(type);
    if (allowRotationalInput != null)
      ability.AllowRotationalInput = allowRotationalInput.Value;
    DefaultUseGravity defaultUseGravity = AbilityBuilder.GetDefaultUseGravity(type);
    if (defaultUseGravity != null)
      ability.UseGravity = defaultUseGravity.Value;
    DefaultUseRootMotionPosition rootMotionPosition = AbilityBuilder.GetDefaultUseRootMotionPosition(type);
    if (rootMotionPosition != null)
      ability.UseRootMotionPosition = rootMotionPosition.Value;
    DefaultUseRootMotionRotation rootMotionRotation = AbilityBuilder.GetDefaultUseRootMotionRotation(type);
    if (rootMotionRotation != null)
      ability.UseRootMotionRotation = rootMotionRotation.Value;
    DefaultDetectHorizontalCollisions horizontalCollisions = AbilityBuilder.GetDefaultDetectHorizontalCollisions(type);
    if (horizontalCollisions != null)
      ability.DetectHorizontalCollisions = horizontalCollisions.Value;
    DefaultDetectVerticalCollisions verticalCollisions = AbilityBuilder.GetDefaultDetectVerticalCollisions(type);
    if (verticalCollisions != null)
      ability.DetectVerticalCollisions = verticalCollisions.Value;
    if (!(ability is DetectObjectAbilityBase))
      return;
    DefaultObjectDetection defaultObjectDetection = AbilityBuilder.GetDefaultObjectDetection(type);
    if (defaultObjectDetection != null)
    {
      (ability as DetectObjectAbilityBase).ObjectDetection = defaultObjectDetection.Value;
      if ((defaultObjectDetection.Value & DetectObjectAbilityBase.ObjectDetectionMode.Trigger) != (DetectObjectAbilityBase.ObjectDetectionMode) 0)
      {
        DetectObjectAbilityBase objectAbilityBase = ability as DetectObjectAbilityBase;
        objectAbilityBase.DetectLayers = (LayerMask) ((int) objectAbilityBase.DetectLayers | 1 << LayerManager.IgnoreRaycast);
      }
    }
    DefaultUseLookDirection useLookDirection = AbilityBuilder.GetDefaultUseLookDirection(type);
    if (useLookDirection != null)
      (ability as DetectObjectAbilityBase).UseLookDirection = useLookDirection.Value;
    DefaultCastOffset defaultCastOffset = AbilityBuilder.GetDefaultCastOffset(type);
    if (defaultCastOffset != null)
      (ability as DetectObjectAbilityBase).CastOffset = defaultCastOffset.Value;
    DefaultEquippedSlots defaultEquippedSlots = AbilityBuilder.GetDefaultEquippedSlots(type);
    if (defaultEquippedSlots != null)
      (ability as DetectObjectAbilityBase).AllowEquippedSlotsMask = defaultEquippedSlots.Value;
    DefaultReequipSlots defaultReequipSlots = AbilityBuilder.GetDefaultReequipSlots(type);
    if (defaultReequipSlots == null)
      return;
    (ability as DetectObjectAbilityBase).ReequipSlots = defaultReequipSlots.Value;
  }

  private static DefaultInputName[] GetDefaultInputNames(System.Type type)
  {
    DefaultInputName[] customAttributes;
    if (AbilityBuilder.s_DefaultInputName.TryGetValue(type, out customAttributes))
      return customAttributes;
    if (type.GetCustomAttributes(typeof (DefaultInputName), true).Length != 0)
      customAttributes = type.GetCustomAttributes(typeof (DefaultInputName), true) as DefaultInputName[];
    AbilityBuilder.s_DefaultInputName.Add(type, customAttributes);
    return customAttributes;
  }

  private static DefaultStartType GetDefaultStartType(System.Type type)
  {
    DefaultStartType customAttribute;
    if (AbilityBuilder.s_DefaultStartType.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultStartType), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultStartType), true)[0] as DefaultStartType;
    AbilityBuilder.s_DefaultStartType.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultStopType GetDefaultStopType(System.Type type)
  {
    DefaultStopType customAttribute;
    if (AbilityBuilder.s_DefaultStopType.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultStopType), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultStopType), true)[0] as DefaultStopType;
    AbilityBuilder.s_DefaultStopType.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultAbilityIndex GetDefaultAbilityIndex(System.Type type)
  {
    DefaultAbilityIndex customAttribute;
    if (AbilityBuilder.s_DefaultAbilityIndex.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultAbilityIndex), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultAbilityIndex), true)[0] as DefaultAbilityIndex;
    AbilityBuilder.s_DefaultAbilityIndex.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultAbilityIntData GetDefaultAbilityIntData(System.Type type)
  {
    DefaultAbilityIntData customAttribute;
    if (AbilityBuilder.s_DefaultAbilityIntData.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultAbilityIntData), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultAbilityIntData), true)[0] as DefaultAbilityIntData;
    AbilityBuilder.s_DefaultAbilityIntData.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultItemStateIndex GetDefaultItemStateIndex(System.Type type)
  {
    DefaultItemStateIndex customAttribute;
    if (AbilityBuilder.s_DefaultItemStateIndex.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultItemStateIndex), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultItemStateIndex), true)[0] as DefaultItemStateIndex;
    AbilityBuilder.s_DefaultItemStateIndex.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultState GetDefaultState(System.Type type)
  {
    DefaultState customAttribute;
    if (AbilityBuilder.s_DefaultState.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultState), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultState), true)[0] as DefaultState;
    AbilityBuilder.s_DefaultState.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultAllowPositionalInput GetDefaultAllowPositionalInput(System.Type type)
  {
    DefaultAllowPositionalInput customAttribute;
    if (AbilityBuilder.s_DefaultAllowPositionalInput.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultAllowPositionalInput), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultAllowPositionalInput), true)[0] as DefaultAllowPositionalInput;
    AbilityBuilder.s_DefaultAllowPositionalInput.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultAllowRotationalInput GetDefaultAllowRotationalInput(System.Type type)
  {
    DefaultAllowRotationalInput customAttribute;
    if (AbilityBuilder.s_DefaultAllowRotationalInput.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultAllowRotationalInput), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultAllowRotationalInput), true)[0] as DefaultAllowRotationalInput;
    AbilityBuilder.s_DefaultAllowRotationalInput.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultUseGravity GetDefaultUseGravity(System.Type type)
  {
    DefaultUseGravity customAttribute;
    if (AbilityBuilder.s_DefaultUseGravity.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultUseGravity), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultUseGravity), true)[0] as DefaultUseGravity;
    AbilityBuilder.s_DefaultUseGravity.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultUseRootMotionPosition GetDefaultUseRootMotionPosition(System.Type type)
  {
    DefaultUseRootMotionPosition customAttribute;
    if (AbilityBuilder.s_DefaultUseRootMotionPosition.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultUseRootMotionPosition), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultUseRootMotionPosition), true)[0] as DefaultUseRootMotionPosition;
    AbilityBuilder.s_DefaultUseRootMotionPosition.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultUseRootMotionRotation GetDefaultUseRootMotionRotation(System.Type type)
  {
    DefaultUseRootMotionRotation customAttribute;
    if (AbilityBuilder.s_DefaultUseRootMotionRotation.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultUseRootMotionRotation), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultUseRootMotionRotation), true)[0] as DefaultUseRootMotionRotation;
    AbilityBuilder.s_DefaultUseRootMotionRotation.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultDetectHorizontalCollisions GetDefaultDetectHorizontalCollisions(System.Type type)
  {
    DefaultDetectHorizontalCollisions customAttribute;
    if (AbilityBuilder.s_DefaultDetectHorizontalCollisions.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultDetectHorizontalCollisions), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultDetectHorizontalCollisions), true)[0] as DefaultDetectHorizontalCollisions;
    AbilityBuilder.s_DefaultDetectHorizontalCollisions.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultDetectVerticalCollisions GetDefaultDetectVerticalCollisions(System.Type type)
  {
    DefaultDetectVerticalCollisions customAttribute;
    if (AbilityBuilder.s_DefaultDetectVerticalCollisions.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultDetectVerticalCollisions), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultDetectVerticalCollisions), true)[0] as DefaultDetectVerticalCollisions;
    AbilityBuilder.s_DefaultDetectVerticalCollisions.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultObjectDetection GetDefaultObjectDetection(System.Type type)
  {
    DefaultObjectDetection customAttribute;
    if (AbilityBuilder.s_DefaultObjectDetection.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultObjectDetection), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultObjectDetection), true)[0] as DefaultObjectDetection;
    AbilityBuilder.s_DefaultObjectDetection.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultUseLookDirection GetDefaultUseLookDirection(System.Type type)
  {
    DefaultUseLookDirection customAttribute;
    if (AbilityBuilder.s_DefaultUseLookDirection.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultUseLookDirection), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultUseLookDirection), true)[0] as DefaultUseLookDirection;
    AbilityBuilder.s_DefaultUseLookDirection.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultCastOffset GetDefaultCastOffset(System.Type type)
  {
    DefaultCastOffset customAttribute;
    if (AbilityBuilder.s_DefaultCastOffset.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultCastOffset), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultCastOffset), true)[0] as DefaultCastOffset;
    AbilityBuilder.s_DefaultCastOffset.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultEquippedSlots GetDefaultEquippedSlots(System.Type type)
  {
    DefaultEquippedSlots customAttribute;
    if (AbilityBuilder.s_DefaultEquippedSlots.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultEquippedSlots), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultEquippedSlots), true)[0] as DefaultEquippedSlots;
    AbilityBuilder.s_DefaultEquippedSlots.Add(type, customAttribute);
    return customAttribute;
  }

  private static DefaultReequipSlots GetDefaultReequipSlots(System.Type type)
  {
    DefaultReequipSlots customAttribute;
    if (AbilityBuilder.s_DefaultReequipSlots.TryGetValue(type, out customAttribute))
      return customAttribute;
    if (type.GetCustomAttributes(typeof (DefaultReequipSlots), true).Length != 0)
      customAttribute = type.GetCustomAttributes(typeof (DefaultReequipSlots), true)[0] as DefaultReequipSlots;
    AbilityBuilder.s_DefaultReequipSlots.Add(type, customAttribute);
    return customAttribute;
  }

  private static AddState[] GetAddStates(System.Type type)
  {
    AddState[] customAttributes;
    if (AbilityBuilder.s_AddStates.TryGetValue(type, out customAttributes))
      return customAttributes;
    if (type.GetCustomAttributes(typeof (AddState), true).Length != 0)
      customAttributes = type.GetCustomAttributes(typeof (AddState), true) as AddState[];
    AbilityBuilder.s_AddStates.Add(type, customAttributes);
    return customAttributes;
  }
}
