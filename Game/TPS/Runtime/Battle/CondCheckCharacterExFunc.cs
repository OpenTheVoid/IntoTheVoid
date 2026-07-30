// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondCheckCharacterExFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public static class CondCheckCharacterExFunc
{
  public static void SafeSetReferenceID(
    this CondOnCharacterLoginBattleChecker.ICondCheckCharacter[] CondFunc,
    int uid)
  {
    if (CondFunc == null)
      return;
    foreach (CondOnCharacterLoginBattleChecker.ICondCheckCharacter condCheckCharacter in CondFunc)
      condCheckCharacter?.SafeSetReferenceID(uid);
  }

  public static CondOnCharacterLoginBattleChecker.ICondCheckCharacter[] Copy(
    this CondOnCharacterLoginBattleChecker.ICondCheckCharacter[] CondFunc)
  {
    if (CondFunc == null)
      return (CondOnCharacterLoginBattleChecker.ICondCheckCharacter[]) null;
    CondOnCharacterLoginBattleChecker.ICondCheckCharacter[] condCheckCharacterArray = new CondOnCharacterLoginBattleChecker.ICondCheckCharacter[CondFunc.Length];
    for (int index = 0; index < CondFunc.Length; ++index)
      condCheckCharacterArray[index] = CondFunc[index]?.Copy();
    return condCheckCharacterArray;
  }

  public static void Release(
    this CondOnCharacterLoginBattleChecker.ICondCheckCharacter[] CondFunc)
  {
    if (CondFunc == null)
      return;
    foreach (CondOnCharacterLoginBattleChecker.ICondCheckCharacter reference in CondFunc)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}
