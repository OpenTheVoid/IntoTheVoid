// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.DataAssetsFromExportsExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class DataAssetsFromExportsExample : MonoBehaviour
{
  public TextAsset skeletonJson;
  public TextAsset atlasText;
  public Texture2D[] textures;
  public Material materialPropertySource;
  private SpineAtlasAsset runtimeAtlasAsset;
  private SkeletonDataAsset runtimeSkeletonDataAsset;
  private SkeletonAnimation runtimeSkeletonAnimation;

  private void CreateRuntimeAssetsAndGameObject()
  {
    this.runtimeAtlasAsset = SpineAtlasAsset.CreateRuntimeInstance(this.atlasText, this.textures, this.materialPropertySource, true);
    this.runtimeSkeletonDataAsset = SkeletonDataAsset.CreateRuntimeInstance(this.skeletonJson, (AtlasAssetBase) this.runtimeAtlasAsset, true);
  }

  private IEnumerator Start()
  {
    this.CreateRuntimeAssetsAndGameObject();
    this.runtimeSkeletonDataAsset.GetSkeletonData(false);
    yield return (object) new WaitForSeconds(0.5f);
    this.runtimeSkeletonAnimation = SkeletonAnimation.NewSkeletonAnimationGameObject(this.runtimeSkeletonDataAsset);
    this.runtimeSkeletonAnimation.Initialize(false);
    this.runtimeSkeletonAnimation.Skeleton.SetSkin("base");
    this.runtimeSkeletonAnimation.Skeleton.SetSlotsToSetupPose();
    this.runtimeSkeletonAnimation.AnimationState.SetAnimation(0, "run", true);
    this.runtimeSkeletonAnimation.GetComponent<MeshRenderer>().sortingOrder = 10;
    this.runtimeSkeletonAnimation.transform.Translate(Vector3.down * 2f);
  }
}
