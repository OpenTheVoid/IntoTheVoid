// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.CharacterInFightingUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Level;

public class CharacterInFightingUtils : IGetBuffTargetUtils
{
  public bool GetBuffTargets(ref List<IBuffTarget> list)
  {
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null)
      return false;
    if (list == null)
      list = new List<IBuffTarget>();
    list.Add((IBuffTarget) character);
    return true;
  }
}
