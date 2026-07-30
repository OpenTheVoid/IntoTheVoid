// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IEntityObjectEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public interface IEntityObjectEventHandler : IReference
{
  void Setup(EntityObject entity, EntityTriggerType eventType);

  void Register();

  void Unregister();

  void Recycle();
}
