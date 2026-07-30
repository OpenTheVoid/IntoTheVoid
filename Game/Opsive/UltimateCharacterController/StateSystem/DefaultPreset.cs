// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.StateSystem.DefaultPreset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.StateSystem;

public class DefaultPreset : Preset
{
  private Dictionary<MethodInfo, int> m_DelegateIndexMap;

  public static DefaultPreset CreateDefaultPreset()
  {
    DefaultPreset instance = ScriptableObject.CreateInstance<DefaultPreset>();
    instance.hideFlags = HideFlags.HideAndDontSave;
    return instance;
  }

  public override void Initialize(object obj, MemberVisibility visibility)
  {
    base.Initialize(obj, visibility);
    this.m_DelegateIndexMap = new Dictionary<MethodInfo, int>();
    for (int index = 0; index < this.m_Delegates.Length; ++index)
      this.m_DelegateIndexMap.Add(this.m_Delegates[index].SetMethod, index);
  }

  public override void ApplyValues(Preset.BaseDelegate[] delegates)
  {
    for (int index = 0; index < delegates.Length; ++index)
      this.m_Delegates[this.m_DelegateIndexMap[delegates[index].SetMethod]].ApplyValue();
  }
}
