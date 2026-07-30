// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Items.ThirdPersonGrenadeItemProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using Opsive.UltimateCharacterController.Objects;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Items;

public class ThirdPersonGrenadeItemProperties : 
  ThirdPersonThrowableItemProperties,
  IGrenadeItemPerspectiveProperties
{
  [Tooltip("A reference to the pin attachment transform.")]
  [SerializeField]
  protected Transform m_PinAttachmentLocation;
  [Tooltip("The ID of the pin attachment transform. This field will be used if the value is not -1 and the location is null.")]
  [SerializeField]
  protected int m_PinAttachmentLocationID = -1;

  [NonSerialized]
  public Transform PinAttachmentLocation
  {
    get => this.m_PinAttachmentLocation;
    set => this.m_PinAttachmentLocation = value;
  }

  [NonSerialized]
  public int PinAttachmentLocationID
  {
    get => this.m_PinAttachmentLocationID;
    set => this.m_PinAttachmentLocationID = value;
  }

  protected override void Awake()
  {
    base.Awake();
    if (!((Object) this.m_PinAttachmentLocation == (Object) null) || this.m_PinAttachmentLocationID == -1)
      return;
    ObjectIdentifier[] componentsInChildren = this.GetComponentInParent<UltimateCharacterLocomotion>().gameObject.GetComponentsInChildren<ObjectIdentifier>();
    if (componentsInChildren.Length == 0)
      return;
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if ((long) componentsInChildren[index].ID == (long) this.m_PinAttachmentLocationID)
      {
        this.m_PinAttachmentLocation = componentsInChildren[index].transform;
        break;
      }
    }
    if (!((Object) this.m_PinAttachmentLocation == (Object) null))
      return;
    Debug.LogWarning((object) $"Warning: Unable to find the third person pin attachment ObjectIdentifier with the ID {this.m_PinAttachmentLocationID.ToString()} for item {this.name}.");
    this.m_PinAttachmentLocation = componentsInChildren[0].transform;
  }
}
