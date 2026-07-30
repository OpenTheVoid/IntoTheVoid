// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.TeamJoin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSLuaFramework.GameSettingAttribute;

#nullable disable
namespace TPS.RunTime.GameEvent;

public enum TeamJoin
{
  [UILabelText("不允许任何主动进入")] Forbid,
  [UILabelText("只有好友可以主动进入")] FriendOnly,
  [UILabelText("允许所有人主动进入")] All,
}
