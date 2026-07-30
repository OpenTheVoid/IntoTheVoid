// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.GridDecorateManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Decorate;

public class GridDecorateManager : MonoBehaviour
{
  [SerializeField]
  private Camera decorateCamera;
  [SerializeField]
  private SpriteRenderer showGreenGrid;
  [SerializeField]
  private SpriteRenderer showRedGrid;
  [SerializeField]
  private MeshRenderer decorateOutLine;
  [SerializeField]
  private MeshRenderer decorateGhost;
  [SerializeField]
  private GameObject decorateGrid;

  public static GridDecorateManager Instance { get; private set; }

  public Camera DecorateCamera => this.decorateCamera;

  public SpriteRenderer ShowGreenGrid => this.showGreenGrid;

  public SpriteRenderer ShowRedGrid => this.showRedGrid;

  public Material DecorateOutLine => this.decorateOutLine.sharedMaterial;

  public Material DecorateGhost => this.decorateGhost.sharedMaterial;

  public GameObject DecorateGrid => this.decorateGrid;

  private void Awake()
  {
    if ((Object) GridDecorateManager.Instance != (Object) null && (Object) GridDecorateManager.Instance != (Object) this)
    {
      Object.Destroy((Object) this);
    }
    else
    {
      GridDecorateManager.Instance = this;
      Singleton<DecorateManager>.instance.InitGridSquareBuild(this.transform);
    }
  }
}
