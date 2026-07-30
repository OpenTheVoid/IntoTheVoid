// Decompiled with JetBrains decompiler
// Type: DrawSystem.DrawSystemMesh
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace DrawSystem;

public class DrawSystemMesh : DrawSystemBase
{
  public GameObject obj;
  private DrawType _drawType;

  public DrawSystemMesh(GameObject obj)
  {
    this.obj = obj;
    this.drawType = DrawType.Solid;
    this.color = Color.white;
  }

  public DrawType drawType
  {
    get => this._drawType;
    set => this.SetDrawType(value);
  }

  protected override void SetColor(Color color)
  {
    this._color = color;
    MeshRenderer component = this.obj.GetComponent<MeshRenderer>();
    foreach (string name in Singleton<DrawSystemPool>.GetInstance().colorNameDic[this.drawType])
      component.sharedMaterial.SetColor(name, color);
  }

  private void SetDrawType(DrawType drawType)
  {
    this._drawType = drawType;
    Material material = this.obj.GetComponent<MeshRenderer>().material;
    material.CopyPropertiesFromMaterial(Singleton<DrawSystemPool>.GetInstance().materialDic[drawType]);
    material.shader = Singleton<DrawSystemPool>.GetInstance().materialDic[drawType].shader;
  }
}
