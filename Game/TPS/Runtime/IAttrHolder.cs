// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IAttrHolder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime;

public interface IAttrHolder
{
  void InitAttr();

  float GetAttrValue(AttributeType eType, AttributeStateType stateType = AttributeStateType.Final, bool ignoreBlock = false);

  void AddAttrValue(AttributeType eType, float value);
}
