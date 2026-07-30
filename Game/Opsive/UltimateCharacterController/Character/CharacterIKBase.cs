// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.CharacterIKBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.StateSystem;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public abstract class CharacterIKBase : StateBehavior
{
  protected Func<CharacterIKBase.IKGoal, Vector3, Quaternion, Vector3> m_OnUpdateIKPosition;
  protected Func<CharacterIKBase.IKGoal, Quaternion, Vector3, Quaternion> m_OnUpdateIKRotation;

  public Func<CharacterIKBase.IKGoal, Vector3, Quaternion, Vector3> OnUpdateIKPosition
  {
    get => this.m_OnUpdateIKPosition;
    set => this.m_OnUpdateIKPosition = value;
  }

  public Func<CharacterIKBase.IKGoal, Quaternion, Vector3, Quaternion> OnUpdateIKRotation
  {
    get => this.m_OnUpdateIKRotation;
    set => this.m_OnUpdateIKRotation = value;
  }

  public abstract void Move(bool fixedUpdate);

  public abstract void SetItemIKTargets(
    Transform itemTransform,
    Transform itemHand,
    Transform nonDominantHandTarget,
    Transform nonDominantHandElbowTarget);

  public abstract void SetAbilityIKTarget(
    Transform target,
    CharacterIKBase.IKGoal ikGoal,
    float duration);

  public enum IKGoal
  {
    LeftHand,
    LeftElbow,
    RightHand,
    RightElbow,
    LeftFoot,
    LeftKnee,
    RightFoot,
    RightKnee,
    Last,
  }
}
