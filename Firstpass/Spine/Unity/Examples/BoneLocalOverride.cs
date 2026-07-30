// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.BoneLocalOverride
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class BoneLocalOverride : MonoBehaviour
{
  [SpineBone("", "", true, false)]
  public string boneName;
  [Space]
  [Range(0.0f, 1f)]
  public float alpha = 1f;
  [Space]
  public bool overridePosition = true;
  public Vector2 localPosition;
  [Space]
  public bool overrideRotation = true;
  [Range(0.0f, 360f)]
  public float rotation;
  private ISkeletonAnimation spineComponent;
  private Bone bone;

  private void Awake()
  {
    this.spineComponent = this.GetComponent<ISkeletonAnimation>();
    if (this.spineComponent == null)
    {
      this.enabled = false;
    }
    else
    {
      this.spineComponent.UpdateLocal += new UpdateBonesDelegate(this.OverrideLocal);
      if (this.bone != null)
        return;
      this.enabled = false;
    }
  }

  private void OverrideLocal(ISkeletonAnimation animated)
  {
    if (this.bone == null || this.bone.Data.Name != this.boneName)
    {
      if (string.IsNullOrEmpty(this.boneName))
        return;
      this.bone = this.spineComponent.Skeleton.FindBone(this.boneName);
      if (this.bone == null)
      {
        Debug.LogFormat("Cannot find bone: '{0}'", new object[1]
        {
          (object) this.boneName
        });
        return;
      }
    }
    if (this.overridePosition)
    {
      this.bone.X = Mathf.Lerp(this.bone.X, this.localPosition.x, this.alpha);
      this.bone.Y = Mathf.Lerp(this.bone.Y, this.localPosition.y, this.alpha);
    }
    if (!this.overrideRotation)
      return;
    this.bone.Rotation = Mathf.Lerp(this.bone.Rotation, this.rotation, this.alpha);
  }
}
