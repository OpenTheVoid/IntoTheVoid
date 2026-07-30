// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.FootSoldierExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class FootSoldierExample : MonoBehaviour
{
  [SpineAnimation("Idle", "", true, false)]
  public string idleAnimation;
  [SpineAnimation("", "", true, false)]
  public string attackAnimation;
  [SpineAnimation("", "", true, false)]
  public string moveAnimation;
  [SpineSlot("", "", false, true, false)]
  public string eyesSlot;
  [SpineAttachment(true, false, false, "eyesSlot", "", "", true, false)]
  public string eyesOpenAttachment;
  [SpineAttachment(true, false, false, "eyesSlot", "", "", true, false)]
  public string blinkAttachment;
  [Range(0.0f, 0.2f)]
  public float blinkDuration = 0.05f;
  public KeyCode attackKey = KeyCode.Mouse0;
  public KeyCode rightKey = KeyCode.D;
  public KeyCode leftKey = KeyCode.A;
  public float moveSpeed = 3f;
  private SkeletonAnimation skeletonAnimation;

  private void Awake()
  {
    this.skeletonAnimation = this.GetComponent<SkeletonAnimation>();
    this.skeletonAnimation.OnRebuild += new SkeletonRenderer.SkeletonRendererDelegate(this.Apply);
  }

  private void Apply(SkeletonRenderer skeletonRenderer) => this.StartCoroutine("Blink");

  private void Update()
  {
    if (Input.GetKey(this.attackKey))
      this.skeletonAnimation.AnimationName = this.attackAnimation;
    else if (Input.GetKey(this.rightKey))
    {
      this.skeletonAnimation.AnimationName = this.moveAnimation;
      this.skeletonAnimation.Skeleton.ScaleX = 1f;
      this.transform.Translate(this.moveSpeed * Time.deltaTime, 0.0f, 0.0f);
    }
    else if (Input.GetKey(this.leftKey))
    {
      this.skeletonAnimation.AnimationName = this.moveAnimation;
      this.skeletonAnimation.Skeleton.ScaleX = -1f;
      this.transform.Translate(-this.moveSpeed * Time.deltaTime, 0.0f, 0.0f);
    }
    else
      this.skeletonAnimation.AnimationName = this.idleAnimation;
  }

  private IEnumerator Blink()
  {
    while (true)
    {
      yield return (object) new WaitForSeconds(Random.Range(0.25f, 3f));
      this.skeletonAnimation.Skeleton.SetAttachment(this.eyesSlot, this.blinkAttachment);
      yield return (object) new WaitForSeconds(this.blinkDuration);
      this.skeletonAnimation.Skeleton.SetAttachment(this.eyesSlot, this.eyesOpenAttachment);
    }
  }
}
