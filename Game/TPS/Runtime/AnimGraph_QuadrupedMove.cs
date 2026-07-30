// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_QuadrupedMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class AnimGraph_QuadrupedMove : AnimGraphState
{
  public BlendSpaceNode[] blendNodes;
  public float speed = 1f;
  public float turnWeightMultiplier = 2f;

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_QuadrupedMove.Instance(creatorInstance, monitor, playableGraph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    return this.blendNodes == null ? new string[0] : ((IEnumerable<BlendSpaceNode>) this.blendNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)).ToArray<string>();
  }

  private class Instance : IAnimGraphInstance
  {
    bool IAnimGraphInstance.Check() => true;

    float IAnimGraphInstance. GetClipTime() => 0.0f;

    void IAnimGraphInstance.Enter() => this.SetTime(0.0f);

    void IAnimGraphInstance.OnChange()
    {
    }

    void IAnimGraphInstance.SetUseOld(bool active)
    {
    }


    private readonly float defaultSpeed;
    private readonly float m_TurnWeightMultiplier;
    private readonly BlendTree2dSimpleDirectional m_BlendTree;
    private readonly AnimatorMonitor m_Monitor;
    private readonly IAnimGraphInstance mCreator;
    private readonly UltimateCharacterLocomotion m_CharacterLocomotion;
    private Vector2 currentPosition;
    private Vector2 currentBlendVel;
    private Playable m_RootPlayable;

    public Instance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_QuadrupedMove settings)
    {
      this.mCreator = creatorInstance;
      this.m_Monitor = monitor;
      this.defaultSpeed = settings.speed;
      this.m_TurnWeightMultiplier = settings.turnWeightMultiplier;
      if (this.m_Monitor.BeUnit is CharacterUnit beUnit)
      {
        CharacterObject beObject = beUnit.beObject;
        if ((UnityEngine.Object) beObject != (UnityEngine.Object) null)
          this.m_CharacterLocomotion = beObject.CharacterLocomotion;
      }
      if (settings.blendNodes != null && settings.blendNodes.Length != 0)
      {
        this.m_BlendTree = new BlendTree2dSimpleDirectional(monitor, graph, settings.blendNodes);
        this.m_RootPlayable = this.m_BlendTree.GetRootPlayable();
      }
      else
        this.m_RootPlayable = (Playable) AnimationMixerPlayable.Create(graph);
      if (!PlayableExtensions.IsValid<Playable>(this.m_RootPlayable))
        return;
      PlayableExtensions.SetSpeed<Playable>(this.m_RootPlayable, (double) this.defaultSpeed);
    }

    public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

    public void SetSpeed(float speed)
    {
      if (!PlayableExtensions.IsValid<Playable>(this.m_RootPlayable))
        return;
      PlayableExtensions.SetSpeed<Playable>(this.m_RootPlayable, (double) this.defaultSpeed * (double) speed);
    }

    public void Enter() => this.SetTime(0.0f);

    public void SetTime(float time)
    {
      if (!PlayableExtensions.IsValid<Playable>(this.m_RootPlayable))
        return;
      PlayableExtensions.SetTime<Playable>(this.m_RootPlayable, (double) time);
    }

    public void Shutdown()
    {
    }

    public bool Completed() => false;

    public void SetPlayableInput(int portId, Playable playable, int playablePort)
    {
      throw new NotImplementedException();
    }

    public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
    {
      playable = this.m_RootPlayable;
      playablePort = 0;
    }

    public void Pause()
    {
      if (!PlayableExtensions.IsValid<Playable>(this.m_RootPlayable))
        return;
      PlayableExtensions.SetSpeed<Playable>(this.m_RootPlayable, 0.0);
    }

    public void Resume()
    {
      if (!PlayableExtensions.IsValid<Playable>(this.m_RootPlayable))
        return;
      PlayableExtensions.SetSpeed<Playable>(this.m_RootPlayable, (double) this.defaultSpeed);
    }

    public void Update(float deltaTime)
    {
      if (this.m_BlendTree == null)
        return;
      Vector2 target = new Vector2(this.m_Monitor.HorizontalMovement, this.m_Monitor.ForwardMovement);
      if ((UnityEngine.Object) this.m_CharacterLocomotion != (UnityEngine.Object) null && this.m_CharacterLocomotion.LookSource != null)
      {
        Vector2 rawInputVector = this.m_CharacterLocomotion.RawInputVector;
        if ((double) rawInputVector.sqrMagnitude > 0.0099999997764825821)
        {
          Vector3 direction = (this.m_CharacterLocomotion.LookSource.Transform.rotation * new Vector3(rawInputVector.x, 0.0f, rawInputVector.y)) with
          {
            y = 0.0f
          };
          if ((double) direction.sqrMagnitude > 1.0 / 1000.0)
          {
            direction.Normalize();
            Vector3 vector3 = this.m_Monitor.transform.InverseTransformDirection(direction);
            float t = Mathf.Clamp01(Mathf.Abs(vector3.x) * this.m_TurnWeightMultiplier);
            target = Vector2.Lerp(Vector2.up, new Vector2(Mathf.Sign(vector3.x), 0.0f), t) * rawInputVector.magnitude;
          }
        }
      }
      this.currentPosition = Vector2.SmoothDamp(this.currentPosition, target, ref this.currentBlendVel, 0.1f);
      double num = (double) this.m_BlendTree.SetBlendPosition(this.currentPosition);
      this.m_BlendTree.footIk = true;
    }
  }
}
