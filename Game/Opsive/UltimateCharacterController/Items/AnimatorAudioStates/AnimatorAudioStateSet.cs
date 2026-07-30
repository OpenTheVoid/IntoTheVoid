// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.AnimatorAudioStates.AnimatorAudioStateSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.AnimatorAudioStates;

[Serializable]
public class AnimatorAudioStateSet
{
  [Tooltip("The serialization data for the AnimatorAudioStateState.")]
  [SerializeField]
  protected Serialization m_AnimatorAudioStateSelectorData;
  [Tooltip("An array of possible states for the animator parameter and audio clip.")]
  [SerializeField]
  protected AnimatorAudioStateSet.AnimatorAudioState[] m_States;
  private AnimatorAudioStateSelector m_AnimatorAudioStateSelector;

  public Serialization AnimatorAudioStateSelectorData
  {
    get => this.m_AnimatorAudioStateSelectorData;
    set
    {
      this.m_AnimatorAudioStateSelectorData = value;
      if (Application.isPlaying)
        return;
      this.DeserializeAnimatorAudioStateSelector((Item) null, (UltimateCharacterLocomotion) null);
    }
  }

  public AnimatorAudioStateSet.AnimatorAudioState[] States
  {
    get => this.m_States;
    set => this.m_States = value;
  }

  public AnimatorAudioStateSelector AnimatorAudioStateSelector
  {
    get
    {
      if (!Application.isPlaying && this.m_AnimatorAudioStateSelector == null)
        this.DeserializeAnimatorAudioStateSelector((Item) null, (UltimateCharacterLocomotion) null);
      return this.m_AnimatorAudioStateSelector;
    }
  }

  public AnimatorAudioStateSet()
  {
    this.m_AnimatorAudioStateSelectorData = Serialization.Serialize<AnimatorAudioStateSelector>(Activator.CreateInstance(typeof (Sequence)) as AnimatorAudioStateSelector);
  }

  public AnimatorAudioStateSet(int itemSubstateParameter)
    : this()
  {
    if (this.m_States != null)
      return;
    this.m_States = new AnimatorAudioStateSet.AnimatorAudioState[1]
    {
      new AnimatorAudioStateSet.AnimatorAudioState(itemSubstateParameter)
    };
  }

  public void DeserializeAnimatorAudioStateSelector(
    Item item,
    UltimateCharacterLocomotion characterLocomotion)
  {
    if (this.m_AnimatorAudioStateSelectorData == null)
      return;
    this.m_AnimatorAudioStateSelector = this.m_AnimatorAudioStateSelectorData.DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as AnimatorAudioStateSelector;
    if (!((UnityEngine.Object) characterLocomotion != (UnityEngine.Object) null) || !Application.isPlaying)
      return;
    if (this.m_AnimatorAudioStateSelector != null)
      this.m_AnimatorAudioStateSelector.Initialize(item.gameObject, characterLocomotion, item, this.m_States);
    else
      Debug.LogError((object) $"Error: The AnimatorAudioState is null. Select the item {item.name} within the inspector to serialize.");
  }

  public void Awake(GameObject gameObject)
  {
    for (int index = 0; index < this.m_States.Length; ++index)
      this.m_States[index].Initialize(gameObject);
  }

  public int GetStateIndex()
  {
    return this.m_AnimatorAudioStateSelector == null || this.m_States.Length == 0 ? -1 : this.m_AnimatorAudioStateSelector.GetStateIndex();
  }

  public void StartStopStateSelection(bool start)
  {
    this.m_AnimatorAudioStateSelector.StartStopStateSelection(start);
  }

  public int GetItemSubstateIndex()
  {
    int stateIndex = this.GetStateIndex();
    return stateIndex == -1 || stateIndex >= this.m_States.Length ? -1 : this.m_States[stateIndex].ItemSubstateIndex + this.m_AnimatorAudioStateSelector.GetAdditionalItemSubstateIndex();
  }

  public void PlayAudioClip(GameObject gameObject) => this.PlayAudioClip(gameObject, -1);

  public void PlayAudioClip(GameObject gameObject, int reservedIndex)
  {
    if (this.m_AnimatorAudioStateSelector == null || this.m_States.Length == 0)
      return;
    int stateIndex = this.m_AnimatorAudioStateSelector.GetStateIndex();
    if (stateIndex == -1 || stateIndex >= this.m_States.Length)
      return;
    this.m_States[stateIndex].PlayAudioClip(gameObject, reservedIndex);
  }

  public bool NextState()
  {
    return this.m_AnimatorAudioStateSelector != null && this.m_AnimatorAudioStateSelector.NextState();
  }

  public void OnDestroy()
  {
    if (this.m_AnimatorAudioStateSelector == null)
      return;
    this.m_AnimatorAudioStateSelector.OnDestroy();
  }

  [Serializable]
  public class AnimatorAudioState : StateObject
  {
    [Tooltip("Is the AnimatorAudioState enabled?")]
    [SerializeField]
    protected bool m_Enabled = true;
    [Tooltip("Can the state be selected when the character is moving?")]
    [SerializeField]
    protected bool m_AllowDuringMovement = true;
    [Tooltip("Does the state require the character to be grounded?")]
    [SerializeField]
    protected bool m_RequireGrounded;
    [Tooltip("The name of the state that should be active when the animation is playing.")]
    [SerializeField]
    protected string m_StateName;
    [Tooltip("The value of the animator's Item Substate Index parameter.")]
    [SerializeField]
    protected int m_ItemSubstateIndex;
    [Tooltip("Contains an array of AudioClips.")]
    [SerializeField]
    protected AudioClipSet m_AudioClipSet = new AudioClipSet();

    public bool Enabled
    {
      get => this.m_Enabled;
      set => this.m_Enabled = value;
    }

    public bool AllowDuringMovement
    {
      get => this.m_AllowDuringMovement;
      set => this.m_AllowDuringMovement = value;
    }

    public bool RequireGrounded
    {
      get => this.m_RequireGrounded;
      set => this.m_RequireGrounded = value;
    }

    public string StateName
    {
      get => this.m_StateName;
      set => this.m_StateName = value;
    }

    public int ItemSubstateIndex
    {
      get => this.m_ItemSubstateIndex;
      set => this.m_ItemSubstateIndex = value;
    }

    public AudioClipSet AudioClipSet
    {
      get => this.m_AudioClipSet;
      set => this.m_AudioClipSet = value;
    }

    public AnimatorAudioState()
    {
    }

    public AnimatorAudioState(int itemSubstateIndex)
    {
      this.m_ItemSubstateIndex = itemSubstateIndex;
    }

    public void PlayAudioClip(GameObject gameObject, int reservedIndex)
    {
      this.m_AudioClipSet.PlayAudioClip(gameObject, reservedIndex);
    }
  }
}
