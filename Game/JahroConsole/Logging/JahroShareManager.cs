// Decompiled with JetBrains decompiler
// Type: JahroConsole.Logging.JahroShareManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
namespace JahroConsole.Logging;

internal static class JahroShareManager
{
  private static string[] tags = new string[31 /*0x1F*/]
  {
    "align",
    "alpha",
    "color",
    "b",
    "i",
    "cspace",
    "font",
    "indent",
    "line-height",
    "line-indent",
    "link",
    "lowercase",
    "uppercase",
    "smallcaps",
    "margin",
    "mark",
    "mspace",
    "noparse",
    "nobr",
    "page",
    "pos",
    "size",
    "space",
    "sprite",
    "s",
    "u",
    "style",
    "sub",
    "sup",
    "voffset",
    "width"
  };

  public static void Share(string data)
  {
    string s = JahroShareManager.RemoveTags(data);
    Application.OpenURL($"mailto:?subject={UnityWebRequest.EscapeURL($"{MessagesResource.MailSubjectForSharing} \" {DateTime.Now.ToString()}\"!").Replace("+", "%20")}&body={UnityWebRequest.EscapeURL(s).Replace("+", "%20")}");
  }

  private static string RemoveTags(string source)
  {
    string input1 = source;
    foreach (string tag in JahroShareManager.tags)
    {
      string input2 = new Regex($"<{tag}[^>]*>*", RegexOptions.IgnoreCase).Replace(input1, "");
      input1 = new Regex($"</{tag}>*", RegexOptions.IgnoreCase).Replace(input2, "");
    }
    return input1;
  }
}
