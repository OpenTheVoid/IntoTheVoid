// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIResManagerConstants
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.UI;

public static class UIResManagerConstants
{
  public const int PRIORITY = 100;
  public const int INSTANCE_POOL_CAPACITY = 100;
  public const int INSTANCE_POOL_EXPIRE_TIME = 0;
  public const int INSTANCE_POOL_AUTO_RELEASE_INTERVAL = 1;
  public const int IMG_SPRITE_DICT_CAPACITY = 20;
  public const int UI_FORMS_BEING_LOADED_CAPACITY = 10;
  public const int ALL_LOAD_ASSETS_CAPACITY = 50;
  public const string UI_INSTANCE_POOL_NAME = "UI Instance Pool";
  public const string UI_3D_CONFIG_PATH = "UIObject3DConfig";
  public const string UI_OBJECT_3D_CONFIG_PATH = "Assets/ABResources/Data/Scriptables/UI/UIObject3DConfig.asset";
  public const string UI_OBJECT_3D_VOLUME_PATH = "UIObject3DVolume";
  public const string UI_OBJECT_3D_TEXTURE_2D_NAME_FORMAT = "UIObject3DRes_Texture2D_{0}";
  public const string UI_OBJECT_3D_RENDER_TEXTURE_NAME_FORMAT = "UIObject3DRes_RenderTexture_{0}";
  public static string UI_FONT_SWITCH_PATH = "Assets/ABResources/Data/Scriptables/UI/TMPFontSwitchConfig.asset";
  public const int UI_WINDOW_OFFSET_X = 6000;
  public const int MAX_RETRY_COUNT = 3;
  public const float RETRY_DELAY = 0.5f;
  public const string ERROR_WINDOW_NAME_INVALID = "Window name is invalid";
  public const string ERROR_CALLBACK_INVALID = "Callback is invalid";
  public const string ERROR_ASSET_NOT_FOUND = "Asset not found for serialId: {0}";
  public const string ERROR_LOADING_ASSET = "Error loading asset: {0}";
}
