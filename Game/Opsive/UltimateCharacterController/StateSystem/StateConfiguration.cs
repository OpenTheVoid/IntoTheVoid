// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.StateSystem.StateConfiguration
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Effects;
using Opsive.UltimateCharacterController.Character.MovementTypes;
using Opsive.UltimateCharacterController.Utility;
using Opsive.UltimateCharacterController.Utility.Builders;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.StateSystem;

public class StateConfiguration : ScriptableObject
{
  [Tooltip("An array of profiles which map a name to a list of states.")]
  [SerializeField]
  protected StateConfiguration.Profile[] m_Profiles;
  private Dictionary<string, Dictionary<System.Type, StateConfiguration.Profile.StateElement[]>> m_ProfileStateMap;

  public StateConfiguration.Profile[] Profiles
  {
    get => this.m_Profiles;
    set
    {
      this.m_Profiles = value;
      this.ResetInitialization();
    }
  }

  private void Initialize()
  {
    if (this.m_ProfileStateMap != null)
      return;
    this.m_ProfileStateMap = new Dictionary<string, Dictionary<System.Type, StateConfiguration.Profile.StateElement[]>>();
    if (this.m_Profiles == null)
      return;
    for (int index1 = 0; index1 < this.m_Profiles.Length; ++index1)
    {
      StateConfiguration.Profile.StateElement[] stateElements = this.m_Profiles[index1].StateElements;
      Dictionary<System.Type, StateConfiguration.Profile.StateElement[]> dictionary = new Dictionary<System.Type, StateConfiguration.Profile.StateElement[]>();
      this.m_ProfileStateMap.Add(this.m_Profiles[index1].Name, dictionary);
      for (int index2 = 0; index2 < stateElements.Length; ++index2)
      {
        if (!string.IsNullOrEmpty(stateElements[index2].Name) && !((UnityEngine.Object) stateElements[index2].Preset == (UnityEngine.Object) null))
        {
          System.Type type = UnityEngineUtility.GetType(stateElements[index2].Preset.Data.ObjectType);
          if (!(type == (System.Type) null))
          {
            StateConfiguration.Profile.StateElement[] array;
            if (!dictionary.TryGetValue(type, out array))
            {
              array = new StateConfiguration.Profile.StateElement[0];
              dictionary.Add(type, array);
            }
            Array.Resize<StateConfiguration.Profile.StateElement>(ref array, array.Length + 1);
            array[array.Length - 1] = stateElements[index2];
            dictionary[type] = array;
          }
        }
      }
    }
  }

  public void ResetInitialization()
  {
    this.m_ProfileStateMap = (Dictionary<string, Dictionary<System.Type, StateConfiguration.Profile.StateElement[]>>) null;
  }

  public List<string> GetProfilesForGameObject(
    GameObject gameObject,
    StateConfiguration.Profile.ProfileType type)
  {
    this.Initialize();
    List<string> profileNames = new List<string>();
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
    {
      if (this.m_Profiles != null)
      {
        for (int index = 0; index < this.m_Profiles.Length; ++index)
        {
          if (type == this.m_Profiles[index].Type)
            profileNames.Add(this.m_Profiles[index].Name);
        }
      }
      return profileNames;
    }
    StateBehavior[] components = gameObject.GetComponents<StateBehavior>();
    for (int index1 = 0; index1 < components.Length; ++index1)
    {
      this.GetProfilesForType(components[index1].GetType(), type, profileNames);
      if (components[index1] is UltimateCharacterLocomotion)
      {
        UltimateCharacterLocomotion characterLocomotion = components[index1] as UltimateCharacterLocomotion;
        characterLocomotion.DeserializeMovementTypes();
        for (int index2 = 0; index2 < characterLocomotion.MovementTypes.Length; ++index2)
          this.GetProfilesForType(characterLocomotion.MovementTypes[index2].GetType(), type, profileNames);
        characterLocomotion.DeserializeAbilities();
        if (characterLocomotion.Abilities != null)
        {
          for (int index3 = 0; index3 < characterLocomotion.Abilities.Length; ++index3)
            this.GetProfilesForType(characterLocomotion.Abilities[index3].GetType(), type, profileNames);
        }
        characterLocomotion.DeserializeItemAbilities();
        if (characterLocomotion.ItemAbilities != null)
        {
          for (int index4 = 0; index4 < characterLocomotion.ItemAbilities.Length; ++index4)
            this.GetProfilesForType(characterLocomotion.ItemAbilities[index4].GetType(), type, profileNames);
        }
        characterLocomotion.DeserializeEffects();
        if (characterLocomotion.Effects != null)
        {
          for (int index5 = 0; index5 < characterLocomotion.Effects.Length; ++index5)
            this.GetProfilesForType(characterLocomotion.Effects[index5].GetType(), type, profileNames);
        }
      }
      if (components[index1] is Camera.CameraController)
      {
        Camera.CameraController cameraController = components[index1] as Camera.CameraController;
        cameraController.DeserializeViewTypes();
        for (int index6 = 0; index6 < cameraController.ViewTypes.Length; ++index6)
          this.GetProfilesForType(cameraController.ViewTypes[index6].GetType(), type, profileNames);
      }
    }
    return profileNames;
  }

  private void GetProfilesForType(
    System.Type objType,
    StateConfiguration.Profile.ProfileType profileType,
    List<string> profileNames)
  {
    for (int index = 0; index < this.m_Profiles.Length; ++index)
    {
      Dictionary<System.Type, StateConfiguration.Profile.StateElement[]> dictionary;
      if (this.m_Profiles[index].Type == profileType && this.m_ProfileStateMap.TryGetValue(this.m_Profiles[index].Name, out dictionary) && dictionary.ContainsKey(objType) && !profileNames.Contains(this.m_Profiles[index].Name))
        profileNames.Add(this.m_Profiles[index].Name);
    }
  }

  public void AddStatesToGameObject(string profileName, GameObject gameObject)
  {
    this.Initialize();
    StateBehavior[] components = gameObject.GetComponents<StateBehavior>();
    for (int index1 = 0; index1 < components.Length; ++index1)
    {
      this.AddStatesToObject(profileName, (object) components[index1]);
      if (components[index1] is UltimateCharacterLocomotion)
      {
        UltimateCharacterLocomotion characterLocomotion = components[index1] as UltimateCharacterLocomotion;
        characterLocomotion.DeserializeMovementTypes();
        if (characterLocomotion.MovementTypes != null)
        {
          for (int index2 = 0; index2 < characterLocomotion.MovementTypes.Length; ++index2)
            this.AddStatesToObject(profileName, (object) characterLocomotion.MovementTypes[index2]);
          List<MovementType> movementTypeList = new List<MovementType>((IEnumerable<MovementType>) characterLocomotion.MovementTypes);
          characterLocomotion.MovementTypeData = Serialization.Serialize<MovementType>((IList<MovementType>) movementTypeList);
          characterLocomotion.MovementTypes = movementTypeList.ToArray();
        }
        characterLocomotion.DeserializeAbilities();
        if (characterLocomotion.Abilities != null)
        {
          for (int index3 = 0; index3 < characterLocomotion.Abilities.Length; ++index3)
            this.AddStatesToObject(profileName, (object) characterLocomotion.Abilities[index3]);
          AbilityBuilder.SerializeAbilities(characterLocomotion);
        }
        characterLocomotion.DeserializeItemAbilities();
        if (characterLocomotion.ItemAbilities != null)
        {
          for (int index4 = 0; index4 < characterLocomotion.ItemAbilities.Length; ++index4)
            this.AddStatesToObject(profileName, (object) characterLocomotion.ItemAbilities[index4]);
          AbilityBuilder.SerializeItemAbilities(characterLocomotion);
        }
        characterLocomotion.DeserializeEffects();
        if (characterLocomotion.Effects != null)
        {
          for (int index5 = 0; index5 < characterLocomotion.Effects.Length; ++index5)
            this.AddStatesToObject(profileName, (object) characterLocomotion.Effects[index5]);
          List<Effect> effectList = new List<Effect>((IEnumerable<Effect>) characterLocomotion.Effects);
          characterLocomotion.EffectData = Serialization.Serialize<Effect>((IList<Effect>) effectList);
          characterLocomotion.Effects = effectList.ToArray();
        }
      }
      if (components[index1] is Camera.CameraController)
      {
        Camera.CameraController cameraController = components[index1] as Camera.CameraController;
        cameraController.DeserializeViewTypes();
        if (cameraController.ViewTypes != null)
        {
          for (int index6 = 0; index6 < cameraController.ViewTypes.Length; ++index6)
            this.AddStatesToObject(profileName, (object) cameraController.ViewTypes[index6]);
          ViewTypeBuilder.SerializeViewTypes(cameraController);
        }
      }
    }
  }

  private void AddStatesToObject(string profileName, object obj)
  {
    Dictionary<System.Type, StateConfiguration.Profile.StateElement[]> dictionary;
    StateConfiguration.Profile.StateElement[] array;
    if (!this.m_ProfileStateMap.TryGetValue(profileName, out dictionary) || !dictionary.TryGetValue(obj.GetType(), out array))
      return;
    int num = -1;
    for (int index = 0; index < array.Length; ++index)
    {
      if (array[index].Default)
      {
        array[index].Preset.Initialize(obj, (MemberVisibility) 1);
        array[index].Preset.ApplyValues();
        num = index;
        break;
      }
    }
    if (num != -1 && num < array.Length - 1)
      Array.Resize<StateConfiguration.Profile.StateElement>(ref array, num + 1);
    State[] stateArray = new State[array.Length + (num != -1 ? 0 : 1)];
    for (int index = 0; index < array.Length; ++index)
    {
      if (!array[index].Default)
        stateArray[index] = new State(array[index].Name, (Preset) array[index].Preset, array[index].BlockList);
    }
    if (obj is StateBehavior)
    {
      StateBehavior stateBehavior = obj as StateBehavior;
      stateArray[stateArray.Length - 1] = stateBehavior.States[stateBehavior.States.Length - 1];
      stateBehavior.States = stateArray;
    }
    else
    {
      StateObject stateObject = obj as StateObject;
      stateArray[stateArray.Length - 1] = stateObject.States[stateObject.States.Length - 1];
      stateObject.States = stateArray;
    }
  }

  [Serializable]
  public class Profile
  {
    [Tooltip("The name of the profile.")]
    [SerializeField]
    protected string m_Name;
    [Tooltip("The type of object the profile represents.")]
    [SerializeField]
    protected StateConfiguration.Profile.ProfileType m_Type;
    [Tooltip("The states which belong to the profile.")]
    [SerializeField]
    protected StateConfiguration.Profile.StateElement[] m_StateElements;

    public string Name
    {
      get => this.m_Name;
      set => this.m_Name = value;
    }

    public StateConfiguration.Profile.ProfileType Type
    {
      get => this.m_Type;
      set => this.m_Type = value;
    }

    public StateConfiguration.Profile.StateElement[] StateElements
    {
      get => this.m_StateElements;
      set => this.m_StateElements = value;
    }

    public enum ProfileType
    {
      Character,
      Item,
      Camera,
    }

    [Serializable]
    public class StateElement
    {
      [Tooltip("The name of the state.")]
      [SerializeField]
      protected string m_Name;
      [Tooltip("The preset which the state belongs to.")]
      [SerializeField]
      protected PersistablePreset m_Preset;
      [Tooltip("Any other states that the current state can block.")]
      [SerializeField]
      protected string[] m_BlockList;
      [Tooltip("Is the state the default state? Only one state can be the default for each object type.")]
      [SerializeField]
      protected bool m_Default;

      public string Name
      {
        get => this.m_Name;
        set => this.m_Name = value;
      }

      public PersistablePreset Preset
      {
        get => this.m_Preset;
        set => this.m_Preset = value;
      }

      public string[] BlockList
      {
        get => this.m_BlockList;
        set => this.m_BlockList = value;
      }

      public bool Default
      {
        get => this.m_Default;
        set => this.m_Default = value;
      }

      public StateElement()
      {
      }

      public StateElement(
        string name,
        PersistablePreset preset,
        string[] blockList,
        bool defaultState)
      {
        this.m_Name = name;
        this.m_Preset = preset;
        this.m_BlockList = blockList;
        this.m_Default = defaultState;
      }
    }
  }
}
