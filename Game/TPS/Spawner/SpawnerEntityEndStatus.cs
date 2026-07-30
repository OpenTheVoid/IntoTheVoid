// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnerEntityEndStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;

#nullable disable
namespace TPS.Spawner;

[EnumLabel("当前波次生成结束后的状态")]
public enum SpawnerEntityEndStatus
{
  [EnumLabel("准备开始新波次生成---》SpawnRoutineAsync 设置为此状态")] ReadlyStartNewWave,
  [EnumLabel("准备开始下拨生成---》当前波次生成完毕，设置为此状态")] ReadyNextWave,
  [EnumLabel("等待下波生成条件达成---》当前波次生成完毕，不会立即开始下波生成，要等待条件达成")] WaitNextWaveCond,
  [EnumLabel("结束当前spawner---》当前波次在生成过程中发生错误，设置为此状态，停止spawner生成")] End,
}
