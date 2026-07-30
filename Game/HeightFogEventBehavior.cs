// Decompiled with JetBrains decompiler
// Type: HeightFogEventBehavior
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using AtmosphericHeightFog;
using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class HeightFogEventBehavior : PlayableBehaviour
{
  public HeightFogGlobal HeightFogGlobal;
  public bool IsActive;
  public bool IsDefault;
  public bool SetAdvanced;
  public bool ManualPositionAndScale;
  public int RenderPriority;
  public bool OriginalManualPositionAndScale;
  public int OriginalRenderPriority;

  public override void OnGraphStart(Playable playable)
  {
    if (!(bool) (Object) this.HeightFogGlobal || !this.SetAdvanced)
      return;
    this.OriginalRenderPriority = this.HeightFogGlobal.renderPriority;
    this.OriginalManualPositionAndScale = this.HeightFogGlobal.manualPositionAndScale;
  }

  public override void OnGraphStop(Playable playable)
  {
    if ((bool) (Object) this.HeightFogGlobal)
    {
      if (!this.IsDefault)
        ((Behaviour) this.HeightFogGlobal).enabled = false;
      this.HeightFogGlobal.renderPriority = this.OriginalRenderPriority;
      this.HeightFogGlobal.manualPositionAndScale = this.OriginalManualPositionAndScale;
    }
    this.OpenHeightFog();
  }

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (this.IsDefault)
    {
      if (this.IsActive)
        this.OpenHeightFog();
      else
        this.CloseHeightFog();
    }
    else if (this.IsActive)
      this.CloseHeightFog();
    else
      this.OpenHeightFog();
    if (!(bool) (Object) this.HeightFogGlobal)
      return;
    if (!this.IsDefault)
      ((Behaviour) this.HeightFogGlobal).enabled = this.IsActive;
    if (!this.SetAdvanced)
      return;
    this.HeightFogGlobal.manualPositionAndScale = this.ManualPositionAndScale;
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    int num1 = 0;
    int inputPort1 = -1;
    int inputPort2 = -1;
    bool flag = false;
    float t = 1f;
    for (int index = 0; index < PlayableExtensions.GetInputCount<Playable>(playable); ++index)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
      ScriptPlayable<HeightFogEventBehavior> input1 = (ScriptPlayable<HeightFogEventBehavior>) PlayableExtensions.GetInput<Playable>(playable, index);
      if (input1.GetBehaviour() != null && PlayableExtensions.GetPlayState<Playable>(playable) == PlayState.Playing && (double) inputWeight > 0.0)
      {
        inputPort1 = inputPort2;
        inputPort2 = index;
        t = inputWeight;
        if (++num1 == 2)
        {
          Playable input2 = PlayableExtensions.GetInput<Playable>(playable, inputPort1);
          flag = PlayableExtensions.GetTime<ScriptPlayable<HeightFogEventBehavior>>(input1) >= PlayableExtensions.GetTime<Playable>(input2);
          if (PlayableExtensions.GetTime<ScriptPlayable<HeightFogEventBehavior>>(input1) == PlayableExtensions.GetTime<Playable>(input2))
          {
            flag = PlayableExtensions.GetDuration<ScriptPlayable<HeightFogEventBehavior>>(input1) < PlayableExtensions.GetDuration<Playable>(input2);
            break;
          }
          break;
        }
      }
    }
    if (num1 == 1 && (double) t < 1.0 && PlayableExtensions.GetTime<Playable>(PlayableExtensions.GetInput<Playable>(playable, inputPort2)) > PlayableExtensions.GetDuration<Playable>(PlayableExtensions.GetInput<Playable>(playable, inputPort2)) / 2.0)
      flag = true;
    if (flag)
    {
      int num2 = inputPort2;
      int num3 = inputPort1;
      inputPort1 = num2;
      inputPort2 = num3;
      t = 1f - t;
    }
    if (inputPort1 < 0 && inputPort2 < 0)
      return;
    HeightFogGlobal heightFogGlobal = (HeightFogGlobal) null;
    int a = 0;
    ScriptPlayable<HeightFogEventBehavior> input;
    if (inputPort1 >= 0)
    {
      input = (ScriptPlayable<HeightFogEventBehavior>) PlayableExtensions.GetInput<Playable>(playable, inputPort1);
      HeightFogEventBehavior behaviour = input.GetBehaviour();
      a = behaviour.RenderPriority;
      heightFogGlobal = behaviour.HeightFogGlobal;
    }
    int b = 0;
    if (inputPort2 >= 0)
    {
      input = (ScriptPlayable<HeightFogEventBehavior>) PlayableExtensions.GetInput<Playable>(playable, inputPort2);
      HeightFogEventBehavior behaviour = input.GetBehaviour();
      b = behaviour.RenderPriority;
      if ((Object) heightFogGlobal == (Object) null)
        heightFogGlobal = behaviour.HeightFogGlobal;
    }
    if ((Object) heightFogGlobal == (Object) null)
      return;
    if ((double) t == 0.0)
    {
      heightFogGlobal.renderPriority = a;
    }
    else
    {
      float num4 = Mathf.Lerp((float) a, (float) b, t);
      heightFogGlobal.renderPriority = (int) num4;
    }
  }

  private void ResetHeightFog() => Singleton<MapManager>.GetInstance().activeRoom?.ResetLightMap();

  private void CloseHeightFog() => Singleton<MapManager>.GetInstance().activeRoom?.CloseRoomFog();

  private void OpenHeightFog() => Singleton<MapManager>.GetInstance().activeRoom?.OpenRoomFog();
}
