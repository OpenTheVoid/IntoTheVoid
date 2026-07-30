// Decompiled with JetBrains decompiler
// Type: RootMotion.AvatarUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace RootMotion;

public class AvatarUtility
{
  public static Quaternion GetPostRotation(Avatar avatar, AvatarIKGoal avatarIKGoal)
  {
    int num = (int) AvatarUtility.HumanIDFromAvatarIKGoal(avatarIKGoal);
    if (num == 55)
      throw new InvalidOperationException("Invalid human id.");
    MethodInfo method = typeof (Avatar).GetMethod(nameof (GetPostRotation), BindingFlags.Instance | BindingFlags.NonPublic);
    if (method == (MethodInfo) null)
      throw new InvalidOperationException("Cannot find GetPostRotation method.");
    return (Quaternion) method.Invoke((object) avatar, new object[1]
    {
      (object) num
    });
  }

  public static TQ GetIKGoalTQ(
    Avatar avatar,
    float humanScale,
    AvatarIKGoal avatarIKGoal,
    TQ bodyPositionRotation,
    TQ boneTQ)
  {
    int num = (int) AvatarUtility.HumanIDFromAvatarIKGoal(avatarIKGoal);
    if (num == 55)
      throw new InvalidOperationException("Invalid human id.");
    MethodInfo method1 = typeof (Avatar).GetMethod("GetAxisLength", BindingFlags.Instance | BindingFlags.NonPublic);
    if (method1 == (MethodInfo) null)
      throw new InvalidOperationException("Cannot find GetAxisLength method.");
    MethodInfo method2 = typeof (Avatar).GetMethod("GetPostRotation", BindingFlags.Instance | BindingFlags.NonPublic);
    if (method2 == (MethodInfo) null)
      throw new InvalidOperationException("Cannot find GetPostRotation method.");
    Quaternion quaternion1 = (Quaternion) method2.Invoke((object) avatar, new object[1]
    {
      (object) num
    });
    TQ ikGoalTq = new TQ(boneTQ.t, boneTQ.q * quaternion1);
    if (avatarIKGoal == AvatarIKGoal.LeftFoot || avatarIKGoal == AvatarIKGoal.RightFoot)
    {
      Vector3 vector3 = new Vector3((float) method1.Invoke((object) avatar, new object[1]
      {
        (object) num
      }), 0.0f, 0.0f);
      ikGoalTq.t += ikGoalTq.q * vector3;
    }
    Quaternion quaternion2 = Quaternion.Inverse(bodyPositionRotation.q);
    ikGoalTq.t = quaternion2 * (ikGoalTq.t - bodyPositionRotation.t);
    ikGoalTq.q = quaternion2 * ikGoalTq.q;
    ikGoalTq.t /= humanScale;
    ikGoalTq.q = Quaternion.LookRotation(ikGoalTq.q * Vector3.forward, ikGoalTq.q * Vector3.up);
    return ikGoalTq;
  }

  public static HumanBodyBones HumanIDFromAvatarIKGoal(AvatarIKGoal avatarIKGoal)
  {
    HumanBodyBones humanBodyBones = HumanBodyBones.LastBone;
    switch (avatarIKGoal)
    {
      case AvatarIKGoal.LeftFoot:
        humanBodyBones = HumanBodyBones.LeftFoot;
        break;
      case AvatarIKGoal.RightFoot:
        humanBodyBones = HumanBodyBones.RightFoot;
        break;
      case AvatarIKGoal.LeftHand:
        humanBodyBones = HumanBodyBones.LeftHand;
        break;
      case AvatarIKGoal.RightHand:
        humanBodyBones = HumanBodyBones.RightHand;
        break;
    }
    return humanBodyBones;
  }
}
