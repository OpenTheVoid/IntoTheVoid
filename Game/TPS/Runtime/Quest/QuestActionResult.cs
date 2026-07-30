// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestActionResult
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public struct QuestActionResult
{
  public ActionResult Result;
  public string ErrorMessage;

  public static QuestActionResult Successes()
  {
    return new QuestActionResult()
    {
      Result = ActionResult.Successes,
      ErrorMessage = (string) null
    };
  }

  public static QuestActionResult Failure(string msg)
  {
    return new QuestActionResult()
    {
      Result = ActionResult.Failure,
      ErrorMessage = msg
    };
  }
}
