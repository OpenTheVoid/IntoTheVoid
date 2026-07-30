// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonAnimation
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity;

[ExecuteAlways]
[AddComponentMenu("Spine/SkeletonAnimation")]
public class SkeletonAnimation : SkeletonRenderer, ISkeletonAnimation, IAnimationStateComponent
{
  public Spine.AnimationState state;
  [SerializeField]
  [SpineAnimation("", "", true, false)]
  private string _animationName;
  public bool loop;
  public float timeScale = 1f;

  public Spine.AnimationState AnimationState => this.state;

  protected event UpdateBonesDelegate _UpdateLocal;

  protected event UpdateBonesDelegate _UpdateWorld;

  protected event UpdateBonesDelegate _UpdateComplete;

  public event UpdateBonesDelegate UpdateLocal
  {
    add => this._UpdateLocal += value;
    remove => this._UpdateLocal -= value;
  }

  public event UpdateBonesDelegate UpdateWorld
  {
    add => this._UpdateWorld += value;
    remove => this._UpdateWorld -= value;
  }

  public event UpdateBonesDelegate UpdateComplete
  {
    add => this._UpdateComplete += value;
    remove => this._UpdateComplete -= value;
  }

  public string AnimationName
  {
    get
    {
      if (!this.valid)
        return this._animationName;
      return this.state.GetCurrent(0)?.Animation.Name;
    }
    set
    {
      if (this._animationName == value)
        return;
      this._animationName = value;
      if (string.IsNullOrEmpty(value))
      {
        this.state.ClearTrack(0);
      }
      else
      {
        Spine.Animation animation = this.skeletonDataAsset.GetSkeletonData(false).FindAnimation(value);
        if (animation == null)
          return;
        this.state.SetAnimation(0, animation, this.loop);
      }
    }
  }

  public static SkeletonAnimation AddToGameObject(
    GameObject gameObject,
    SkeletonDataAsset skeletonDataAsset)
  {
    return SkeletonRenderer.AddSpineComponent<SkeletonAnimation>(gameObject, skeletonDataAsset);
  }

  public static SkeletonAnimation NewSkeletonAnimationGameObject(SkeletonDataAsset skeletonDataAsset)
  {
    return SkeletonRenderer.NewSpineGameObject<SkeletonAnimation>(skeletonDataAsset);
  }

  public override void ClearState()
  {
    base.ClearState();
    if (this.state == null)
      return;
    this.state.ClearTracks();
  }

  public override void Initialize(bool overwrite)
  {
    if (this.valid && !overwrite)
      return;
    base.Initialize(overwrite);
    if (!this.valid)
      return;
    this.state = new Spine.AnimationState(this.skeletonDataAsset.GetAnimationStateData());
    if (string.IsNullOrEmpty(this._animationName))
      return;
    Spine.Animation animation = this.skeletonDataAsset.GetSkeletonData(false).FindAnimation(this._animationName);
    if (animation == null)
      return;
    animation.PoseSkeleton(this.skeleton, 0.0f);
    this.skeleton.UpdateWorldTransform();
    this.state.SetAnimation(0, animation, this.loop);
  }

  private void Update() => this.Update(Time.deltaTime);

  public void Update(float deltaTime)
  {
    if (!this.valid)
      return;
    deltaTime *= this.timeScale;
    this.skeleton.Update(deltaTime);
    this.state.Update(deltaTime);
    this.state.Apply(this.skeleton);
    if (this._UpdateLocal != null)
      this._UpdateLocal((ISkeletonAnimation) this);
    this.skeleton.UpdateWorldTransform();
    if (this._UpdateWorld != null)
    {
      this._UpdateWorld((ISkeletonAnimation) this);
      this.skeleton.UpdateWorldTransform();
    }
    if (this._UpdateComplete == null)
      return;
    this._UpdateComplete((ISkeletonAnimation) this);
  }
}
