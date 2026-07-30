// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Items.ThirdPersonFlashlightProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Items;

public class ThirdPersonFlashlightProperties : 
  ThirdPersonItemProperties,
  IFlashlightPerspectiveProperties
{
  [Tooltip("A reference to the light used by the flashlight.")]
  [SerializeField]
  protected GameObject m_Light;

  [NonSerialized]
  public GameObject Light
  {
    get => this.m_Light;
    set => this.m_Light = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_Light.SetActive(false);
  }
}
