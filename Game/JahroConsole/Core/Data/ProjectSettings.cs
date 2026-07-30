// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.ProjectSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Data;

public class ProjectSettings : ScriptableObject
{
  public bool JahroEnabled;
  public bool ShowLaunchButton;
  public bool UseLaunchKeyboardShortcut;
  public bool UseLaunchTapArea;
  public List<string> ActiveAssemblies;

  public static ProjectSettings CreateDefault()
  {
    ProjectSettings instance = ScriptableObject.CreateInstance<ProjectSettings>();
    instance.JahroEnabled = APPCofing.instance.debug;
    instance.ShowLaunchButton = true;
    instance.UseLaunchKeyboardShortcut = true;
    instance.UseLaunchTapArea = true;
    instance.ActiveAssemblies = new List<string>();
    instance.ActiveAssemblies.Add("Assembly-CSharp");
    return instance;
  }
}
