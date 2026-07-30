// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SpineBone
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine.Unity;

public class SpineBone : SpineAttributeBase
{
  public SpineBone(
    string startsWith = "",
    string dataField = "",
    bool includeNone = true,
    bool fallbackToTextField = false)
  {
    this.startsWith = startsWith;
    this.dataField = dataField;
    this.includeNone = includeNone;
    this.fallbackToTextField = fallbackToTextField;
  }

  public static Bone GetBone(string boneName, SkeletonRenderer renderer)
  {
    return renderer.skeleton != null ? renderer.skeleton.FindBone(boneName) : (Bone) null;
  }

  public static BoneData GetBoneData(string boneName, SkeletonDataAsset skeletonDataAsset)
  {
    return skeletonDataAsset.GetSkeletonData(true).FindBone(boneName);
  }
}
