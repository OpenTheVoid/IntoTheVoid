// Decompiled with JetBrains decompiler
// Type: Protos.StatActionType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf.Reflection;

#nullable disable
namespace Protos;

public enum StatActionType
{
  [OriginalName("ActionTypeInvalid")] ActionTypeInvalid,
  [OriginalName("ActionTypeNormal")] ActionTypeNormal,
  [OriginalName("ActionTypeBP")] ActionTypeBp,
  [OriginalName("ActionTypeBPWeekly")] ActionTypeBpweekly,
  [OriginalName("ActionTypeReputation")] ActionTypeReputation,
  [OriginalName("ActionTypeEventMission")] ActionTypeEventMission,
  [OriginalName("ActionTypeBounty")] ActionTypeBounty,
}
