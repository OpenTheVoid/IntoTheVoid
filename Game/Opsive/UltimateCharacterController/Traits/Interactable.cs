// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.Interactable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

public class Interactable : MonoBehaviour
{
  [Tooltip("The ID of the Interactable, used by the Interact ability for filtering. A value of -1 indicates no ID.")]
  [SerializeField]
  protected int m_ID = -1;
  [Tooltip("The object(s) that the interaction is performend on. This component must implement the IInteractableTarget.")]
  [SerializeField]
  protected MonoBehaviour[] m_Targets;
  private IInteractableTarget[] m_InteractableTargets;
  private AbilityIKTarget[] m_IKTargets;

  public int ID
  {
    get => this.m_ID;
    set => this.m_ID = value;
  }

  public MonoBehaviour[] Targets
  {
    get => this.m_Targets;
    set => this.m_Targets = value;
  }

  public AbilityIKTarget[] IKTargets => this.m_IKTargets;

  public EntityObject EntityObject { get; private set; }

  private void Awake()
  {
    if (this.m_Targets == null || this.m_Targets.Length == 0)
    {
      Debug.LogError((object) "Error: An IInteractableTarget must be specified in the Targets field.");
    }
    else
    {
      this.m_InteractableTargets = new IInteractableTarget[this.m_Targets.Length];
      for (int index = 0; index < this.m_Targets.Length; ++index)
      {
        if ((Object) this.m_Targets[index] == (Object) null || !(this.m_Targets[index] is IInteractableTarget))
          Debug.LogError((object) $"Error:{this.name} element {index} of the Targets array is null or does not subscribe to the IInteractableTarget iterface.");
        else
          this.m_InteractableTargets[index] = this.m_Targets[index] as IInteractableTarget;
      }
      this.m_IKTargets = this.GetComponentsInChildren<AbilityIKTarget>();
      this.EntityObject = this.GetComponent<EntityObject>();
    }
  }

  public bool CanInteract(GameObject character)
  {
    for (int index = 0; index < this.m_InteractableTargets.Length; ++index)
    {
      if (this.m_InteractableTargets[index] == null || !this.m_InteractableTargets[index].CanInteract(character))
        return false;
    }
    return !((Object) this.EntityObject == (Object) null) && this.EntityObject.beUnit != null && !this.EntityObject.beUnit.Invalid() && (double) this.EntityObject.beUnit.GetAttrValue(EntityAttr.AttrType.InteractCount) > 0.0;
  }

  public virtual void Interact(GameObject character, int selectIndex)
  {
    for (int index = 0; index < this.m_InteractableTargets.Length; ++index)
      this.m_InteractableTargets[index].Interact(character, selectIndex);
  }

  public string AbilityMessage()
  {
    if (this.m_InteractableTargets != null)
    {
      for (int index = 0; index < this.m_InteractableTargets.Length; ++index)
      {
        if (this.m_InteractableTargets[index] is IInteractableMessage)
          return (this.m_InteractableTargets[index] as IInteractableMessage).AbilityMessage();
      }
    }
    return string.Empty;
  }
}
