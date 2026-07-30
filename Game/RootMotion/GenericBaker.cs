// Decompiled with JetBrains decompiler
// Type: RootMotion.GenericBaker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion;

public class GenericBaker : Baker
{
  [Tooltip("If true, produced AnimationClips will be marked as Legacy and usable with the Legacy animation system.")]
  public bool markAsLegacy;
  [Tooltip("Root Transform of the hierarchy to bake.")]
  public Transform root;
  [Tooltip("Root Node used for root motion.")]
  public Transform rootNode;
  [Tooltip("List of Transforms to ignore, rotation curves will not be baked for these Transforms.")]
  public Transform[] ignoreList;
  [Tooltip("LocalPosition curves will be baked for these Transforms only. If you are baking a character, the pelvis bone should be added to this array.")]
  public Transform[] bakePositionList;
  private BakerTransform[] children = new BakerTransform[0];
  private BakerTransform rootChild;
  private int rootChildIndex = -1;

  private void Awake()
  {
    Transform[] componentsInChildren = this.root.GetComponentsInChildren<Transform>();
    this.children = new BakerTransform[0];
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if (!this.IsIgnored(componentsInChildren[index]))
      {
        Array.Resize<BakerTransform>(ref this.children, this.children.Length + 1);
        bool isRootNode = (UnityEngine.Object) componentsInChildren[index] == (UnityEngine.Object) this.rootNode;
        if (isRootNode)
          this.rootChildIndex = this.children.Length - 1;
        this.children[this.children.Length - 1] = new BakerTransform(componentsInChildren[index], this.root, this.BakePosition(componentsInChildren[index]), isRootNode);
      }
    }
  }

  protected override Transform GetCharacterRoot() => this.root;

  protected override void OnStartBaking()
  {
    for (int index = 0; index < this.children.Length; ++index)
    {
      this.children[index].Reset();
      if (index == this.rootChildIndex)
        this.children[index].SetRelativeSpace(this.root.position, this.root.rotation);
    }
  }

  protected override void OnSetLoopFrame(float time)
  {
    for (int index = 0; index < this.children.Length; ++index)
      this.children[index].AddLoopFrame(time);
  }

  protected override void OnSetCurves(ref AnimationClip clip)
  {
    for (int index = 0; index < this.children.Length; ++index)
      this.children[index].SetCurves(ref clip);
  }

  protected override void OnSetKeyframes(float time, bool lastFrame)
  {
    for (int index = 0; index < this.children.Length; ++index)
      this.children[index].SetKeyframes(time);
  }

  private bool IsIgnored(Transform t)
  {
    for (int index = 0; index < this.ignoreList.Length; ++index)
    {
      if ((UnityEngine.Object) t == (UnityEngine.Object) this.ignoreList[index])
        return true;
    }
    return false;
  }

  private bool BakePosition(Transform t)
  {
    for (int index = 0; index < this.bakePositionList.Length; ++index)
    {
      if ((UnityEngine.Object) t == (UnityEngine.Object) this.bakePositionList[index])
        return true;
    }
    return false;
  }
}
