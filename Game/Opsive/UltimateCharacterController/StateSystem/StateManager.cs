// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.StateSystem.StateManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;



#nullable disable
namespace Opsive.UltimateCharacterController.StateSystem;

public class StateManager : MonoBehaviour
{
  [Tooltip("Should the OnStateChange event be sent when the state changes active status?")]
  [SerializeField]
  protected bool m_SendStateChangeEvent;
  private static StateManager s_Instance;
  private static bool s_Initialized;
  private Dictionary<object, Dictionary<string, State>> m_ObjectNameStateMap = new Dictionary<object, Dictionary<string, State>>();
  private Dictionary<GameObject, Dictionary<string, List<State>>> m_GameObjectNameStateList = new Dictionary<GameObject, Dictionary<string, List<State>>>();
  private Dictionary<GameObject, List<GameObject>> m_LinkedGameObjectList = new Dictionary<GameObject, List<GameObject>>();
  private Dictionary<State, State[]> m_StateArrayMap = new Dictionary<State, State[]>();
  private Dictionary<GameObject, HashSet<string>> m_ActiveCharacterStates = new Dictionary<GameObject, HashSet<string>>();
  private Dictionary<GameObject, Dictionary<string, ScheduledEventBase>> m_DisableStateTimerMap;

  public bool SendStateChangeEvent
  {
    get => this.m_SendStateChangeEvent;
    set => this.m_SendStateChangeEvent = value;
  }

  private static StateManager Instance
  {
    get
    {
      if (!StateManager.s_Initialized)
      {
        StateManager.s_Instance = new GameObject("State Manager").AddComponent<StateManager>();
        StateManager.s_Initialized = true;
      }
      return StateManager.s_Instance;
    }
  }

  private void OnEnable()
  {
    if (!((UnityEngine.Object) StateManager.s_Instance == (UnityEngine.Object) null))
      return;
    StateManager.s_Instance = this;
    StateManager.s_Initialized = true;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  public static void Initialize(GameObject gameObject, IStateOwner owner, State[] states)
  {
    StateManager.Instance.InitializeInternal(gameObject, owner, states);
  }

  private void InitializeInternal(GameObject gameObject, IStateOwner owner, State[] states)
  {
    if (states[states.Length - 1] == null)
      states[states.Length - 1] = new State("Default", true);
    states[states.Length - 1].Preset = (Preset) DefaultPreset.CreateDefaultPreset();
    Dictionary<string, State> nameStateMap;
    if (!this.m_ObjectNameStateMap.TryGetValue((object) owner, out nameStateMap))
    {
      nameStateMap = new Dictionary<string, State>();
      this.m_ObjectNameStateMap.Add((object) owner, nameStateMap);
    }
    GameObject key = (GameObject) null;
    UltimateCharacterLocomotion cachedParentComponent1 = GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(gameObject);
    if ((UnityEngine.Object) cachedParentComponent1 != (UnityEngine.Object) null)
    {
      key = cachedParentComponent1.gameObject;
    }
    else
    {
      Camera.CameraController cachedParentComponent2 = GameObjectExtensions.GetCachedParentComponent<Camera.CameraController>(gameObject);
      if ((UnityEngine.Object) cachedParentComponent2 != (UnityEngine.Object) null)
        key = cachedParentComponent2.Character;
    }
    for (int index = 0; index < states.Length; ++index)
    {
      if ((UnityEngine.Object) states[index].Preset == (UnityEngine.Object) null)
        Debug.LogError((object) $"Error: The state {states[index].Name} on {owner} does not have a preset. Ensure each non-default state contains a preset.", owner as UnityEngine.Object);
      nameStateMap.Add(states[index].Name, states[index]);
      Dictionary<string, List<State>> dictionary1;
      if (!this.m_GameObjectNameStateList.TryGetValue(gameObject, out dictionary1))
      {
        dictionary1 = new Dictionary<string, List<State>>();
        this.m_GameObjectNameStateList.Add(gameObject, dictionary1);
      }
      if (index != states.Length - 1 && (UnityEngine.Object) key != (UnityEngine.Object) null && (UnityEngine.Object) gameObject != (UnityEngine.Object) key)
      {
        Dictionary<string, List<State>> dictionary2;
        if (!this.m_GameObjectNameStateList.TryGetValue(key, out dictionary2))
        {
          dictionary2 = new Dictionary<string, List<State>>();
          this.m_GameObjectNameStateList.Add(key, dictionary2);
        }
        List<State> stateList;
        if (!dictionary2.TryGetValue(states[index].Name, out stateList))
        {
          stateList = new List<State>();
          dictionary2.Add(states[index].Name, stateList);
        }
        stateList.Add(states[index]);
      }
      List<State> stateList1;
      if (!dictionary1.TryGetValue(states[index].Name, out stateList1))
      {
        stateList1 = new List<State>();
        dictionary1.Add(states[index].Name, stateList1);
      }
      stateList1.Add(states[index]);
      this.m_StateArrayMap.Add(states[index], states);
    }
    for (int index = 0; index < states.Length; ++index)
      states[index].Initialize(owner, nameStateMap);
    states[states.Length - 1].Active = true;
    if (!((UnityEngine.Object) key != (UnityEngine.Object) null))
      return;
    if ((UnityEngine.Object) key == (UnityEngine.Object) gameObject)
    {
      if (this.m_ActiveCharacterStates.ContainsKey(gameObject))
        return;
      this.m_ActiveCharacterStates.Add(gameObject, new HashSet<string>());
    }
    else
    {
      HashSet<string> stringSet;
      if (!this.m_ActiveCharacterStates.TryGetValue(key, out stringSet) || stringSet.Count <= 0)
        return;
      foreach (string stateName in stringSet)
        StateManager.SetState(gameObject, stateName, true);
    }
  }

  public static void LinkGameObjects(GameObject original, GameObject linkedGameObject, bool link)
  {
    StateManager.Instance.LinkGameObjectsInternal(original, linkedGameObject, link);
  }

  private void LinkGameObjectsInternal(GameObject original, GameObject linkedGameObject, bool link)
  {
    List<GameObject> gameObjectList;
    if (!this.m_LinkedGameObjectList.TryGetValue(original, out gameObjectList) & link)
    {
      gameObjectList = new List<GameObject>();
      this.m_LinkedGameObjectList.Add(original, gameObjectList);
    }
    if (gameObjectList == null)
      return;
    if (link)
    {
      gameObjectList.Add(linkedGameObject);
      HashSet<string> stringSet;
      if (!this.m_ActiveCharacterStates.TryGetValue(original, out stringSet) || stringSet.Count <= 0)
        return;
      foreach (string stateName in stringSet)
        StateManager.SetState(linkedGameObject, stateName, true);
    }
    else
      gameObjectList.Remove(linkedGameObject);
  }

  public static void SetState(object owner, State[] states, string stateName, bool active)
  {
    StateManager.Instance.SetStateInternal(owner, states, stateName, active);
  }

  private void SetStateInternal(object owner, State[] states, string stateName, bool active)
  {
    Dictionary<string, State> dictionary;
    if (!this.m_ObjectNameStateMap.TryGetValue(owner, out dictionary))
    {
      Debug.LogWarning((object) ("Warning: Unable to find the name state map on object " + owner?.ToString()));
    }
    else
    {
      State state;
      if (!dictionary.TryGetValue(stateName, out state))
      {
        Debug.LogWarning((object) ("Warning: Unable to find the state with name " + stateName));
      }
      else
      {
        if (state.Active == active)
          return;
        this.ActivateStateInternal(state, active, states);
      }
    }
  }

  public static void SetState(GameObject gameObject, string stateName, bool active)
  {
    StateManager.Instance.SetStateInternal(gameObject, stateName, active);
  }

  private void SetStateInternal(GameObject gameObject, string stateName, bool active)
  {
    HashSet<string> stringSet;
    if ((UnityEngine.Object) GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(gameObject) != (UnityEngine.Object) null && this.m_ActiveCharacterStates.TryGetValue(gameObject, out stringSet))
    {
      if (active)
        stringSet.Add(stateName);
      else
        stringSet.Remove(stateName);
    }
    Dictionary<string, List<State>> dictionary;
    if (!this.m_GameObjectNameStateList.TryGetValue(gameObject, out dictionary))
    {
      this.SetLinkStateInternal(gameObject, stateName, active);
    }
    else
    {
      List<State> stateList;
      if (!dictionary.TryGetValue(stateName, out stateList))
      {
        this.SetLinkStateInternal(gameObject, stateName, active);
      }
      else
      {
        if (this.m_SendStateChangeEvent)
          Opsive.Shared.Events.EventHandler.ExecuteEvent<GameObject, string, bool>("OnStateChange", gameObject, stateName, active);
        for (int index = 0; index < stateList.Count; ++index)
        {
          if (stateList[index].Active != active)
          {
            State[] states;
            if (!this.m_StateArrayMap.TryGetValue(stateList[index], out states))
            {
              Debug.LogWarning((object) ("Warning: Unable to find the state array with state name " + stateName));
              return;
            }
            stateList[index].Owner.StateWillChange();
            this.ActivateStateInternal(stateList[index], active, states);
            stateList[index].Owner.StateChange();
          }
        }
        this.SetLinkStateInternal(gameObject, stateName, active);
      }
    }
  }

  private void SetLinkStateInternal(GameObject gameObject, string stateName, bool active)
  {
    List<GameObject> gameObjectList;
    if (!this.m_LinkedGameObjectList.TryGetValue(gameObject, out gameObjectList))
      return;
    for (int index = 0; index < gameObjectList.Count; ++index)
      this.SetStateInternal(gameObjectList[index], stateName, active);
  }

  public static void ActivateState(State state, bool active, State[] states)
  {
    StateManager.Instance.ActivateStateInternal(state, active, states);
  }

  private void ActivateStateInternal(State state, bool active, State[] states)
  {
    if (state.Active == active)
      return;
    state.Active = active;
    this.CombineStates(state, active, states);
  }

  private void CombineStates(State state, bool active, State[] states)
  {
    if (active)
    {
      for (int index = states.Length - 2; index > -1; --index)
      {
        if (states[index].Active && states[index].IsBlocked())
          states[states.Length - 1].ApplyValues(states[index].Preset.Delegates);
      }
    }
    else
      states[states.Length - 1].ApplyValues(state.Preset.Delegates);
    for (int index = states.Length - 2; index > -1; --index)
    {
      if (states[index].Active && !states[index].IsBlocked())
        states[index].ApplyValues();
    }
  }

  public static void DeactivateStateTimer(GameObject gameObject, string stateName, float time)
  {
    StateManager.Instance.DeactivateStateTimerInternal(gameObject, stateName, time);
  }

  private void DeactivateStateTimerInternal(GameObject gameObject, string stateName, float time)
  {
    if (this.m_DisableStateTimerMap == null)
      this.m_DisableStateTimerMap = new Dictionary<GameObject, Dictionary<string, ScheduledEventBase>>();
    Dictionary<string, ScheduledEventBase> dictionary1;
    if (this.m_DisableStateTimerMap.TryGetValue(gameObject, out dictionary1))
    {
      ScheduledEventBase scheduledEventBase;
      if (dictionary1.TryGetValue(stateName, out scheduledEventBase))
      {
        SchedulerBase.Cancel(scheduledEventBase);
        scheduledEventBase = SchedulerBase.Schedule<GameObject, string>(time, new Action<GameObject, string>(this.DeactivateState), gameObject, stateName);
      }
      else
      {
        scheduledEventBase = SchedulerBase.Schedule<GameObject, string>(time, new Action<GameObject, string>(this.DeactivateState), gameObject, stateName);
        dictionary1.Add(stateName, scheduledEventBase);
      }
    }
    else
    {
      Dictionary<string, ScheduledEventBase> dictionary2 = new Dictionary<string, ScheduledEventBase>();
      ScheduledEventBase scheduledEventBase = SchedulerBase.Schedule<GameObject, string>(time, new Action<GameObject, string>(this.DeactivateState), gameObject, stateName);
      dictionary2.Add(stateName, scheduledEventBase);
      this.m_DisableStateTimerMap.Add(gameObject, dictionary2);
    }
  }

  private void DeactivateState(GameObject gameObject, string stateName)
  {
    StateManager.SetState(gameObject, stateName, false);
    Dictionary<string, ScheduledEventBase> dictionary;
    if (!this.m_DisableStateTimerMap.TryGetValue(gameObject, out dictionary))
      return;
    dictionary.Remove(stateName);
  }

  private void SceneUnloaded(Scene scene)
  {
    StateManager.s_Initialized = false;
    StateManager.s_Instance = (StateManager) null;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  private void OnDisable()
  {
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.SceneUnloaded);
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void DomainReset()
  {
    StateManager.s_Initialized = false;
    StateManager.s_Instance = (StateManager) null;
  }
}
