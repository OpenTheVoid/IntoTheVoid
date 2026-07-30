// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IAnimGraphInstance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public interface IAnimGraphInstance
{
  void Shutdown();

  void SetPlayableInput(int portId, Playable playable, int playablePort);

  void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort);

  void Update(float deltaTime);

  void SetSpeed(float speed);

  void SetTime(float time);

  bool Completed();

  void Pause();

  void Resume();

  bool Check();
  // bool Check() => true;

  float GetClipTime();
  // float GetClipTime() => 0.0f;

  void Enter();
  // void Enter() => this.SetTime(0.0f);

  SkillVisualDefinition[] GetSkillVisuals();

  void OnChange();
  // void OnChange()
  // {
  // }

  void SetUseOld(bool active);
  // void SetUseOld(bool active)
  // {
  // }
}
