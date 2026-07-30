// Decompiled with JetBrains decompiler
// Type: Protos.PError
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

public sealed class PError : IMessage<PError>, IMessage, IEquatable<PError>, IDeepCloneable<PError>
{
  private static readonly MessageParser<PError> _parser = new MessageParser<PError>((Func<PError>) (() => new PError()));
  private UnknownFieldSet _unknownFields;
  public const int CodeFieldNumber = 1;
  private string code_ = "";
  public const int MsgFieldNumber = 2;
  private string msg_ = "";
  public const int MetadataFieldNumber = 3;
  private static readonly MapField<string, string>.Codec _map_metadata_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForString(18U, ""), 26U);
  private readonly MapField<string, string> metadata_ = new MapField<string, string>();

  [DebuggerNonUserCode]
  public static MessageParser<PError> Parser => PError._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[134];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PError.Descriptor;
  }

  [DebuggerNonUserCode]
  public PError()
  {
  }

  [DebuggerNonUserCode]
  public PError(PError other)
    : this()
  {
    this.code_ = other.code_;
    this.msg_ = other.msg_;
    this.metadata_ = other.metadata_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PError Clone() => new PError(this);

  [DebuggerNonUserCode]
  public string Code
  {
    get => this.code_;
    set => this.code_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Msg
  {
    get => this.msg_;
    set => this.msg_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public MapField<string, string> Metadata => this.metadata_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PError);

  [DebuggerNonUserCode]
  public bool Equals(PError other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Code != other.Code) && !(this.Msg != other.Msg) && this.Metadata.Equals(other.Metadata) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Code.Length != 0)
      num ^= this.Code.GetHashCode();
    if (this.Msg.Length != 0)
      num ^= this.Msg.GetHashCode();
    int hashCode = num ^ this.Metadata.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Code.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Code);
    }
    if (this.Msg.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Msg);
    }
    this.metadata_.WriteTo(output, PError._map_metadata_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Code.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.Code);
    if (this.Msg.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.Msg);
    int size = num + this.metadata_.CalculateSize(PError._map_metadata_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PError other)
  {
    if (other == null)
      return;
    if (other.Code.Length != 0)
      this.Code = other.Code;
    if (other.Msg.Length != 0)
      this.Msg = other.Msg;
    this.metadata_.Add((IDictionary<string, string>) other.metadata_);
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
          this.Code = input.ReadString();
          continue;
        case 18:
          this.Msg = input.ReadString();
          continue;
        case 26:
          this.metadata_.AddEntriesFrom(input, PError._map_metadata_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
