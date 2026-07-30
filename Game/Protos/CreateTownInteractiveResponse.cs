// Decompiled with JetBrains decompiler
// Type: Protos.CreateTownInteractiveResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CreateTownInteractiveResponse : 
  IMessage<CreateTownInteractiveResponse>,
  IMessage,
  IEquatable<CreateTownInteractiveResponse>,
  IDeepCloneable<CreateTownInteractiveResponse>
{
  private static readonly MessageParser<CreateTownInteractiveResponse> _parser = new MessageParser<CreateTownInteractiveResponse>((Func<CreateTownInteractiveResponse>) (() => new CreateTownInteractiveResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TownInteractiveInfoFieldNumber = 1;
  private TownInteractiveInfo townInteractiveInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<CreateTownInteractiveResponse> Parser
  {
    get => CreateTownInteractiveResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[115];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CreateTownInteractiveResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CreateTownInteractiveResponse()
  {
  }

  [DebuggerNonUserCode]
  public CreateTownInteractiveResponse(CreateTownInteractiveResponse other)
    : this()
  {
    this.townInteractiveInfo_ = other.townInteractiveInfo_ != null ? other.townInteractiveInfo_.Clone() : (TownInteractiveInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CreateTownInteractiveResponse Clone() => new CreateTownInteractiveResponse(this);

  [DebuggerNonUserCode]
  public TownInteractiveInfo TownInteractiveInfo
  {
    get => this.townInteractiveInfo_;
    set => this.townInteractiveInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CreateTownInteractiveResponse);

  [DebuggerNonUserCode]
  public bool Equals(CreateTownInteractiveResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.TownInteractiveInfo, (object) other.TownInteractiveInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.townInteractiveInfo_ != null)
      hashCode ^= this.TownInteractiveInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.townInteractiveInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.TownInteractiveInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.townInteractiveInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.TownInteractiveInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CreateTownInteractiveResponse other)
  {
    if (other == null)
      return;
    if (other.townInteractiveInfo_ != null)
    {
      if (this.townInteractiveInfo_ == null)
        this.TownInteractiveInfo = new TownInteractiveInfo();
      this.TownInteractiveInfo.MergeFrom(other.TownInteractiveInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.townInteractiveInfo_ == null)
          this.TownInteractiveInfo = new TownInteractiveInfo();
        input.ReadMessage((IMessage) this.TownInteractiveInfo);
      }
    }
  }
}
