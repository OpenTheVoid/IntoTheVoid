// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Collections.Generic;
using TPS.Lua;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

[CreateAssetMenu]
public class UIObject3DConfig : SerializedScriptableObject
{
  [OdinSerialize]
  private bool simulateMobileSetting;
  [OdinSerialize]
  private Dictionary<Object3DSizeType, Vector2> sizeDict = new Dictionary<Object3DSizeType, Vector2>();
  [OdinSerialize]
  private Dictionary<Object3DSizeType, Vector2> phone_sizeDict = new Dictionary<Object3DSizeType, Vector2>();
  [OdinSerialize]
  private Dictionary<Object3DSizeType, int> preLoadDict = new Dictionary<Object3DSizeType, int>();

  public Dictionary<Object3DSizeType, Vector2> m_SizeDict => this.sizeDict;

  public void SetUI3DSize(Object3DSizeType sizeType, float weight, float height)
  {
    this.sizeDict = this.sizeDict ?? new Dictionary<Object3DSizeType, Vector2>();
    if (sizeType <= Object3DSizeType.Null || sizeType >= Object3DSizeType.Count)
      LogManager.LogError("UIObject3DConfig SizeType Wrong");
    else
      this.sizeDict[sizeType] = new Vector2(weight, height);
  }

  public Vector2 GetConfigSize(Object3DSizeType sizeType)
  {
    if (sizeType <= Object3DSizeType.Null || sizeType >= Object3DSizeType.Count)
      return new Vector2();
    Vector2 configSize1;
    if (!LuaCSharpBridgeUtil.LuaGetPlatformIsPC() && this.phone_sizeDict.TryGetValue(sizeType, out configSize1))
      return configSize1;
    Vector2 configSize2;
    this.sizeDict.TryGetValue(sizeType, out configSize2);
    return configSize2;
  }

  public int GetPreLoadNum(Object3DSizeType sizeType)
  {
    if (sizeType <= Object3DSizeType.Null || sizeType >= Object3DSizeType.Count)
    {
      LogManager.LogError("UIObject3DConfig SizeType Wrong");
      return 0;
    }
    int num;
    return this.preLoadDict.TryGetValue(sizeType, out num) ? num : 2;
  }

  public bool ExistSizeType(Object3DSizeType sizeType, out Vector2 vec)
  {
    return !LuaCSharpBridgeUtil.LuaGetPlatformIsPC() && this.phone_sizeDict.TryGetValue(sizeType, out vec) || this.sizeDict.TryGetValue(sizeType, out vec);
  }
}
