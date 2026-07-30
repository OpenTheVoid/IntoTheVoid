// Decompiled with JetBrains decompiler
// Type: FPSDisplay
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class FPSDisplay : MonoBehaviour
{
  private float deltaTime;
  private float updateInterval = 0.5f;
  private float timeSinceUpdate;
  private float fps;
  private float msec;

  private void Update()
  {
    this.deltaTime += (float) (((double) Time.unscaledDeltaTime - (double) this.deltaTime) * 0.10000000149011612);
    this.timeSinceUpdate += Time.unscaledDeltaTime;
    if ((double) this.timeSinceUpdate < (double) this.updateInterval)
      return;
    this.timeSinceUpdate = 0.0f;
    this.fps = 1f / this.deltaTime;
    this.msec = this.deltaTime * 1000f;
  }

  private void OnGUI()
  {
    int width = Screen.width;
    int height = Screen.height;
    GUIStyle guiStyle = new GUIStyle();
    Rect position = new Rect(0.0f, 0.0f, (float) width, (float) (height * 2 / 100));
    guiStyle.alignment = TextAnchor.UpperLeft;
    guiStyle.fontSize = height * 2 / 50;
    guiStyle.normal.textColor = new Color(0.0f, 1f, 1f, 1f);
    string text = $"{this.msec:0.0} ms ({this.fps:0.} fps)";
    GUIStyle style = guiStyle;
    GUI.Label(position, text, style);
  }
}
