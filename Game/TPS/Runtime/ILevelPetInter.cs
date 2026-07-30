// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ILevelPetInter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.Lua;
using TPS.RunTime.Level;

#nullable disable
namespace TPS.RunTime;

public interface ILevelPetInter
{
  LevelPetData levelPetData { get; }

  void SetLevelPet(PetItemData petItemData);

  void ReleaseLevelPet();
}
