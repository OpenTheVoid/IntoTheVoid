// Decompiled with JetBrains decompiler
// Type: Ink.PluginManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Ink;

public class PluginManager
{
  private List<IPlugin> _plugins;

  public PluginManager(List<string> pluginNames)
  {
    this._plugins = new List<IPlugin>();
    using (List<string>.Enumerator enumerator = pluginNames.GetEnumerator())
    {
      if (enumerator.MoveNext())
      {
        string current = enumerator.Current;
        throw new Exception("Plugin not found");
      }
    }
  }

  public void PostParse(Ink.Parsed.Story parsedStory)
  {
    foreach (IPlugin plugin in this._plugins)
      plugin.PostParse(parsedStory);
  }

  public void PostExport(Ink.Parsed.Story parsedStory, Ink.Runtime.Story runtimeStory)
  {
    foreach (IPlugin plugin in this._plugins)
      plugin.PostExport(parsedStory, runtimeStory);
  }
}
