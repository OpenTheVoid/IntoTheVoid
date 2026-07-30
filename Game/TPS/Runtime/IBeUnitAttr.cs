// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IBeUnitAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public interface IBeUnitAttr : IReference
{
  void Initial(BeUnit beUnit);

  void BlockAttr(int attr, AttributeStateType type, int value);

  void RemoveBlockAttr(int attr, AttributeStateType type);

  float GetValue(int attr, AttributeStateType type = AttributeStateType.Final, bool ignoreBlock = false);

  float CalValue(int attr, AttributeStateType type = AttributeStateType.Final, bool ignoreBlock = false);

  float GetUnitRawValue(int attr);

  void BuffMultAddValue(int attr, float value, bool isRemoveBuff);

  void BuffMultMultValue(int attr, float value, bool isRemoveBuff);

  void MultAddValue(int attr, float value);

  void MultMultValue(int attr, float value);

  void AddValue(int attr, float value);

  void SetValue(int attr, float value);

  void SetBaseValue(int attr, float value);

  void BuffAddValue(int attr, float value, bool isRemoveBuff);

  void BuffMultValue(int attr, float value, bool isRemoveBuff);

  void RestoreDefaultValue(int attr);

  IBeUnitAttr Copy();

  void AddEvent(AttrDelegate func);
  // void AddEvent(AttrDelegate func)
  // {
  // }

  void RemoveEvent(AttrDelegate func);
  // void RemoveEvent(AttrDelegate func)
  // {
  // }
}
