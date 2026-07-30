// Decompiled with JetBrains decompiler
// Type: BF_SetInteractiveShaderEffects
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
[ExecuteInEditMode]
public class BF_SetInteractiveShaderEffects : MonoBehaviour
{
  public Transform transformToFollow;
  public RenderTexture rt;
  public string GlobalTexName = "_GlobalEffectRT";
  public string GlobalOrthoName = "_OrthographicCamSize";
  private float orthoMem;

  private void Awake()
  {
    this.orthoMem = this.GetComponent<Camera>().orthographicSize;
    Shader.SetGlobalFloat(this.GlobalOrthoName, this.orthoMem);
    Shader.SetGlobalTexture(this.GlobalTexName, (Texture) this.rt);
    Shader.SetGlobalFloat("_HasRT", 1f);
  }

  private void Update()
  {
    if ((Object) this.transformToFollow != (Object) null)
      this.transform.position = new Vector3(this.transformToFollow.position.x, this.transformToFollow.position.y + 20f, this.transformToFollow.position.z);
    Shader.SetGlobalVector("_Position", (Vector4) this.transform.position);
  }
}
