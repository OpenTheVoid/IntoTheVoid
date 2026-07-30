// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.AllVariableData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle;

[CreateAssetMenu(fileName = "AllVarData", menuName = "HuanMu/RORVariable/AllVarData")]
public class AllVariableData : SerializedScriptableObject
{
  public Dictionary<int, object> GlobalPamDic = new Dictionary<int, object>();
  public Dictionary<int, Dictionary<int, object>> DynamicPamDic = new Dictionary<int, Dictionary<int, object>>();
  public Dictionary<int, Dictionary<int, SharedVarEditorInfo>> SharedParamsEditorInfoDic = new Dictionary<int, Dictionary<int, SharedVarEditorInfo>>();

  public void SaveGloabalParams(int index, object value)
  {
    if (this.GlobalPamDic.ContainsKey(index))
      this.GlobalPamDic[index] = value;
    else
      this.GlobalPamDic.Add(index, value);
  }

  public object GetGlobalParams(int index) => this.GlobalPamDic[index];
}
