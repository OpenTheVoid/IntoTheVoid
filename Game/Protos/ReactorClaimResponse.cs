// Decompiled with JetBrains decompiler
// Type: Protos.ReactorClaimResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReactorClaimResponse : 
  IMessage<ReactorClaimResponse>,
  IMessage,
  IEquatable<ReactorClaimResponse>,
  IDeepCloneable<ReactorClaimResponse>
{
  private static readonly MessageParser<ReactorClaimResponse> _parser = new MessageParser<ReactorClaimResponse>((Func<ReactorClaimResponse>) (() => new ReactorClaimResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ProductionsFieldNumber = 1;
  private static readonly FieldCodec<ProductionInfo> _repeated_productions_codec = FieldCodec.ForMessage<ProductionInfo>(10U, ProductionInfo.Parser);
  private readonly RepeatedField<ProductionInfo> productions_ = new RepeatedField<ProductionInfo>();
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ReactorClaimResponse> Parser => ReactorClaimResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReactorReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReactorClaimResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReactorClaimResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReactorClaimResponse(ReactorClaimResponse other)
    : this()
  {
    this.productions_ = other.productions_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReactorClaimResponse Clone() => new ReactorClaimResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<ProductionInfo> Productions => this.productions_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReactorClaimResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReactorClaimResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.productions_.Equals(other.productions_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.productions_.GetHashCode();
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
    this.productions_.WriteTo(output, ReactorClaimResponse._repeated_productions_codec);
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
    int size = 0 + this.productions_.CalculateSize(ReactorClaimResponse._repeated_productions_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReactorClaimResponse other)
  {
    if (other == null)
      return;
    this.productions_.Add((IEnumerable<ProductionInfo>) other.productions_);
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
          this.productions_.AddEntriesFrom(input, ReactorClaimResponse._repeated_productions_codec);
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
