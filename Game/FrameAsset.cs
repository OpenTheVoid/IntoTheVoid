// Decompiled with JetBrains decompiler
// Type: FrameAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class FrameAsset : SerializedScriptableObject
{
  public int id;
  public int[] SkillData;
  public SkillInputConfig[] PreloadInput;
  public Dictionary<int, int> commonEntityDic;
  public Dictionary<int, int> entityDic;
  public Dictionary<int, int> resDic;
  public Dictionary<int, int> alliedDic;
  public Dictionary<int, Dictionary<int, int>> SuitEntityDic;
  public Dictionary<int, Dictionary<int, int>> SuitResDic;
  public Dictionary<int, Dictionary<int, int>> SuitAlliedDic;
  public Dictionary<int, SuitStateUI> SuitStateUIDic;
  public int[] BuffData;
}
