// Decompiled with JetBrains decompiler
// Type: Ink.Compiler
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Ink.Parsed;
using Ink.Runtime;
using System;
using System.Collections.Generic;

#nullable disable
namespace Ink;

public class Compiler
{
  private string _inputString;
  private Compiler.Options _options;
  private InkParser _parser;
  private Ink.Parsed.Story _parsedStory;
  private Ink.Runtime.Story _runtimeStory;
  private PluginManager _pluginManager;
  private bool _hadParseError;
  private List<Compiler.DebugSourceRange> _debugSourceRanges = new List<Compiler.DebugSourceRange>();

  public Ink.Parsed.Story parsedStory => this._parsedStory;

  public Compiler(string inkSource, Compiler.Options options = null)
  {
    this._inputString = inkSource;
    this._options = options ?? new Compiler.Options();
    if (this._options.pluginNames == null)
      return;
    this._pluginManager = new PluginManager(this._options.pluginNames);
  }

  public Ink.Parsed.Story Parse()
  {
    this._parser = new InkParser(this._inputString, this._options.sourceFilename, new ErrorHandler(this.OnParseError), this._options.fileHandler);
    this._parsedStory = this._parser.Parse();
    return this._parsedStory;
  }

  public Ink.Runtime.Story Compile()
  {
    this.Parse();
    if (this._pluginManager != null)
      this._pluginManager.PostParse(this._parsedStory);
    if ((Ink.Parsed.Object) this._parsedStory != (Ink.Parsed.Object) null && !this._hadParseError)
    {
      this._parsedStory.countAllVisits = this._options.countAllVisits;
      this._runtimeStory = this._parsedStory.ExportRuntime(this._options.errorHandler);
      if (this._pluginManager != null)
        this._pluginManager.PostExport(this._parsedStory, this._runtimeStory);
    }
    else
      this._runtimeStory = (Ink.Runtime.Story) null;
    return this._runtimeStory;
  }

  public Compiler.CommandLineInputResult HandleInput(CommandLineInput inputResult)
  {
    Compiler.CommandLineInputResult commandLineInputResult = new Compiler.CommandLineInputResult();
    if (inputResult.debugSource.HasValue)
    {
      DebugMetadata debugMetadata = this.DebugMetadataForContentAtOffset(inputResult.debugSource.Value);
      commandLineInputResult.output = debugMetadata == null ? "DebugSource: Unknown source" : "DebugSource: " + debugMetadata.ToString();
    }
    else if (inputResult.debugPathLookup != null)
    {
      DebugMetadata debugMetadata = this._runtimeStory.ContentAtPath(new Ink.Runtime.Path(inputResult.debugPathLookup)).obj.debugMetadata;
      commandLineInputResult.output = debugMetadata == null ? "DebugSource: Unknown source" : "DebugSource: " + debugMetadata.ToString();
    }
    else
      return inputResult.userImmediateModeStatement != null ? this.ExecuteImmediateStatement(inputResult.userImmediateModeStatement as Ink.Parsed.Object) : (Compiler.CommandLineInputResult) null;
    return commandLineInputResult;
  }

  private Compiler.CommandLineInputResult ExecuteImmediateStatement(Ink.Parsed.Object parsedObj)
  {
    Compiler.CommandLineInputResult commandLineInputResult = new Compiler.CommandLineInputResult();
    if (parsedObj is Ink.Parsed.VariableAssignment)
    {
      Ink.Parsed.VariableAssignment varDecl = (Ink.Parsed.VariableAssignment) parsedObj;
      if (varDecl.isNewTemporaryDeclaration)
        this._parsedStory.TryAddNewVariableDeclaration(varDecl);
    }
    parsedObj.parent = (Ink.Parsed.Object) this._parsedStory;
    Ink.Runtime.Object runtimeObject = parsedObj.runtimeObject;
    parsedObj.ResolveReferences(this._parsedStory);
    if (!this._parsedStory.hadError)
    {
      switch (parsedObj)
      {
        case Ink.Parsed.Divert _:
          Ink.Parsed.Divert divert = parsedObj as Ink.Parsed.Divert;
          commandLineInputResult.divertedPath = divert.runtimeDivert.targetPath.ToString();
          break;
        case Expression _:
        case Ink.Parsed.VariableAssignment _:
          Ink.Runtime.Object expression = this._runtimeStory.EvaluateExpression((Container) runtimeObject);
          if (expression != (Ink.Runtime.Object) null)
          {
            commandLineInputResult.output = expression.ToString();
            break;
          }
          break;
      }
    }
    else
      this._parsedStory.ResetError();
    return commandLineInputResult;
  }

  public void RetrieveDebugSourceForLatestContent()
  {
    foreach (Ink.Runtime.Object @object in this._runtimeStory.state.outputStream)
    {
      StringValue stringValue = @object as StringValue;
      if ((Ink.Runtime.Object) stringValue != (Ink.Runtime.Object) null)
        this._debugSourceRanges.Add(new Compiler.DebugSourceRange()
        {
          length = stringValue.value.Length,
          debugMetadata = stringValue.debugMetadata,
          text = stringValue.value
        });
    }
  }

  private DebugMetadata DebugMetadataForContentAtOffset(int offset)
  {
    int num = 0;
    DebugMetadata debugMetadata = (DebugMetadata) null;
    foreach (Compiler.DebugSourceRange debugSourceRange in this._debugSourceRanges)
    {
      if (debugSourceRange.debugMetadata != null)
        debugMetadata = debugSourceRange.debugMetadata;
      if (offset >= num && offset < num + debugSourceRange.length)
        return debugMetadata;
      num += debugSourceRange.length;
    }
    return (DebugMetadata) null;
  }

  private void OnParseError(string message, ErrorType errorType)
  {
    if (errorType == ErrorType.Error)
      this._hadParseError = true;
    if (this._options.errorHandler == null)
      throw new Exception(message);
    this._options.errorHandler(message, errorType);
  }

  public class Options
  {
    public string sourceFilename;
    public List<string> pluginNames;
    public bool countAllVisits;
    public ErrorHandler errorHandler;
    public IFileHandler fileHandler;
  }

  public class CommandLineInputResult
  {
    public bool requestsExit;
    public int choiceIdx = -1;
    public string divertedPath;
    public string output;
  }

  public struct DebugSourceRange
  {
    public int length;
    public DebugMetadata debugMetadata;
    public string text;
  }
}
