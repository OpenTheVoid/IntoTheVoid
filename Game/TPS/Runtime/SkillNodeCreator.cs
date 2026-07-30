// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillNodeCreator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine.Animations;

#nullable disable
namespace TPS.RunTime;

internal class SkillNodeCreator
{
  private readonly AnimationMixerPlayable _mixer;
  private readonly AnimatorMonitor _monitor;
  private readonly int _skillId;
  private readonly int _totalFrame;
  private readonly float _blendTimer;

  public SkillNodeCreator(
    AnimationMixerPlayable mixer,
    AnimatorMonitor monitor,
    int skillId,
    int totalFrame,
    float blendTimer)
  {
    this._mixer = mixer;
    this._monitor = monitor;
    this._skillId = skillId;
    this._totalFrame = totalFrame;
    this._blendTimer = blendTimer;
  }

  public (ISkillNode[] nodes, ISkillNode defaultNode) CreateNodes(
    SkillAnimationDefinition animDef,
    SkillAnimationDefinition.ClipSelectionMethod method)
  {
    (ISkillNode[], ISkillNode) nodes;
    switch (method)
    {
      case SkillAnimationDefinition.ClipSelectionMethod.RealTime8Dir:
      case SkillAnimationDefinition.ClipSelectionMethod.RawSwitchState:
        nodes = this.CreateBlendMixNodes(animDef);
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.MoveState:
        nodes = this.CreateMoveStateNodes(animDef);
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.FocusState:
        nodes = this.CreateFocusStateNodes(animDef);
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.SwitchState:
        nodes = this.CreateSwitchStateNode(animDef);
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.SkillSwitchState:
        nodes = this.CreateSkillSwitchNode(animDef);
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.FocusSwitchState:
        nodes = this.CreateFocusSwitchNode(animDef);
        break;
      default:
        nodes = this.CreateDefaultNodes(animDef);
        break;
    }
    return nodes;
  }

  private (ISkillNode[], ISkillNode) CreateBlendMixNodes(SkillAnimationDefinition animDef)
  {
    if (animDef.BlendData == null)
    {
      LogManager.LogError($"skillID:{this._skillId}  animDef.BlendData = null!");
      return default;
    }
    if (animDef.BlendData.Length == 0)
    {
      LogManager.LogError($"skillID:{this._skillId}  animDef.BlendData.Length = 0!");
      return default;
    }
    BlendMixNode blendMixNode = new BlendMixNode();
    blendMixNode.Init(this._mixer, animDef.BlendData, this._monitor, this._skillId, this._totalFrame);
    return (new ISkillNode[1]{ (ISkillNode) blendMixNode }, (ISkillNode) blendMixNode);
  }

  private (ISkillNode[], ISkillNode) CreateMoveStateNodes(SkillAnimationDefinition animDef)
  {
    if (animDef.MoveStateData == null)
    {
      LogManager.LogError($"skillID:{this._skillId}  animDef.MoveStateData = null!");
      return default;
    }
    if (animDef.MoveStateData.Length != 0)
      return this.CreateNodesFromData(animDef.MoveStateData);
    LogManager.LogError($"skillID:{this._skillId}  animDef.MoveStateData.Length = 0!");
    return default;
  }

  private (ISkillNode[], ISkillNode) CreateFocusStateNodes(SkillAnimationDefinition animDef)
  {
    if (animDef.FocusStateData == null)
    {
      LogManager.LogError($"skillID:{this._skillId}  animDef.FocusStateData = null!");
      return default;
    }
    if (animDef.FocusStateData.Length != 0)
      return this.CreateNodesFromData(animDef.FocusStateData);
    LogManager.LogError($"skillID:{this._skillId}  animDef.FocusStateData.Length = 0!");
    return default;
  }

  private (ISkillNode[], ISkillNode) CreateSwitchStateNode(SkillAnimationDefinition animDef)
  {
    if (animDef.SwitchAnimStateData == null)
    {
      LogManager.LogError($"skillID:{this._skillId}  animDef.SwitchAnimStateData = null!");
      return default;
    }
    if (animDef.SwitchAnimStateData.Length == 0)
    {
      LogManager.LogError($"skillID:{this._skillId}  animDef.SwitchAnimStateData.Length = 0!");
      return default;
    }
    MixSwitchStateNode mixSwitchStateNode = new MixSwitchStateNode();
    mixSwitchStateNode.Init(this._mixer, animDef.SwitchAnimStateData, this._skillId, this._monitor, this._totalFrame, this._blendTimer);
    return (new ISkillNode[1]
    {
      (ISkillNode) mixSwitchStateNode
    }, (ISkillNode) mixSwitchStateNode);
  }

  private (ISkillNode[], ISkillNode) CreateSkillSwitchNode(SkillAnimationDefinition animDef)
  {
    if (animDef.SkillSwitchAnimStateData == null)
    {
      LogManager.LogError($"skillID:{this._skillId}  animDef.SkillSwitchAnimStateData = null!");
      return default;
    }
    if (animDef.SkillSwitchAnimStateData.Length == 0)
    {
      LogManager.LogError($"skillID:{this._skillId}  animDef.SkillSwitchAnimStateData.Length = 0!");
      return default;
    }
    MixSwitchBySkillIDNode switchBySkillIdNode = new MixSwitchBySkillIDNode();
    switchBySkillIdNode.Init(this._mixer, animDef.SkillSwitchAnimStateData, this._skillId, this._monitor, this._totalFrame, this._blendTimer);
    return (new ISkillNode[1]
    {
      (ISkillNode) switchBySkillIdNode
    }, (ISkillNode) switchBySkillIdNode);
  }

  private (ISkillNode[], ISkillNode) CreateFocusSwitchNode(SkillAnimationDefinition animDef)
  {
    if (animDef.FocusSwitchAnimStateData == null)
    {
      LogManager.LogError($"skillID:{this._skillId}  animDef.FocusSwitchAnimStateData = null!");
      return default;
    }
    FocusSwitchBySkillIDNode switchBySkillIdNode = new FocusSwitchBySkillIDNode();
    switchBySkillIdNode.Init(this._mixer, animDef.FocusSwitchAnimStateData, this._skillId, this._monitor, this._totalFrame, this._blendTimer);
    return (new ISkillNode[1]
    {
      (ISkillNode) switchBySkillIdNode
    }, (ISkillNode) switchBySkillIdNode);
  }

  private (ISkillNode[], ISkillNode) CreateDefaultNodes(SkillAnimationDefinition animDef)
  {
    if (animDef.Data == null)
    {
      LogManager.LogError($"skillID:{this._skillId}  animDef.Data = null!");
      return default;
    }
    if (animDef.Data.Length != 0)
      return this.CreateNodesFromData(animDef.Data);
    LogManager.LogError($"skillID:{this._skillId}  animDef.Data.Length == 0");
    return default;
  }

  private (ISkillNode[], ISkillNode) CreateNodesFromData(AnimPlayableData[] data)
  {
    ISkillNode[] skillNodeArray = new ISkillNode[data.Length];
    for (int index = 0; index < data.Length; ++index)
    {
      SingleNode singleNode = new SingleNode();
      singleNode.Init(this._mixer, data[index], this._skillId, this._monitor, this._totalFrame);
      skillNodeArray[index] = (ISkillNode) singleNode;
    }
    return (skillNodeArray, skillNodeArray[0]);
  }
}
