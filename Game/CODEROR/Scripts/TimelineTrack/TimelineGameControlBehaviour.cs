// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.TimelineTrack.TimelineGameControlBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.GameCheat.Runtime;
using TPS.RunTime;
using UnityEngine.Playables;

#nullable disable
namespace CODEROR.Scripts.TimelineTrack;

public class TimelineGameControlBehaviour : PlayableBehaviour
{
  public bool CameraResume;
  public bool CharaPause;
  public bool CharaResume;
  public bool EnemyBTPause;
  public bool EnemyBTResume;
  public bool GlobalPause;
  public bool GlobalResume;
  public PlayableDirector PlayableDirector;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (this.GlobalPause)
      GameGlobalManager.Pause(PauseFlag.TimeLine);
    else if (this.GlobalResume)
    {
      GameGlobalManager.Resume(PauseFlag.TimeLine);
    }
    else
    {
      if (this.CameraResume)
      {
        CheatCommands.CommandSetQuest(false);
        CursorManager.SetCursor(false, CursorFlag.CutScene);
        TimelineManager.SetCinemachineBrainEnabled(false);
        CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.PlayCutScene);
      }
      if (this.CharaPause)
        GameGlobalManager.CharacterPause(PauseFlag.TimeLine);
      else if (this.CharaResume)
      {
        TimelineManager.TimelineResume();
        TimelineManager.SetTeamVisible(true);
        GameGlobalManager.Resume(PauseFlag.CutScene);
        TimelineManager.ReleaseCharacterBindingTrack(this.PlayableDirector);
        GameGlobalManager.CharacterResume(PauseFlag.TimeLine);
      }
      if (this.EnemyBTPause)
      {
        GameGlobalManager.EnemyBTPause(PauseFlag.TimeLine);
      }
      else
      {
        if (!this.EnemyBTResume)
          return;
        TimelineManager.TimelineResume();
        TimelineManager.SetTeamVisible(true);
        GameGlobalManager.Resume(PauseFlag.CutScene);
        TimelineManager.ReleaseCharacterBindingTrack(this.PlayableDirector);
        GameGlobalManager.EnemyBTResume(PauseFlag.TimeLine);
      }
    }
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    if (!this.EnemyBTPause)
      return;
    GameGlobalManager.EnemyBTForcePause(PauseFlag.TimeLine);
  }

  public override void OnGraphStop(Playable playable)
  {
    GameGlobalManager.Resume(PauseFlag.TimeLine);
    GameGlobalManager.EnemyBTResume(PauseFlag.TimeLine);
  }

  public override void OnPlayableDestroy(Playable playable)
  {
    GameGlobalManager.Resume(PauseFlag.TimeLine);
    GameGlobalManager.EnemyBTResume(PauseFlag.TimeLine);
  }
}
