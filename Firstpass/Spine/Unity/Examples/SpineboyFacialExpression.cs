// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineboyFacialExpression
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineboyFacialExpression : MonoBehaviour
{
  public SpineboyFootplanter footPlanter;
  [SpineSlot("", "", false, true, false)]
  public string eyeSlotName;
  [SpineSlot("", "", false, true, false)]
  public string mouthSlotName;
  [SpineAttachment(true, false, false, "eyeSlotName", "", "", true, false)]
  public string shockEyeName;
  [SpineAttachment(true, false, false, "eyeSlotName", "", "", true, false)]
  public string normalEyeName;
  [SpineAttachment(true, false, false, "mouthSlotName", "", "", true, false)]
  public string shockMouthName;
  [SpineAttachment(true, false, false, "mouthSlotName", "", "", true, false)]
  public string normalMouthName;
  public Slot eyeSlot;
  public Slot mouthSlot;
  public Attachment shockEye;
  public Attachment normalEye;
  public Attachment shockMouth;
  public Attachment normalMouth;
  public float balanceThreshold = 2.5f;
  public float shockDuration = 1f;
  [Header("Debug")]
  public float shockTimer;

  private void Start()
  {
    Skeleton skeleton = this.GetComponent<SkeletonAnimation>().Skeleton;
    this.eyeSlot = skeleton.FindSlot(this.eyeSlotName);
    this.mouthSlot = skeleton.FindSlot(this.mouthSlotName);
    int slotIndex1 = skeleton.FindSlotIndex(this.eyeSlotName);
    this.shockEye = skeleton.GetAttachment(slotIndex1, this.shockEyeName);
    this.normalEye = skeleton.GetAttachment(slotIndex1, this.normalEyeName);
    int slotIndex2 = skeleton.FindSlotIndex(this.mouthSlotName);
    this.shockMouth = skeleton.GetAttachment(slotIndex2, this.shockMouthName);
    this.normalMouth = skeleton.GetAttachment(slotIndex2, this.normalMouthName);
  }

  private void Update()
  {
    if ((double) Mathf.Abs(this.footPlanter.Balance) > (double) this.balanceThreshold)
      this.shockTimer = this.shockDuration;
    if ((double) this.shockTimer > 0.0)
      this.shockTimer -= Time.deltaTime;
    if ((double) this.shockTimer > 0.0)
    {
      this.eyeSlot.Attachment = this.shockEye;
      this.mouthSlot.Attachment = this.shockMouth;
    }
    else
    {
      this.eyeSlot.Attachment = this.normalEye;
      this.mouthSlot.Attachment = this.normalMouth;
    }
  }
}
