// Decompiled with JetBrains decompiler
// Type: TPS.Editor.VariableData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.Editor;

public class VariableData : SerializedScriptableObject
{
  [SerializeField]
  private int dataID;
  public Dictionary<int, object> ParamsDict = new Dictionary<int, object>();
  public Dictionary<int, SharedVarEditorInfo> ParamsInfoDict = new Dictionary<int, SharedVarEditorInfo>();

  public int DataID
  {
    get
    {
      return this.dataID == 0 ? int.Parse(((UnityEngine.Object) this).name.Split('_', StringSplitOptions.None)[1]) : this.dataID;
    }
    set => this.dataID = value;
  }
}
