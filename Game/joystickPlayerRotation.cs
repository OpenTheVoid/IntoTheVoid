// Decompiled with JetBrains decompiler
// Type: joystickPlayerRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Input;
using Opsive.UltimateCharacterController.Utility;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class joystickPlayerRotation : 
  IEffectRotation,
  IDynamicReference,
  IDynamicCopy<IEffectRotation>,
  IReference
{
  public Quaternion GetEffectRotation(ComponentData componentData)
  {
    UltimateCharacterLocomotionHandler locomotionHandler = Singleton<CharacterManager>.instance.CharacterObj.CharacterLocomotionHandler;
    PlayerInput getPlayerInput = locomotionHandler.getPlayerInput;
    float axis1 = getPlayerInput.GetAxis(locomotionHandler.HorizontalInputName);
    float axis2 = getPlayerInput.GetAxis(locomotionHandler.ForwardInputName);
    if ((double) Mathf.Abs(axis1) <= 1.4012984643248171E-45 && (double) Mathf.Abs(axis2) <= 1.4012984643248171E-45)
      return componentData.Caster == null || componentData.Caster.Invalid() ? Quaternion.identity : Quaternion.LookRotation(componentData.Caster.beObject.CachedTransform.forward);
    Vector3 right = UnityEngineUtility.FindCamera(Singleton<CharacterManager>.instance.CharacterObj.gameObject).transform.right;
    Vector3 vector3 = Quaternion.AngleAxis(-90f, Vector3.up) * right;
    return Quaternion.LookRotation(right * axis1 + vector3 * axis2);
  }

  public bool CheckIsValid(ComponentData componentData) => true;

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectRotation Copy()
  {
    return (IEffectRotation) ReferencePool.Acquire<joystickPlayerRotation>();
  }

  public void Clear()
  {
  }
}
