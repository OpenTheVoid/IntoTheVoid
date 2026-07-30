// Decompiled with JetBrains decompiler
// Type: SceneAnimatorIdentifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class SceneAnimatorIdentifier : MonoBehaviour
{
  public string Tag;
  private Animator RootAnimator;
  private Dictionary<string, Animator> childAnimator;

  private void Start()
  {
    this.childAnimator = new Dictionary<string, Animator>();
    this.RootAnimator = this.GetComponent<Animator>();
    foreach (Animator componentsInChild in this.GetComponentsInChildren<Animator>())
      this.childAnimator[componentsInChild.gameObject.name] = componentsInChild;
  }

  public void SetChildFloat(string childName, string name, float value)
  {
    Animator animator;
    if (!this.childAnimator.TryGetValue(childName, out animator))
      return;
    animator.SetFloat(name, value);
  }

  public void SetFloat(string name, float value) => this.RootAnimator.SetFloat(name, value);
}
