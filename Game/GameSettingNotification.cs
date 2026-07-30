// Decompiled with JetBrains decompiler
// Type: GameSettingNotification
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.GameEvent;
using TPSLuaFramework.GameSettingAttribute;

#nullable disable
[Serializable]
public class GameSettingNotification
{
  [UISettingPage("ToggleNotification")]
  [UIManuallySave]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("允许组队邀请")]
  public TeamInvite TeamInviteNotification;
  [UISettingPage("ToggleNotification")]
  [UIManuallySave]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("允许入队邀请")]
  public TeamJoin TeamJoinNotification;
  [UISettingPage("ToggleNotification")]
  [UIManuallySave]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("允许好友请求")]
  public bool FriendRequestNotification;
}
