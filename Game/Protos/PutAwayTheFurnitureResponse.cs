// Decompiled with JetBrains decompiler
// Type: Protos.PutAwayTheFurnitureResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PutAwayTheFurnitureResponse : 
  IMessage<PutAwayTheFurnitureResponse>,
  IMessage,
  IEquatable<PutAwayTheFurnitureResponse>,
  IDeepCloneable<PutAwayTheFurnitureResponse>
{
  private static readonly MessageParser<PutAwayTheFurnitureResponse> _parser = new MessageParser<PutAwayTheFurnitureResponse>((Func<PutAwayTheFurnitureResponse>) (() => new PutAwayTheFurnitureResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<PutAwayTheFurnitureResponse> Parser
  {
    get => PutAwayTheFurnitureResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FurnitureReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PutAwayTheFurnitureResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PutAwayTheFurnitureResponse()
  {
  }

  [DebuggerNonUserCode]
  public PutAwayTheFurnitureResponse(PutAwayTheFurnitureResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PutAwayTheFurnitureResponse Clone() => new PutAwayTheFurnitureResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PutAwayTheFurnitureResponse);

  [DebuggerNonUserCode]
  public bool Equals(PutAwayTheFurnitureResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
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
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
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
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PutAwayTheFurnitureResponse other)
  {
    if (other == null)
      return;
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
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.updateInfo_ == null)
          this.UpdateInfo = new UpdateInfo();
        input.ReadMessage((IMessage) this.UpdateInfo);
      }
    }
  }
}
