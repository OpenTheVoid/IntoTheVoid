// Decompiled with JetBrains decompiler
// Type: Protos.ReactorMaterialChangeResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReactorMaterialChangeResponse : 
  IMessage<ReactorMaterialChangeResponse>,
  IMessage,
  IEquatable<ReactorMaterialChangeResponse>,
  IDeepCloneable<ReactorMaterialChangeResponse>
{
  private static readonly MessageParser<ReactorMaterialChangeResponse> _parser = new MessageParser<ReactorMaterialChangeResponse>((Func<ReactorMaterialChangeResponse>) (() => new ReactorMaterialChangeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ProductionFieldNumber = 1;
  private ProductionInfo production_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ReactorMaterialChangeResponse> Parser
  {
    get => ReactorMaterialChangeResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReactorReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReactorMaterialChangeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReactorMaterialChangeResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReactorMaterialChangeResponse(ReactorMaterialChangeResponse other)
    : this()
  {
    this.production_ = other.production_ != null ? other.production_.Clone() : (ProductionInfo) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReactorMaterialChangeResponse Clone() => new ReactorMaterialChangeResponse(this);

  [DebuggerNonUserCode]
  public ProductionInfo Production
  {
    get => this.production_;
    set => this.production_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReactorMaterialChangeResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReactorMaterialChangeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Production, (object) other.Production) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.production_ != null)
      hashCode ^= this.Production.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.production_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Production);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.production_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Production);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReactorMaterialChangeResponse other)
  {
    if (other == null)
      return;
    if (other.production_ != null)
    {
      if (this.production_ == null)
        this.Production = new ProductionInfo();
      this.Production.MergeFrom(other.Production);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          if (this.production_ == null)
            this.Production = new ProductionInfo();
          input.ReadMessage((IMessage) this.Production);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
