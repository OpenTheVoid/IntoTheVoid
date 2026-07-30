// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.TestScripts.AutoSkillMono
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.TestScripts;

public class AutoSkillMono : MonoSingleton<AutoSkillMono>
{
  private int id;
  private string type;

  public void SetId(string type, int id)
  {
    this.id = id;
    this.type = type;
  }

  protected void OnGUI()
  {
    if (!GUILayout.Button($"{this.type}: {this.id.ToString()}", Array.Empty<GUILayoutOption>()))
      return;
    string path = Application.dataPath + "/CODEROR/Scripts/TestScripts/AutoSkillTest.cs";
    List<string> list = ((IEnumerable<string>) File.ReadAllLines(path)).ToList<string>();
    int index = list.FindIndex((Predicate<string>) (x => x.StartsWith("//###MARK")));
    list.Insert(index + 1, $"{this.id},");
    File.WriteAllLines(path, (IEnumerable<string>) list);
  }
}
