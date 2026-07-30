// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.SoccerDemo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

[RequireComponent(typeof (Animator))]
public class SoccerDemo : MonoBehaviour
{
  private Animator animator;
  private Vector3 defaultPosition;
  private Quaternion defaultRotation;

  private void Start()
  {
    this.animator = this.GetComponent<Animator>();
    this.defaultPosition = this.transform.position;
    this.defaultRotation = this.transform.rotation;
    this.StartCoroutine(this.ResetDelayed());
  }

  private IEnumerator ResetDelayed()
  {
    SoccerDemo soccerDemo = this;
    while (true)
    {
      yield return (object) new WaitForSeconds(3f);
      soccerDemo.transform.position = soccerDemo.defaultPosition;
      soccerDemo.transform.rotation = soccerDemo.defaultRotation;
      soccerDemo.animator.CrossFade("SoccerKick", 0.0f, 0, 0.0f);
      yield return (object) null;
    }
  }
}
