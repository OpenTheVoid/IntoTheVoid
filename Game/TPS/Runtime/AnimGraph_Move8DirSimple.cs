// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_Move8DirSimple
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class AnimGraph_Move8DirSimple : AnimGraphState
{
  public float allMoveSpeed;
  public BlendSpaceNode[] blendSpaceNodes;
  public BlendSpaceNode[] blendSpaceNodes2;
  public float animMovePlaySpeed = 1f;
  public RootCrctPosToggle[] RootCrctPosToggleArray;
  public float radio = 1f;
  public AnimGraph_Move8DirSimple.EnemyMove8DirTransition[] CombatTransitions;

  private void ResetRootCrctPos()
  {
    this.RootCrctPosToggleArray = new RootCrctPosToggle[8];
    this.RootCrctPosToggleArray[0] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(-1f, 0.0f),
      endRootCrctPos = new Vector2(-1f, 1f)
    };
    this.RootCrctPosToggleArray[1] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(-1f, 1f),
      endRootCrctPos = new Vector2(0.0f, 1f)
    };
    this.RootCrctPosToggleArray[2] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(0.0f, 1f),
      endRootCrctPos = new Vector2(1f, 1f)
    };
    this.RootCrctPosToggleArray[3] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(1f, 1f),
      endRootCrctPos = new Vector2(1f, 0.0f)
    };
    this.RootCrctPosToggleArray[4] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(1f, 0.0f),
      endRootCrctPos = new Vector2(1f, -1f)
    };
    this.RootCrctPosToggleArray[5] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(1f, -1f),
      endRootCrctPos = new Vector2(0.0f, -1f)
    };
    this.RootCrctPosToggleArray[6] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(0.0f, -1f),
      endRootCrctPos = new Vector2(-1f, -1f)
    };
    this.RootCrctPosToggleArray[7] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(-1f, -1f),
      endRootCrctPos = new Vector2(-1f, 0.0f)
    };
  }

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstace,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_Move8DirSimple.Instance(creatorInstace, monitor, playableGraph, this);
  }

  private void changeMoveAllData()
  {
    if (this.blendSpaceNodes != null)
    {
      for (int index = 0; index < 9; ++index)
      {
        if (this.blendSpaceNodes[index] != null)
          this.blendSpaceNodes[index].speed = this.allMoveSpeed;
      }
    }
    if (this.blendSpaceNodes2 == null)
      return;
    for (int index = 0; index < 9; ++index)
    {
      if (this.blendSpaceNodes2[index] != null)
        this.blendSpaceNodes2[index].speed = this.allMoveSpeed;
    }
  }

  public override string[] GetAnimClipPaths()
  {
    List<string> stringList = new List<string>();
    if (this.blendSpaceNodes != null)
    {
      foreach (BlendSpaceNode blendSpaceNode in this.blendSpaceNodes)
      {
        if (blendSpaceNode != null)
          stringList.Add(blendSpaceNode.clipName);
      }
    }
    if (this.blendSpaceNodes2 != null)
    {
      foreach (BlendSpaceNode blendSpaceNode in this.blendSpaceNodes2)
      {
        if (blendSpaceNode != null)
          stringList.Add(blendSpaceNode.clipName);
      }
    }
    return stringList.ToArray();
  }

  public enum EnemyMove8DirType
  {
    Move,
    Run,
    Nums,
  }

  public struct EnemyMove8DirTransition(
    AnimGraph_Move8DirSimple.EnemyMove8DirType source,
    AnimGraph_Move8DirSimple.EnemyMove8DirType destination,
    float duration)
  {
    public AnimGraph_Move8DirSimple.EnemyMove8DirType source = source;
    public AnimGraph_Move8DirSimple.EnemyMove8DirType destination = destination;
    public float duration = duration;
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


    protected readonly bool complexMove;
    private readonly float currentTimeScale;
    private readonly float default8DirTDuration = 0.2f;
    private readonly float defaultMoveSpeed;
    private readonly AnimatorMonitor m_Monitor;
    private readonly Dictionary<AnimGraph_Move8DirSimple.EnemyMove8DirType, Dictionary<AnimGraph_Move8DirSimple.EnemyMove8DirType, float>> m8DirTransDict;
    private readonly AnimGraph_Move8DirSimple.BlendTreeEntry[] mBlendTreeEntries;
    private readonly AnimationLayerMixerPlayable mCombatMixer;
    private readonly IAnimGraphInstance mCreator;
    private readonly AnimationMixerPlayable mMoveMixer;
    private readonly SimpleTransition<AnimationMixerPlayable> mStateTransition;
    private readonly float overThreshold = 15f;
    private readonly RootCrctPosToggle[] RootCrctPosToggleArray;
    private List<RootCrctPosToggle> activeRootCrctToggles;
    private float combatTransitions;
    private Vector2 currentBlendVel;
    private Vector2 currentPosition;
    private float currentSpeed;
    private AnimGraph_Move8DirSimple.EnemyMove8DirType currentState;
    private AnimGraph_Move8DirSimple.EnemyMove8DirType lastState;
    private float InterTransDur;
    private float invInterTransDur;
    private AnimGraph_Move8DirSimple mSettings;
    private SkillAnimationHandler mSkillAnimationHandler;
    private float radio;
    private int skillMixerPort;

    public Instance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_Move8DirSimple settings)
    {
      this.RootCrctPosToggleArray = settings.RootCrctPosToggleArray;
      if (this.RootCrctPosToggleArray != null)
      {
        this.activeRootCrctToggles = new List<RootCrctPosToggle>(this.RootCrctPosToggleArray.Length);
        foreach (RootCrctPosToggle rootCrctPosToggle in this.RootCrctPosToggleArray)
        {
          rootCrctPosToggle.Cal();
          if (rootCrctPosToggle.Enable)
            this.activeRootCrctToggles.Add(rootCrctPosToggle);
        }
      }
      this.mSettings = settings;
      this.mCreator = creatorInstance;
      this.m_Monitor = monitor;
      this.defaultMoveSpeed = this.currentSpeed = settings.animMovePlaySpeed;
      this.currentTimeScale = 1f;
      this.complexMove = false;
      this.radio = (double) settings.radio == 0.0 ? 1f : settings.radio;
      this.mCombatMixer = monitor.mCombatMixer;
      this.mMoveMixer = AnimationMixerPlayable.Create(graph, 0, true);
      int[] numArray = new int[2];
      this.mBlendTreeEntries = new AnimGraph_Move8DirSimple.BlendTreeEntry[2];
      if (settings.blendSpaceNodes != null)
      {
        this.mBlendTreeEntries[0].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.blendSpaceNodes);
        if (this.mBlendTreeEntries[0].controller != null)
          this.mBlendTreeEntries[0].controller.footIk = true;
        this.mBlendTreeEntries[0].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[0].controller.GetRootPlayable(), 0, 1f);
        numArray[0] = this.mBlendTreeEntries[0].port;
      }
      if (settings.blendSpaceNodes2 != null)
      {
        this.mBlendTreeEntries[1].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.blendSpaceNodes2);
        if (this.mBlendTreeEntries[1].controller != null)
          this.mBlendTreeEntries[1].controller.footIk = true;
        this.mBlendTreeEntries[1].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[1].controller.GetRootPlayable(), 0);
        numArray[1] = this.mBlendTreeEntries[1].port;
        this.complexMove = true;
      }
      this.mStateTransition = new SimpleTransition<AnimationMixerPlayable>(this.mMoveMixer, numArray);
      this.m8DirTransDict = new Dictionary<AnimGraph_Move8DirSimple.EnemyMove8DirType, Dictionary<AnimGraph_Move8DirSimple.EnemyMove8DirType, float>>();
      if (settings.CombatTransitions != null)
      {
        foreach (AnimGraph_Move8DirSimple.EnemyMove8DirTransition combatTransition in settings.CombatTransitions)
        {
          if (!this.m8DirTransDict.ContainsKey(combatTransition.source))
            this.m8DirTransDict.Add(combatTransition.source, new Dictionary<AnimGraph_Move8DirSimple.EnemyMove8DirType, float>());
          if (!this.m8DirTransDict[combatTransition.source].ContainsKey(combatTransition.destination))
            this.m8DirTransDict[combatTransition.source].Add(combatTransition.destination, combatTransition.duration);
        }
      }
      this.currentState = AnimGraph_Move8DirSimple.EnemyMove8DirType.Move;
      this.lastState = this.currentState;
      this.InitSkill(monitor);
    }

    public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

    public void SetSpeed(float speed)
    {
      this.currentSpeed = speed;
      PlayableExtensions.SetSpeed<AnimationMixerPlayable>(this.mMoveMixer, (double) this.currentTimeScale * (double) speed);
    }

    public bool Completed() => throw new NotImplementedException();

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

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void Update(float deltaTime)
    {
      if (Application.isPlaying && ((double) this.m_Monitor.TimeScale == 0.0 || (double) GameGlobalManager.GlobalTimeScale == 0.0))
        return;
      this.UpdateMovePosition();
      this.UpdateMoveWeight(deltaTime);
      this.UpdateSkill();
    }

    private float GetTransDuration(
      AnimGraph_Move8DirSimple.EnemyMove8DirType lastState,
      AnimGraph_Move8DirSimple.EnemyMove8DirType curState)
    {
      Dictionary<AnimGraph_Move8DirSimple.EnemyMove8DirType, float> dictionary;
      float num;
      return this.m8DirTransDict != null && this.m8DirTransDict.TryGetValue(lastState, out dictionary) && dictionary.TryGetValue(curState, out num) ? num : this.default8DirTDuration;
    }

    private void InitSkill(AnimatorMonitor monitor)
    {
      SkillVisualDefinition[] skillVisuals = this.GetSkillVisuals();
      if (skillVisuals == null)
        LogManager.LogError(monitor.gameObject.name + " 技能动画配置缺失");
      else
        this.mSkillAnimationHandler = new SkillAnimationHandler(monitor, this.mCombatMixer, skillVisuals);
    }

    private void UpdateMoveWeight(float deltaTime)
    {
      if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning))
        this.currentState = AnimGraph_Move8DirSimple.EnemyMove8DirType.Run;
      else if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoving))
        this.currentState = AnimGraph_Move8DirSimple.EnemyMove8DirType.Move;
      if (this.currentState != this.lastState)
      {
        this.InterTransDur = this.GetTransDuration(this.lastState, this.currentState);
        if (this.mBlendTreeEntries[(int) this.currentState].controller != null)
          this.mBlendTreeEntries[(int) this.currentState].controller.SetTime(0.0f);
        this.invInterTransDur = (double) this.InterTransDur > 0.0 ? 1f / this.InterTransDur : 0.0f;
      }
      this.mStateTransition.Update(this.mBlendTreeEntries[(int) this.currentState].port, (double) this.invInterTransDur > 0.0 ? this.invInterTransDur : 1f / deltaTime, deltaTime);
      this.lastState = this.currentState;
    }

    private void UpdateSkill() => this.mSkillAnimationHandler?.UpdateSkill();

    private void UpdateMovePosition()
    {
      Vector2 target = new Vector2(this.m_Monitor.HorizontalMovement, this.m_Monitor.ForwardMovement);
      float num1 = Mathf.Atan2(target.y, target.x) * 57.29578f;
      if ((double) num1 <= 0.0)
        num1 += 360f;
      if (this.activeRootCrctToggles != null)
      {
        for (int index = 0; index < this.activeRootCrctToggles.Count; ++index)
        {
          RootCrctPosToggle activeRootCrctToggle = this.activeRootCrctToggles[index];
          float endRtCrctAngle = activeRootCrctToggle.endRtCrctAngle;
          float midRtCrctAngle = activeRootCrctToggle.midRtCrctAngle;
          float startRtCrctAngle = activeRootCrctToggle.startRtCrctAngle;
          Vector2 endRootCrctPos = activeRootCrctToggle.endRootCrctPos;
          Vector2 stRootCrctPos = activeRootCrctToggle.stRootCrctPos;
          if ((double) num1 < (double) endRtCrctAngle && (double) num1 > (double) midRtCrctAngle)
            target = endRootCrctPos;
          else if ((double) num1 < (double) midRtCrctAngle && (double) num1 > (double) startRtCrctAngle)
            target = stRootCrctPos;
        }
      }
      double num2 = (double) Mathf.Clamp01((this.currentPosition - target).magnitude * 0.5f);
      this.currentPosition = Vector2.SmoothDamp(this.currentPosition, target, ref this.currentBlendVel, 0.2f);
      for (int index = 0; index < this.mBlendTreeEntries.Length; ++index)
      {
        BlendTree2dSimpleDirectional controller = this.mBlendTreeEntries[index].controller;
        if (controller != null)
        {
          double num3 = (double) controller.SetBlendPosition(this.currentPosition);
        }
      }
    }
  }

  private struct BlendTreeEntry
  {
    public BlendTree2dSimpleDirectional controller;
    public int port;
  }
}
