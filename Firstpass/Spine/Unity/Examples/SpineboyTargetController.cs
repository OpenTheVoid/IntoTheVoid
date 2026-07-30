// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineboyTargetController
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineboyTargetController : MonoBehaviour
{
  public SkeletonAnimation skeletonAnimation;
  [SpineBone("", "skeletonAnimation", true, false)]
  public string boneName;
  public Camera camera;
  private Bone bone;

  private void OnValidate()
  {
    if (!((Object) this.skeletonAnimation == (Object) null))
      return;
    this.skeletonAnimation = this.GetComponent<SkeletonAnimation>();
  }

  private void Start() => this.bone = this.skeletonAnimation.Skeleton.FindBone(this.boneName);

  private void Update()
  {
    Vector3 position = this.skeletonAnimation.transform.InverseTransformPoint(this.camera.ScreenToWorldPoint(Input.mousePosition));
    position.x *= this.skeletonAnimation.Skeleton.ScaleX;
    position.y *= this.skeletonAnimation.Skeleton.ScaleY;
    this.bone.SetLocalPosition(position);
  }
}
