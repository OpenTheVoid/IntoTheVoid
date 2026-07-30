// Decompiled with JetBrains decompiler
// Type: BeObjectEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
public class BeObjectEventBehaviour : PlayableBehaviour
{
  public BeObjectEventTrack Track;
  public PlayableDirector PlayableDirector;
  public bool IsCharacter;
  public bool SetVisible;
  public bool Visible;
  public bool SetPosAndRot;
  public bool SetOriginalPosAndRot;
  public Vector3 Position;
  public Quaternion Rotation;
  public bool SetScale;
  public bool SetOriginalScale;
  public Vector3 Scale;
  public bool SetAI;
  public bool ActiveAI;
  public bool SetLOD;
  public bool ActiveLOD;
  public bool Disband;
  private BeObject _beObject;
  private Vector3 _originalScale;
  private Vector3 _originalPosition;
  private Quaternion _originalRotation;
  private bool _originalActiveLOD;
  private LODGroup _LODGroup;

  public override void OnGraphStart(Playable playable)
  {
    this._beObject = this.GetBoundBeObject(playable);
    if (!(bool) (Object) this._beObject || !(bool) (Object) this._beObject.transform)
      return;
    if (this.SetOriginalPosAndRot)
    {
      this._originalPosition = this._beObject.transform.position;
      this._originalRotation = this._beObject.transform.rotation;
    }
    if (this.SetScale)
      this._originalScale = this._beObject.transform.localScale;
    if (!this.SetLOD)
      return;
    this._originalActiveLOD = this.ActiveLOD;
    this._LODGroup = GameObjectExtensions.GetCachedComponent<LODGroup>(this._beObject.gameObject);
  }

  public override void OnGraphStop(Playable playable)
  {
    if (!this.SetLOD || !(bool) (Object) this._LODGroup)
      return;
    this._LODGroup.enabled = this._originalActiveLOD;
  }

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if ((Object) this._beObject == (Object) null)
      return;
    if (this.IsCharacter)
    {
      if (this.SetVisible)
        TimelineManager.SetCharacterVisible(this.Visible);
      if (!this.SetPosAndRot || !(this._beObject is CharacterObject beObject))
        return;
      if (this.SetOriginalPosAndRot)
        beObject.CharacterLocomotion.SetPositionAndRotation(this._originalPosition, this._originalRotation, true, false);
      else
        beObject.CharacterLocomotion.SetPositionAndRotation(this.Position, this.Rotation, true, false);
    }
    else
    {
      if (!((Object) this._beObject != (Object) null) || this._beObject.beUnit == null || this._beObject.beUnit.Invalid())
        return;
      if (this.Disband && (bool) (Object) this.PlayableDirector)
      {
        foreach (PlayableBinding output in this.PlayableDirector.playableAsset.outputs)
        {
          if (output.streamName.Contains(((Object) this.Track).name) && output.sourceObject is AnimationTrack)
            this.PlayableDirector.SetGenericBinding(output.sourceObject, (Object) null);
        }
      }
      if (this.SetVisible)
        this._beObject.Visible = this.Visible;
      if (this.SetAI && this._beObject is BeAIObject beObject)
      {
        if (this.ActiveAI)
        {
          if (this._beObject.Visible)
            beObject.ExitAppearState();
        }
        else
          beObject.ChangeAIState(false);
      }
      if (this.SetPosAndRot)
      {
        if (this.SetOriginalPosAndRot)
          this._beObject.transform.SetPositionAndRotation(this._originalPosition, this._originalRotation);
        else
          this._beObject.transform.SetPositionAndRotation(this.Position, this.Rotation);
      }
      if (this.SetScale)
        this._beObject.transform.localScale = this.SetOriginalPosAndRot ? this._originalScale : this.Scale;
      if (!this.SetLOD || !(bool) (Object) this._LODGroup)
        return;
      this._LODGroup.enabled = this.ActiveLOD;
    }
  }

  private BeObject GetBoundBeObject(Playable playable)
  {
    if (PlayableExtensions.IsNull<Playable>(playable) || (Object) this.Track == (Object) null)
      return (BeObject) null;
    PlayableDirector resolver = PlayableExtensions.GetGraph<Playable>(playable).GetResolver() as PlayableDirector;
    if ((Object) resolver == (Object) null)
      return (BeObject) null;
    return resolver.GetGenericBinding((Object) this.Track) is BeObject genericBinding ? genericBinding : (BeObject) null;
  }
}
