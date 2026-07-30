// Decompiled with JetBrains decompiler
// Type: TimelineUIControlBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.GameCheat.Runtime;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine.Playables;

#nullable disable
public class TimelineUIControlBehaviour : PlayableBehaviour
{
  public bool closeUI;
  public bool openUI;
  public bool closeCF2UI;
  public bool openCF2UI;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (this.closeUI)
    {
      CameraBlockManager.AddState(CameraBlockManager.CameraFlag.PlayCutScene);
      GameEntry.Lua.SetLayerParentActive(LayerType.Fixed, false);
      GameEntry.Lua.SetLayerParentActive(LayerType.Normal, false);
      GameEntry.Lua.SetLayerParentActive(LayerType.TopBar, false);
      SkillActiveFlagEx.AddFlag(SkillActiveFlag.TimeLine);
    }
    if (this.openUI)
    {
      CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.PlayCutScene);
      GameEntry.Lua.SetLayerParentActive(LayerType.Fixed, true);
      GameEntry.Lua.SetLayerParentActive(LayerType.Normal, true);
      GameEntry.Lua.SetLayerParentActive(LayerType.TopBar, true);
      SkillActiveFlagEx.RemoveFlag(SkillActiveFlag.TimeLine);
    }
    if (this.closeCF2UI)
    {
      Singleton<SkillUIManager>.instance.SetSkillScreenActive(false);
      Singleton<SkillUIManager>.instance.SetPlayerCanvasActive(false);
    }
    if (!this.openCF2UI)
      return;
    Singleton<SkillUIManager>.instance.SetSkillScreenActive(true);
    Singleton<SkillUIManager>.instance.SetPlayerCanvasActive(true);
  }

  public override void OnGraphStop(Playable playable)
  {
    PlayableGraph graph = PlayableExtensions.GetGraph<Playable>(playable);
    if (graph.IsValid())
    {
      Playable rootPlayable = graph.GetRootPlayable(0);
      if (PlayableExtensions.IsValid<Playable>(rootPlayable))
        PlayableExtensions.SetSpeed<Playable>(rootPlayable, 1.0);
    }
    CheatCommands.CommandSetQuest(false);
    CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.PlayCutScene);
    GameEntry.Lua.SetLayerParentActive(LayerType.Fixed, true);
    GameEntry.Lua.SetLayerParentActive(LayerType.Normal, true);
    GameEntry.Lua.SetLayerParentActive(LayerType.TopBar, true);
    SkillActiveFlagEx.RemoveFlag(SkillActiveFlag.TimeLine);
  }
}
