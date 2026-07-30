// Decompiled with JetBrains decompiler
// Type: Protos.GuildOperateType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf.Reflection;

#nullable disable
namespace Protos;

public enum GuildOperateType
{
  [OriginalName("InvalidOp")] InvalidOp,
  [OriginalName("JoinType")] JoinType,
  [OriginalName("JoinCheck")] JoinCheck,
  [OriginalName("ChangePosition")] ChangePosition,
  [OriginalName("SetIcon")] SetIcon,
  [OriginalName("EditContent")] EditContent,
  [OriginalName("EditNotice")] EditNotice,
  [OriginalName("Kick")] Kick,
  [OriginalName("Muted")] Muted,
  [OriginalName("Disband")] Disband,
  [OriginalName("CreateRoom")] CreateRoom,
  [OriginalName("EditRoom")] EditRoom,
  [OriginalName("Openstudy")] Openstudy,
  [OriginalName("EditScale")] EditScale,
}
