// Decompiled with JetBrains decompiler
// Type: CameraPostLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

#nullable disable
public class CameraPostLoad : MonoBehaviour
{
  private Camera _camera;
  public static Dictionary<string, int> renderDic = new Dictionary<string, int>()
  {
    {
      "World1_1",
      4
    },
    {
      "World1_7",
      2
    },
    {
      "World1_6",
      5
    },
    {
      "Scene_Misty",
      0
    },
    {
      "Scene_Vortex",
      3
    }
  };

  private void Awake()
  {
    this._camera = this.GetComponent<Camera>();
    if (!((Object) this._camera != (Object) null))
      return;
    UniversalAdditionalCameraData component = this._camera.transform.GetComponent<UniversalAdditionalCameraData>();
    string name = SceneManager.GetActiveScene().name;
    int index;
    if (!CameraPostLoad.renderDic.TryGetValue(name, out index))
      return;
    component.SetRenderer(index);
  }
}
