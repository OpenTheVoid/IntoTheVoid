// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_StackRoot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

[CreateAssetMenu(fileName = "Stack", menuName = "HuanMu/Animation/AnimGraph/Stack")]
public class AnimGraph_StackRoot : AnimGraphAsset
{
  public Dictionary<int, List<AnimGraphState>> FrameRootNodes;
  public SkillVisualDefinition[] SkillVisuals;
  public Dictionary<int, string[]> BasicClipDicPaths;
  public string[] BasicClipPaths;
  public string[] CityClipPaths;
  public Dictionary<int, string[]> SkillClipPaths;
  public List<AnimGraphState> rootNodes = new List<AnimGraphState>();
  private static string[] NetworkedCityRes = new string[2]
  {
    "PDA",
    "Jump"
  };

  public void Test(string clipName)
  {
    foreach (SkillVisualDefinition skillVisual in this.SkillVisuals)
    {
      if (skillVisual.AnimDefSet != null)
      {
        foreach (SkillAnimationDefinition animDef in skillVisual.AnimDefSet)
        {
          if (animDef.HasClip(clipName))
            Debug.LogError((object) $"name: {((UnityEngine.Object) skillVisual).name} id:{skillVisual.SkillId} 包含{clipName}");
        }
        if (skillVisual.ChildSkillVisualDefinitions != null)
        {
          foreach (KeyValuePair<int, SkillVisualDefinition> visualDefinition in skillVisual.ChildSkillVisualDefinitions)
          {
            foreach (SkillAnimationDefinition animDef in visualDefinition.Value.AnimDefSet)
            {
              if (animDef.HasClip(clipName))
                Debug.LogError((object) $"name: {((UnityEngine.Object) skillVisual).name} id:{skillVisual.SkillId} 包含{clipName}");
            }
          }
        }
      }
    }
  }

  public AnimGraph_StackRoot Clone(bool isNetWorkEntity, bool isDefaultFrame)
  {
    bool inCity = LevelManager.InCity;
    AnimGraph_StackRoot clone = (AnimGraph_StackRoot) (this).MemberwiseClone();
    if (clone.rootNodes != null)
    {
      clone.rootNodes = new List<AnimGraphState>(isDefaultFrame ? this.rootNodes.Count : 0);
      if (isDefaultFrame)
        this.rootNodes.ForEach((Action<AnimGraphState>) (i => clone.rootNodes.Add(i.CreateDeepCopy<AnimGraphState>())));
    }
    if (this.FrameRootNodes != null)
    {
      clone.FrameRootNodes = new Dictionary<int, List<AnimGraphState>>(!isDefaultFrame ? this.FrameRootNodes.Count : 0);
      if (!isDefaultFrame)
      {
        foreach (KeyValuePair<int, List<AnimGraphState>> frameRootNode in this.FrameRootNodes)
        {
          List<AnimGraphState> cloneList = new List<AnimGraphState>(frameRootNode.Value.Count);
          frameRootNode.Value.ForEach((Action<AnimGraphState>) (i => cloneList.Add(i.CreateDeepCopy<AnimGraphState>())));
          clone.FrameRootNodes.Add(frameRootNode.Key, cloneList);
        }
      }
    }
    if (this.BasicClipDicPaths != null)
    {
      clone.BasicClipDicPaths = new Dictionary<int, string[]>(!inCity ? this.BasicClipDicPaths.Count : 0);
      if (!inCity)
      {
        foreach (KeyValuePair<int, string[]> basicClipDicPath in this.BasicClipDicPaths)
        {
          string[] strArray = (string[]) basicClipDicPath.Value.Clone();
          clone.BasicClipDicPaths.Add(basicClipDicPath.Key, strArray);
        }
      }
    }
    if (this.SkillClipPaths != null)
    {
      clone.SkillClipPaths = new Dictionary<int, string[]>(!inCity ? this.SkillClipPaths.Count : 0);
      foreach (KeyValuePair<int, string[]> skillClipPath in this.SkillClipPaths)
      {
        string[] strArray = (string[]) skillClipPath.Value.Clone();
        clone.SkillClipPaths.Add(skillClipPath.Key, strArray);
      }
    }
    if (this.SkillVisuals != null)
    {
      clone.SkillVisuals = new SkillVisualDefinition[this.SkillVisuals.Length];
      int index = 0;
      for (int length = this.SkillVisuals.Length; index < length; ++index)
        clone.SkillVisuals[index] = this.SkillVisuals[index].CreateDeepCopy<SkillVisualDefinition>();
    }
    if (this.CityClipPaths != null)
    {
      if (!isNetWorkEntity)
      {
        clone.CityClipPaths = inCity ? (string[]) this.CityClipPaths.Clone() : new string[0];
      }
      else
      {
        List<string> stringList = new List<string>(this.CityClipPaths.Length);
        int index = 0;
        for (int length = this.CityClipPaths.Length; index < length; ++index)
        {
          if (!this.CheckHasCityRes(this.CityClipPaths[index]))
            stringList.Add(this.CityClipPaths[index]);
        }
        clone.CityClipPaths = stringList.ToArray();
      }
    }
    return clone;
  }

  private bool CheckHasCityRes(string resName)
  {
    int index = 0;
    for (int length = AnimGraph_StackRoot.NetworkedCityRes.Length; index < length; ++index)
    {
      if (resName.Contains(AnimGraph_StackRoot.NetworkedCityRes[index]))
        return true;
    }
    return false;
  }

  public void SaveSkillClipPaths(Dictionary<int, string[]> skillClipPath)
  {
    if (skillClipPath == null)
      return;
    if (this.SkillClipPaths == null)
      this.SkillClipPaths = new Dictionary<int, string[]>();
    foreach (KeyValuePair<int, string[]> keyValuePair in skillClipPath)
      this.SkillClipPaths[keyValuePair.Key] = keyValuePair.Value;
  }

  public void SaveSkillClipPaths(int skillID, string[] clipPaths)
  {
    this.SkillClipPaths[skillID] = clipPaths;
  }

  public void SaveBaseClipPaths(Dictionary<int, string[]> baseClipPath)
  {
    if (baseClipPath == null)
      return;
    if (this.BasicClipDicPaths == null)
      this.BasicClipDicPaths = new Dictionary<int, string[]>();
    foreach (KeyValuePair<int, string[]> keyValuePair in baseClipPath)
      this.BasicClipDicPaths[keyValuePair.Key] = keyValuePair.Value;
  }

  public void SaveCityAnimPaths(string[] clipPaths) => this.CityClipPaths = clipPaths;

  public string[] GetAnimPaths(
    CondCheckSkillIDDelegate cond = null,
    CondCheckFrameIDDelegate cond2 = null,
    AnimatorMonitor.State state = AnimatorMonitor.State.Combat)
  {
    if (state != AnimatorMonitor.State.Combat)
    {
      if (state != AnimatorMonitor.State.City)
        throw new ArgumentOutOfRangeException(nameof (state), (object) state, (string) null);
      HashSet<string> source = new HashSet<string>();
      if (this.CityClipPaths != null && this.CityClipPaths.Length != 0)
      {
        foreach (string cityClipPath in this.CityClipPaths)
          source.Add(cityClipPath);
      }
      if (this.SkillClipPaths != null)
      {
        foreach (KeyValuePair<int, string[]> skillClipPath in this.SkillClipPaths)
        {
          if (!Application.isPlaying || cond == null || cond(skillClipPath.Key))
          {
            foreach (string str in skillClipPath.Value)
              source.Add(str);
          }
        }
      }
      return source.ToArray<string>();
    }
    if (this.BasicClipDicPaths == null || this.BasicClipDicPaths.Keys.Count == 0)
      return new string[0];
    HashSet<string> source1 = new HashSet<string>();
    foreach (KeyValuePair<int, string[]> basicClipDicPath in this.BasicClipDicPaths)
    {
      if (cond2 == null || cond2(basicClipDicPath.Key))
      {
        foreach (string str in basicClipDicPath.Value)
          source1.Add(str);
      }
    }
    if (this.SkillClipPaths != null)
    {
      foreach (KeyValuePair<int, string[]> skillClipPath in this.SkillClipPaths)
      {
        if (!Application.isPlaying || cond == null || cond(skillClipPath.Key))
        {
          foreach (string str in skillClipPath.Value)
            source1.Add(str);
        }
      }
    }
    return source1.ToArray<string>();
  }

  public string[] GetSkillAnimPath(int skillID)
  {
    string[] strArray;
    return this.SkillClipPaths.TryGetValue(skillID, out strArray) ? strArray : (string[]) null;
  }

  public void CheckActorAnimationName()
  {
  }

  public bool NeedAnimator()
  {
    return this.rootNodes != null && (!LinqExtensions.IsNullOrEmpty<string>((IList<string>) this.BasicClipPaths) || !LinqExtensions.IsNullOrEmpty<string>((IList<string>) this.CityClipPaths) || this.SkillClipPaths != null && this.SkillClipPaths.Count >= 1 || this.BasicClipDicPaths != null && this.BasicClipDicPaths.Count >= 1);
  }

  public override IAnimGraphInstance CreateInstance(
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_StackRoot.GraphInstance(monitor, playableGraph, this);
  }

  public override void LoadSheet() => throw new NotImplementedException();

  private class GraphInstance : IAnimGraphInstance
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


    private readonly Playable m_RootPlayable;
    private readonly List<IAnimGraphInstance> m_subGraphs = new List<IAnimGraphInstance>();
    private readonly AnimGraph_StackRoot mSettings;
    private bool paused;

    public GraphInstance(
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_StackRoot graphAsset)
    {
      this.mSettings = graphAsset;
      if (!monitor.IsDefaultFrameID)
      {
        List<AnimGraphState> animGraphStateList;
        if (graphAsset.FrameRootNodes == null || !graphAsset.FrameRootNodes.TryGetValue(monitor.FrameID, out animGraphStateList))
          return;
        foreach (AnimGraphState animGraphState in animGraphStateList)
        {
          IAnimGraphInstance instance = animGraphState.CreateInstance((IAnimGraphInstance) this, monitor, graph);
          if (instance != null)
          {
            instance.SetPlayableInput(0, this.m_RootPlayable, 0);
            int playablePort = 0;
            instance.GetPlayableOutput(0, ref this.m_RootPlayable, ref playablePort);
            this.m_subGraphs.Add(instance);
          }
        }
      }
      else
      {
        foreach (AnimGraphState rootNode in graphAsset.rootNodes)
        {
          IAnimGraphInstance instance = rootNode.CreateInstance((IAnimGraphInstance) this, monitor, graph);
          if (instance != null)
          {
            instance.SetPlayableInput(0, this.m_RootPlayable, 0);
            int playablePort = 0;
            instance.GetPlayableOutput(0, ref this.m_RootPlayable, ref playablePort);
            this.m_subGraphs.Add(instance);
          }
        }
      }
    }

    public void Pause()
    {
      this.paused = true;
      if (!PlayableExtensions.IsValid<Playable>(this.m_RootPlayable))
        return;
      PlayableExtensions.Pause<Playable>(this.m_RootPlayable);
    }

    public void Resume()
    {
      this.paused = false;
      if (!PlayableExtensions.IsValid<Playable>(this.m_RootPlayable))
        return;
      PlayableExtensions.Play<Playable>(this.m_RootPlayable);
    }

    public SkillVisualDefinition[] GetSkillVisuals() => this.mSettings.SkillVisuals;

    public void Shutdown()
    {
      for (int index = 0; index < this.m_subGraphs.Count; ++index)
        this.m_subGraphs[index].Shutdown();
    }

    public void SetSpeed(float speed) => throw new NotImplementedException();

    public bool Completed() => throw new NotImplementedException();

    public void SetPlayableInput(int index, Playable playable, int playablePort)
    {
    }

    public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
    {
      playable = this.m_RootPlayable;
      playablePort = 0;
    }

    public void SetTime(float time)
    {
      PlayableExtensions.SetTime<Playable>(this.m_RootPlayable, 0.0);
    }

    public void Update(float deltaTime)
    {
      if (this.paused)
        return;
      for (int index = 0; index < this.m_subGraphs.Count; ++index)
        this.m_subGraphs[index].Update(deltaTime);
    }
  }
}
