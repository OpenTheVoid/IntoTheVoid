// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.AnimatorUpdate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using System.Runtime.CompilerServices;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

[RequireComponent(typeof (Animator))]
public class AnimatorUpdate : MonoBehaviour, IKinematicObject
{
  private Animator m_Animator;
  private int m_KinematicObjectIndex;

  public int KinematicObjectIndex
  {
    set => this.m_KinematicObjectIndex = value;
  }

  public KinematicObjectManager.UpdateLocation UpdateLocation
  {
    get
    {
      return this.m_Animator.updateMode != AnimatorUpdateMode.AnimatePhysics ? KinematicObjectManager.UpdateLocation.Update : KinematicObjectManager.UpdateLocation.FixedUpdate;
    }
  }

  private void Awake()
  {
    this.m_Animator = this.GetComponent<Animator>();
    this.m_Animator.enabled = false;
  }

  private void OnEnable()
  {
    this.m_KinematicObjectIndex = KinematicObjectManager.RegisterKinematicObject((IKinematicObject) this);
  }

  public void Move() => this.m_Animator.Update(Time.fixedDeltaTime);

  private void OnDisable()
  {
    KinematicObjectManager.UnregisterKinematicObject(this.m_KinematicObjectIndex);
  }

  Transform IKinematicObject.transform => this.transform;
}
