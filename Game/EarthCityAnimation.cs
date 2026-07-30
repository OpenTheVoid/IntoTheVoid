// Decompiled with JetBrains decompiler
// Type: EarthCityAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class EarthCityAnimation : MonoBehaviour
{
  public Animator animator;
  public bool hasPlay;

  private void Awake()
  {
    this.animator = this.GetComponent<Animator>();
    this.animator.keepAnimatorStateOnDisable = true;
  }

  public void HideLine()
  {
    this.animator.Play("City_Line_Hide");
    this.animator.Update(0.0f);
  }

  public void PlayLineAnim() => this.animator.Play("City_Line_Show");

  public void LineAnimEnd(int a) => GlobalEvent.DispatchEvent("EarthLineAnimEnd", (object) this);

  public void LineAnimNext(int a) => GlobalEvent.DispatchEvent("EarthLineAnimNext", (object) this);
}
