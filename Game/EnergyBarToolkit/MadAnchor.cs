// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadAnchor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
public class MadAnchor : MadNode
{
  public MadAnchor.Mode mode;
  public MadAnchor.Position position;
  public GameObject anchorObject;
  public Camera anchorCamera;
  private MadRootNode _root;
  private MadPanel _panel;

  private MadRootNode root
  {
    get
    {
      if ((Object) this._root == (Object) null)
        this._root = MadTransform.FindParent<MadRootNode>(this.transform);
      return this._root;
    }
  }

  private MadPanel panel
  {
    get
    {
      if ((Object) this._panel == (Object) null)
      {
        this._panel = MadTransform.FindParent<MadPanel>(this.transform);
        if ((Object) this._panel == (Object) null)
          Debug.LogError((object) "Anchor can be set only under the panel", (Object) this);
      }
      return this._panel;
    }
  }

  private void Start()
  {
  }

  public void Update()
  {
    switch (this.mode)
    {
      case MadAnchor.Mode.ScreenAnchor:
        this.UpdateScreenAnchor();
        break;
      case MadAnchor.Mode.ObjectAnchor:
        this.UpdateObjectAnchor();
        break;
      default:
        MadDebug.Assert(false, "Unknown mode: " + this.mode.ToString());
        break;
    }
  }

  private void UpdateScreenAnchor()
  {
    MadTransform.SetPosition(this.transform, this.FromPosition(this.position));
  }

  private Vector3 FromPosition(MadAnchor.Position position)
  {
    float x = 0.0f;
    float y = 0.0f;
    switch (position)
    {
      case MadAnchor.Position.Left:
        x = 0.0f;
        y = 0.5f;
        break;
      case MadAnchor.Position.Top:
        y = 1f;
        x = 0.5f;
        break;
      case MadAnchor.Position.Right:
        x = 1f;
        y = 0.5f;
        break;
      case MadAnchor.Position.Bottom:
        y = 0.0f;
        x = 0.5f;
        break;
      case MadAnchor.Position.TopLeft:
        x = 0.0f;
        y = 1f;
        break;
      case MadAnchor.Position.TopRight:
        x = 1f;
        y = 1f;
        break;
      case MadAnchor.Position.BottomRight:
        x = 1f;
        y = 0.0f;
        break;
      case MadAnchor.Position.BottomLeft:
        x = 0.0f;
        y = 0.0f;
        break;
      case MadAnchor.Position.Center:
        x = 0.5f;
        y = 0.5f;
        break;
      default:
        MadDebug.Assert(false, "Unknown option: " + position.ToString());
        break;
    }
    return this.root.ScreenGlobal(x, y);
  }

  private void UpdateObjectAnchor()
  {
    if ((Object) this.anchorObject == (Object) null)
      return;
    Camera worldCamera = this.anchorCamera;
    if ((Object) worldCamera == (Object) null)
    {
      if (Application.isPlaying)
        MadDebug.LogOnce("Anchor camera not set. Using main camera.", (Object) this);
      worldCamera = Camera.main;
      if ((Object) worldCamera == (Object) null)
      {
        Debug.LogWarning((object) "There's no camera tagged as MainCamera on this scene. Please make sure that there is one or assign a custom camera to this anchor object.", (Object) this);
        return;
      }
    }
    MadTransform.SetPosition(this.transform, this.panel.WorldToPanel(worldCamera, this.anchorObject.transform.position));
  }

  public enum Mode
  {
    ScreenAnchor,
    ObjectAnchor,
  }

  public enum Position
  {
    Left,
    Top,
    Right,
    Bottom,
    TopLeft,
    TopRight,
    BottomRight,
    BottomLeft,
    Center,
  }
}
