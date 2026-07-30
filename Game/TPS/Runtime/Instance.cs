// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Instance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

internal class Instance : IAnimGraphInstance
{
  bool IAnimGraphInstance.Check() => true;
  float IAnimGraphInstance.GetClipTime() => 0.0f;
  void IAnimGraphInstance.Enter() => this.SetTime(0.0f);

  void IAnimGraphInstance.OnChange() { }

  void IAnimGraphInstance.SetUseOld(bool active) { }


  private readonly AnimationLayerMixerPlayable mCombatMixer;
  private readonly IAnimGraphInstance mCreator;
  private readonly AnimatorMonitor mMonitor;
  private readonly AnimationMixerPlayable mMoveMixer;
  private readonly SkillAnimationHandler mSkillAnimationHandler;
  private readonly Vector2[] positions = new Vector2[8]
  {
    new Vector2(1f, 0.0f),
    new Vector2(1f, 1f),
    new Vector2(0.0f, 1f),
    new Vector2(-1f, 1f),
    new Vector2(-1f, 0.0f),
    new Vector2(-1f, -1f),
    new Vector2(0.0f, -1f),
    new Vector2(1f, -1f)
  };
  private Vector2 currentBlendVel;
  private Vector2 currentPosition;
  private int lastCombatIndex;
  private readonly AnimationClipPlayable[] m_Clips;
  private AnimGraph_MultClipCombat mSettings;
  private SimpleTransition<AnimationMixerPlayable> mStateTransition;

  public Instance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph graph,
    AnimGraph_MultClipCombat settings)
  {
    this.mCreator = creatorInstance;
    this.mMonitor = monitor;
    int length = settings.clipArray.Length;
    this.mCombatMixer = this.mMonitor.mCombatMixer;
    this.mMoveMixer = AnimationMixerPlayable.Create(graph, length, true);
    this.m_Clips = new AnimationClipPlayable[length];
    for (int inputIndex = 0; inputIndex < length; ++inputIndex)
    {
      ClipNode clip1 = settings.clipArray[inputIndex];
      AnimationClip clip2 = monitor.GetClip(clip1.clipName);
      AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create(graph, clip2);
      PlayableExtensions.Play<AnimationClipPlayable>(animationClipPlayable);
      this.m_Clips[inputIndex] = animationClipPlayable;
      PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this.mMoveMixer, inputIndex, animationClipPlayable, 0);
    }
    SkillVisualDefinition[] skillVisuals = this.GetSkillVisuals();
    if (skillVisuals == null)
      Debug.LogError((object) (monitor.gameObject.name + " 技能动画配置缺失"));
    else
      this.mSkillAnimationHandler = new SkillAnimationHandler(monitor, this.mCombatMixer, skillVisuals);
  }

  public void Resume() => throw new NotImplementedException();

  public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

  public void SetSpeed(float speedMult)
  {
    PlayableExtensions.SetSpeed<AnimationMixerPlayable>(this.mMoveMixer, (double) speedMult);
    PlayableExtensions.SetSpeed<AnimationLayerMixerPlayable>(this.mCombatMixer, (double) speedMult);
  }

  public bool Completed() => throw new NotImplementedException();

  public void Pause() => throw new NotImplementedException();

  public void Shutdown() => this.mSkillAnimationHandler?.Shutdown();

  public void SetPlayableInput(int portId, Playable playable, int playablePort)
  {
    throw new NotImplementedException();
  }

  public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
  {
    playable = (Playable) this.mMoveMixer;
    playablePort = 0;
  }

  public void SetTime(float time)
  {
    PlayableExtensions.SetTime<AnimationLayerMixerPlayable>(this.mCombatMixer, (double) time);
  }

  public void Update(float deltaTime)
  {
    Vector2 position = new Vector2(this.mMonitor.HorizontalMovement, this.mMonitor.ForwardMovement);
    if ((double) position.magnitude > 0.89999997615814209)
      position = this.positions[((int) Mathf.Round(Mathf.Atan2(position.y, position.x) / 0.7853982f) + 8) % 8];
    this.UpdateCombatIndex((Vector3) position);
    this.mSkillAnimationHandler?.UpdateSkill();
  }

  public bool Check()
  {
    int combatIndex = this.mMonitor.CombatIndex;
    return combatIndex < this.m_Clips.Length && combatIndex >= 0;
  }

  private void UpdateCombatIndex(Vector3 position)
  {
    int combatIndex = this.mMonitor.CombatIndex;
    if (combatIndex >= this.m_Clips.Length || combatIndex < 0)
      return;
    this.currentPosition = Vector2.SmoothDamp(this.currentPosition, (Vector2) position, ref this.currentBlendVel, 0.1f);
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.mMoveMixer, combatIndex, 1f);
    PlayableExtensions.Play<AnimationClipPlayable>(this.m_Clips[combatIndex]);
    if (combatIndex != this.lastCombatIndex)
    {
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.mMoveMixer, this.lastCombatIndex, 0.0f);
      PlayableExtensions.Pause<AnimationClipPlayable>(this.m_Clips[this.lastCombatIndex]);
    }
    this.lastCombatIndex = combatIndex;
  }
}
