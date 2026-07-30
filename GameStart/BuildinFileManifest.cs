// Decompiled with JetBrains decompiler
// Type: BuildinFileManifest
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class BuildinFileManifest : ScriptableObject
{
  public List<BuildinFileManifest.Element> BuildinFiles = new List<BuildinFileManifest.Element>();

  [Serializable]
  public class Element
  {
    public string PackageName;
    public string FileName;
    public string FileCRC32;
  }
}
