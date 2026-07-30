// Decompiled with JetBrains decompiler
// Type: RPGCharacterAnims.IKHandsFREE
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace RPGCharacterAnims;

public class IKHandsFREE : MonoBehaviour
{
  private Animator animator;
  private RPGCharacterWeaponControllerFREE rpgCharacterWeaponController;
  public Transform leftHandObj;
  public Transform attachLeft;
  [Range(0.0f, 1f)]
  public float leftHandPositionWeight;
  [Range(0.0f, 1f)]
  public float leftHandRotationWeight;
  private Transform blendToTransform;

  private void Awake()
  {
    this.animator = this.GetComponent<Animator>();
    this.rpgCharacterWeaponController = this.GetComponent<RPGCharacterWeaponControllerFREE>();
  }

  private void OnAnimatorIK(int layerIndex)
  {
    if (!((Object) this.leftHandObj != (Object) null))
      return;
    this.animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, this.leftHandPositionWeight);
    this.animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, this.leftHandRotationWeight);
    this.animator.SetIKPosition(AvatarIKGoal.LeftHand, this.attachLeft.position);
    this.animator.SetIKRotation(AvatarIKGoal.LeftHand, this.attachLeft.rotation);
  }

  public IEnumerator _BlendIK(bool blendOn, float delay, float timeToBlend, int weapon)
  {
    if (weapon > 0)
    {
      this.GetCurrentWeaponAttachPoint(weapon);
      yield return (object) new WaitForSeconds(delay);
      float t = 0.0f;
      float blendTo = 0.0f;
      float blendFrom = 0.0f;
      if (blendOn)
        blendTo = 1f;
      else
        blendFrom = 1f;
      while ((double) t < 1.0)
      {
        t += Time.deltaTime / timeToBlend;
        this.attachLeft = this.blendToTransform;
        this.leftHandPositionWeight = Mathf.Lerp(blendFrom, blendTo, t);
        this.leftHandRotationWeight = Mathf.Lerp(blendFrom, blendTo, t);
        yield return (object) null;
      }
      this.rpgCharacterWeaponController.isSwitchingFinished = true;
    }
  }

  private void GetCurrentWeaponAttachPoint(int weapon)
  {
    if (weapon != 1)
      return;
    this.blendToTransform = this.rpgCharacterWeaponController.twoHandSword.transform.GetChild(0).transform;
  }
}
