// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.TestScripts.AutoSkillTestConf
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace CODEROR.Scripts.TestScripts;

public class AutoSkillTestConf
{
  public static List<int> IgnoreGeneral = new List<int>()
  {
    16100055,
    16100064,
    16100063,
    17800601,
    22100024
  };

  public static int continueId
  {
    get
    {
      List<int> ignoreGeneral = AutoSkillTestConf.IgnoreGeneral;
      return ignoreGeneral[ignoreGeneral.Count - 1];
    }
  }
}
