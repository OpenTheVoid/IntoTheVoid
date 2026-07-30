// Decompiled with JetBrains decompiler
// Type: Protos.CheatChangeUserCampResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatChangeUserCampResponse : 
  IMessage<CheatChangeUserCampResponse>,
  IMessage,
  IEquatable<CheatChangeUserCampResponse>,
  IDeepCloneable<CheatChangeUserCampResponse>
{
  private static readonly MessageParser<CheatChangeUserCampResponse> _parser = new MessageParser<CheatChangeUserCampResponse>((Func<CheatChangeUserCampResponse>) (() => new CheatChangeUserCampResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InfoFieldNumber = 1;
  private MileInfoByEvent info_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatChangeUserCampResponse> Parser
  {
    get => CheatChangeUserCampResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => CheatReflection.Descriptor.MessageTypes[64 /*0x40*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatChangeUserCampResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatChangeUserCampResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatChangeUserCampResponse(CheatChangeUserCampResponse other)
    : this()
  {
    this.info_ = other.info_ != null ? other.info_.Clone() : (MileInfoByEvent) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatChangeUserCampResponse Clone() => new CheatChangeUserCampResponse(this);

  [DebuggerNonUserCode]
  public MileInfoByEvent Info
  {
    get => this.info_;
    set => this.info_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatChangeUserCampResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatChangeUserCampResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Info, (object) other.Info) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.info_ != null)
      hashCode ^= this.Info.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.info_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Info);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.info_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Info);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatChangeUserCampResponse other)
  {
    if (other == null)
      return;
    if (other.info_ != null)
    {
      if (this.info_ == null)
        this.Info = new MileInfoByEvent();
      this.Info.MergeFrom(other.Info);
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
        if (this.info_ == null)
          this.Info = new MileInfoByEvent();
        input.ReadMessage((IMessage) this.Info);
      }
    }
  }
}
