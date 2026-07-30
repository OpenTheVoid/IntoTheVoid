// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PoseSelect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class PoseSelect : IAnimGraphInstance
{
  bool IAnimGraphInstance.Check() => true;
  float IAnimGraphInstance.GetClipTime() => 0.0f;
  void IAnimGraphInstance.Enter() => this.SetTime(0.0f);

  void IAnimGraphInstance.OnChange() { }

  void IAnimGraphInstance.SetUseOld(bool active) { }


  private Dictionary<string, int> _dictionary;
  private AnimatorMonitor _monitor;
  private AnimationMixerPlayable _playable;
  private string _poseCondition;
  private PoseAnimationStateEntry[] _poseStateArray;
  protected SimpleTransition<AnimationMixerPlayable> m_PoseTranstion;
  protected Dictionary<string, float> m_TransitionTimeDic;

  public PoseSelect(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph graph)
  {
    this._monitor = monitor;
  }

  public void Enter()
  {
    int index;
    if (this._poseCondition.StringIsNull() || !this._dictionary.TryGetValue(this._poseCondition, out index))
      return;
    this._poseStateArray[index].controller.Enter();
  }

  public void Update(float deltaTime)
  {
    if (this._poseCondition.StringIsNull())
      return;
    int activePort;
    if (this._dictionary.TryGetValue(this._poseCondition, out activePort))
    {
      float num;
      if (this.m_TransitionTimeDic.TryGetValue(this._poseCondition, out num))
        this.m_PoseTranstion.Update(activePort, 1f / num, deltaTime);
      else
        this.m_PoseTranstion.Update(activePort, 5f, deltaTime);
    }
    foreach (PoseAnimationStateEntry poseState in this._poseStateArray)
      poseState.controller.Update(deltaTime);
  }

  public SkillVisualDefinition[] GetSkillVisuals() => (SkillVisualDefinition[]) null;

  public void SetSpeed(float speed)
  {
  }

  public void SetTime(float time)
  {
  }

  public void Shutdown()
  {
    for (int inputIndex = 0; inputIndex < this._poseStateArray.Length; ++inputIndex)
    {
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._playable, inputIndex, 0.0f);
      this._poseStateArray[inputIndex].controller?.Shutdown();
    }
    if (PlayableExtensions.GetInputCount<AnimationMixerPlayable>(this._playable) <= 0)
      return;
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._playable, 0, 1f);
  }

  public bool Completed() => false;

  public void SetPlayableInput(int portId, Playable playable, int playablePort)
  {
  }

  public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
  {
  }

  public void Pause()
  {
  }

  public void Resume()
  {
  }

  public float GetClipTime() => 0.0f;

  public void SetCondition(string poseCondition) => this._poseCondition = poseCondition;

  public void Init(AnimationMixerPlayable playable, PoseAnimationStateEntry[] poseStateArray)
  {
    if (poseStateArray == null)
      return;
    this._poseStateArray = poseStateArray;
    int[] numArray = new int[poseStateArray.Length];
    for (int index = 0; index < poseStateArray.Length; ++index)
      numArray[index] = poseStateArray[index].port;
    this._playable = playable;
    this.m_PoseTranstion = new SimpleTransition<AnimationMixerPlayable>(playable, numArray);
    this._dictionary = new Dictionary<string, int>();
    this.m_TransitionTimeDic = new Dictionary<string, float>();
    for (int index = 0; index < poseStateArray.Length; ++index)
    {
      if (poseStateArray[index].PoseIndex != null)
      {
        this._dictionary[poseStateArray[index].PoseIndex] = numArray[index];
        this.m_TransitionTimeDic[poseStateArray[index].PoseIndex] = poseStateArray[index].transitionTime;
      }
    }
  }

  public float GetTime() => 0.0f;
}
