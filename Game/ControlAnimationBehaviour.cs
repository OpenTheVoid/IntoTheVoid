// Decompiled with JetBrains decompiler
// Type: ControlAnimationBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSFramework;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class ControlAnimationBehaviour : PlayableBehaviour
{
  public int resID;
  public Vector3 spawnOffset;
  public GameObject owner;
  private CommonEntityData _commonEntityData;
  private PlayableDirector _mainDirector;
  private double _syncTime;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    this._mainDirector = PlayableExtensions.GetGraph<Playable>(playable).GetResolver() as PlayableDirector;
    this._syncTime = !((Object) this._mainDirector != (Object) null) ? 0.0 : this._mainDirector.time;
    this._commonEntityData = EntityExtension.ShowCommonEntity(this.resID, (CreateBeObjectSuccessCallback) (entity =>
    {
      GameObject gameObject = entity.gameObject;
      Vector3 vector3 = this.owner.transform.position + this.owner.transform.TransformDirection(this.spawnOffset);
      gameObject.transform.localScale = this.owner.transform.lossyScale;
      gameObject.transform.position = vector3;
      gameObject.transform.rotation = this.owner.transform.rotation;
      this.SyncSubTimelineTime(gameObject);
    }));
  }

  private void SyncSubTimelineTime(GameObject entityObject)
  {
    if ((Object) entityObject == (Object) null)
      return;
    PlayableDirector componentInChildren = entityObject.GetComponentInChildren<PlayableDirector>();
    if ((Object) componentInChildren == (Object) null)
      return;
    componentInChildren.time = this._syncTime;
    componentInChildren.Evaluate();
    componentInChildren.Play();
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
  }

  public override void OnBehaviourPause(Playable playable, FrameData info) => this.Dispose();

  public override void OnGraphStop(Playable playable) => this.Dispose();

  private void Dispose()
  {
    if (this._commonEntityData == null)
      return;
    EntityExtension.HideEntityWithLoading(this._commonEntityData.Id);
    this._commonEntityData = (CommonEntityData) null;
  }
}
