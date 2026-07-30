// Decompiled with JetBrains decompiler
// Type: LevelGroupProcessing
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class LevelGroupProcessing : MonoBehaviour
{
  public static Dictionary<string, Transform> _nodeMap;
  public static Renderer BuildingMaterial;
  private PrefabLightmapData _prefabLightmapData;

  private void Awake()
  {
    LevelGroupProcessing._nodeMap = new Dictionary<string, Transform>();
    LevelGroupProcessing.BuildingMaterial = this.transform.Find("Map/map_buildings/map_building").GetComponent<Renderer>();
    this._prefabLightmapData = this.transform.GetComponent<PrefabLightmapData>();
  }

  public void InitCtyNodeNum(int nodeNum)
  {
    for (int index = 1; index <= nodeNum; ++index)
    {
      Transform transform = this.transform.Find("Nodes/Node" + index.ToString());
      if ((Object) transform != (Object) null)
      {
        string name = transform.transform.name;
        if (LevelGroupProcessing._nodeMap.ContainsKey(name))
          LevelGroupProcessing._nodeMap[name] = transform;
        else
          LevelGroupProcessing._nodeMap.Add(transform.transform.name, transform);
      }
    }
  }

  public void ResetLightData() => this._prefabLightmapData?.ReActive();

  public Dictionary<string, Transform> GetMapLevelFollowTarget() => LevelGroupProcessing._nodeMap;

  public void SetBuildingEffectEnable(Vector3 worldPosition)
  {
    if ((Object) LevelGroupProcessing.BuildingMaterial == (Object) null)
      return;
    LevelGroupProcessing.BuildingMaterial.material.EnableKeyword("_SCAN_ON");
    LevelGroupProcessing.BuildingMaterial.material.SetVector("_Center", (Vector4) worldPosition);
  }
}
