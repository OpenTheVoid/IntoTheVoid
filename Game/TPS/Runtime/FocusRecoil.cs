// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FocusRecoil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class FocusRecoil : ExtraRecoilBase
{
  public override bool Condition(GameObject ownerObj)
  {
    BeObject beObject = ownerObj.TryGetBeObject();
    if ((Object) beObject == (Object) null || !(beObject is CharacterObject characterObject))
      return false;
    FocusState focusStateAbility = characterObject.FocusStateAbility;
    return focusStateAbility != null && focusStateAbility.IsEffect;
  }

  public override void Invoke(ThirdPerson thirdPerson, GameObject ownerObj)
  {
    if ((double) this.posDamping == 0.0 || (double) this.rotDamping == 0.0)
    {
      LogManager.LogError($"@策划,请检查后坐力组件,{ownerObj.name}  ExtraRecoilBase: damp = 0!!!");
    }
    else
    {
      BeUnit beUnit = ownerObj.TryGetBeUnit();
      // ISSUE: explicit non-virtual call
      float num1 = beUnit != null ? (beUnit.GetAttrValue(AttributeType.HoriRecoilFix, AttributeStateType.Final, false)) : 1f;
      // ISSUE: explicit non-virtual call
      float num2 = beUnit != null ? (beUnit.GetAttrValue(AttributeType.VertRecoilFix, AttributeStateType.Final, false)) : 1f;
      Vector3 positional = this.Positional;
      Vector3 rotational = this.Rotational;
      Vector3 force1 = new Vector3(positional.x * num1, positional.y * num2, positional.z * num1);
      Vector3 force2 = new Vector3(rotational.x * num2, rotational.y * num1, rotational.z * num2);
      thirdPerson.SecondaryPositionSpring.ClearDelayEvent();
      thirdPerson.SetSecondaryPositionSpring(this.posStiffness, this.posDamping);
      thirdPerson.AddSecondaryPositionalForce(force1, this.posFrames, this.posRestAccumulation);
      thirdPerson.SecondaryRotationSpring.ClearDelayEvent();
      thirdPerson.SetSecondaryRotationSpring(this.rotStiffness, this.rotDamping);
      thirdPerson.AddSecondaryRotationalForce(force2, this.rotFrames, this.rotRestAccumulation);
    }
  }
}
