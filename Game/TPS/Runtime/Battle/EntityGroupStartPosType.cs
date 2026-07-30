// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EntityGroupStartPosType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;

#nullable disable
namespace TPS.RunTime.Battle;

public enum EntityGroupStartPosType : byte
{
  [EnumLabel("当前实体位置")] SelfEntity,
  [EnumLabel("创造者位置")] Creator,
  [EnumLabel("动态位置")] Dynamic,
  [EnumLabel("当前创造者地面位置")] CreatorOnGround,
  [EnumLabel("当前主角")] Player,
  [EnumLabel("指定Area位置")] TargetArea,
}
