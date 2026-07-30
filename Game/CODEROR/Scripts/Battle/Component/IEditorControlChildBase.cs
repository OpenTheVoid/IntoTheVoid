// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.IEditorControlChildBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public interface IEditorControlChildBase
{
  void Init(Transform parent, CharacterUnit characterUnit = null);

  void UnInit();

  void Invoke();

  bool UpdateActive();
}
