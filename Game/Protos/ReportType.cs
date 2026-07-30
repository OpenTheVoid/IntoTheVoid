// Decompiled with JetBrains decompiler
// Type: Protos.ReportType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf.Reflection;

#nullable disable
namespace Protos;

public enum ReportType
{
  [OriginalName("InvalidReport")] InvalidReport,
  [OriginalName("MessageReport")] MessageReport,
  [OriginalName("BugFeedback")] BugFeedback,
  [OriginalName("FeedbackReport")] FeedbackReport,
  [OriginalName("NicknameReport")] NicknameReport,
  [OriginalName("RMTReport")] Rmtreport,
  [OriginalName("ADReport")] Adreport,
  [OriginalName("ScamReport")] ScamReport,
  [OriginalName("CheatReport")] CheatReport,
  [OriginalName("OtherReport")] OtherReport,
}
