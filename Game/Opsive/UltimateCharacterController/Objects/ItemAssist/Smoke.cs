// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ItemAssist.Smoke
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Objects.ItemAssist;

public class Smoke : MonoBehaviour
{
  private GameObject m_GameObject;
  private Transform m_Transform;
  private Item m_Item;
  private int m_ItemActionID;
  private ParticleSystem[] m_Particles;
  private ParticleSystemSimulationSpace[] m_SimulationSpace;
  private GameObject m_Character;
  private int m_StartLayer;

  private void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    this.m_Particles = this.GetComponentsInChildren<ParticleSystem>();
    this.m_SimulationSpace = new ParticleSystemSimulationSpace[this.m_Particles.Length];
    this.m_StartLayer = this.m_GameObject.layer;
  }

  public void Show(Item item, int itemActionID, UltimateCharacterLocomotion characterLocomotion)
  {
    this.m_Character = characterLocomotion.gameObject;
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    this.m_Item = item;
    this.m_ItemActionID = itemActionID;
    this.m_GameObject.layer = characterLocomotion.FirstPersonPerspective ? LayerManager.Overlay : this.m_StartLayer;
    float num1 = 0.0f;
    for (int index = 0; index < this.m_Particles.Length; ++index)
    {
      this.m_Particles[index].Play();
      ParticleSystem.MainModule main = this.m_Particles[index].main;
      ParticleSystem.MinMaxCurve startLifetime = (main).startLifetime;
      float num2;
      if ((double) (num2 = (startLifetime).Evaluate(0.0f)) > (double) num1)
        num1 = num2;
    }
    SchedulerBase.Schedule(num1, new Action(this.DestroySelf));
  }

  public void DestroySelf() => ObjectPoolBase.Destroy(this.m_GameObject);

  private void OnChangePerspectives(bool firstPersonPerspective)
  {
    for (int index1 = 0; index1 < this.m_Particles.Length; ++index1)
    {
      ParticleSystemSimulationSpace[] simulationSpace1 = this.m_SimulationSpace;
      int index2 = index1;
      ParticleSystem.MainModule main1 = this.m_Particles[index1].main;
      ParticleSystemSimulationSpace simulationSpace2 = (main1).simulationSpace;
      simulationSpace1[index2] = simulationSpace2;
      ParticleSystem.MainModule main2 = this.m_Particles[index1].main;
      (main2).simulationSpace = (ParticleSystemSimulationSpace) 0;
    }
    Vector3 localPosition = this.m_Transform.localPosition;
    Quaternion rotation = this.m_Transform.rotation;
    ItemAction itemAction = this.m_Item.ItemActions[this.m_ItemActionID];
    this.m_Transform.parent = ((firstPersonPerspective ? itemAction.FirstPersonPerspectiveProperties : itemAction.ThirdPersonPerspectiveProperties) as IShootableWeaponPerspectiveProperties).SmokeLocation;
    this.m_Transform.localPosition = localPosition;
    this.m_Transform.rotation = rotation;
    for (int index = 0; index < this.m_Particles.Length; ++index)
    {
      ParticleSystem.MainModule main = this.m_Particles[index].main;
      (main).simulationSpace = (ParticleSystemSimulationSpace) (int) this.m_SimulationSpace[index];
    }
    this.m_GameObject.layer = firstPersonPerspective ? LayerManager.Overlay : this.m_StartLayer;
  }

  private void OnDisable()
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    this.m_Character = (GameObject) null;
  }
}
