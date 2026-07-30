// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Game.KinematicObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Runtime.CompilerServices;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Game;

public class KinematicObject : MonoBehaviour, IKinematicObject
{
  private Transform m_Transform;
  private Vector3 m_LastPosition;
  private Quaternion m_LastRotation;
  private int m_KinematicObjectIndex;

  public int KinematicObjectIndex
  {
    set => this.m_KinematicObjectIndex = value;
  }

  public KinematicObjectManager.UpdateLocation UpdateLocation
  {
    get => KinematicObjectManager.UpdateLocation.FixedUpdate;
  }

  private void Awake() => this.m_Transform = this.transform;

  public void OnEnable()
  {
    this.m_KinematicObjectIndex = KinematicObjectManager.RegisterKinematicObject((IKinematicObject) this);
    this.m_LastPosition = this.m_Transform.position;
    this.m_LastRotation = this.m_Transform.rotation;
  }

  public void FixedUpdate()
  {
    this.m_LastPosition = this.m_Transform.position;
    this.m_LastRotation = this.m_Transform.rotation;
  }

  public void Move()
  {
    this.m_Transform.SetPositionAndRotation(this.m_LastPosition, this.m_LastRotation);
  }

  public void OnDisable()
  {
    KinematicObjectManager.UnregisterKinematicObject(this.m_KinematicObjectIndex);
  }

  Transform IKinematicObject.transform => this.transform;
}
