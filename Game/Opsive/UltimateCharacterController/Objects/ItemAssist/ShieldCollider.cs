// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ItemAssist.ShieldCollider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Items.Actions;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Objects.ItemAssist;

public class ShieldCollider : MonoBehaviour
{
  [Tooltip("A reference to the Shield item action.")]
  [SerializeField]
  protected Shield m_Shield;
  [Tooltip("Is the collider attached to a Shield used for the first person perspective?")]
  [HideInInspector]
  [SerializeField]
  protected bool m_FirstPersonPerspective;
  private Collider m_Collider;
  private GameObject m_Character;

  [@NonSerialized]
  public Shield Shield
  {
    get => this.m_Shield;
    set => this.m_Shield = value;
  }

  [@NonSerialized]
  public bool FirstPersonPerspective
  {
    set => this.m_FirstPersonPerspective = value;
  }

  private void Awake()
  {
    if ((UnityEngine.Object) this.m_Shield == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Error: The shield is not assigned. Ensure the shield is created from the Item Manager.", (UnityEngine.Object) this);
    }
    else
    {
      this.m_Collider = this.GetComponent<Collider>();
      this.m_Collider.enabled = false;
      this.m_Character = this.m_Shield.gameObject.GetComponentInParent<UltimateCharacterLocomotion>().gameObject;
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    }
  }

  private void OnChangePerspectives(bool firstPersonPerspective)
  {
    this.m_Collider.enabled = this.m_FirstPersonPerspective == firstPersonPerspective;
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
  }
}
