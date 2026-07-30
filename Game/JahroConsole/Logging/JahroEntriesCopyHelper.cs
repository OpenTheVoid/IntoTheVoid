// Decompiled with JetBrains decompiler
// Type: JahroConsole.Logging.JahroEntriesCopyHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace JahroConsole.Logging;

internal static class JahroEntriesCopyHelper
{
  public static void CopyToClipboard(string data) => GUIUtility.systemCopyBuffer = data;
}
