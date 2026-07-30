// Decompiled with JetBrains decompiler
// Type: Protos.TownSingleInteractivePush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class TownSingleInteractivePush : 
  IMessage<TownSingleInteractivePush>,
  IMessage,
  IEquatable<TownSingleInteractivePush>,
  IDeepCloneable<TownSingleInteractivePush>
{
  private static readonly MessageParser<TownSingleInteractivePush> _parser = new MessageParser<TownSingleInteractivePush>((Func<TownSingleInteractivePush>) (() => new TownSingleInteractivePush()));
  private UnknownFieldSet _unknownFields;
  public const int TownInteractiveInfoFieldNumber = 1;
  private TownInteractiveInfo townInteractiveInfo_;
  public const int TypeFieldNumber = 2;
  private int type_;

  [DebuggerNonUserCode]
  public static MessageParser<TownSingleInteractivePush> Parser
  {
    get => TownSingleInteractivePush._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[119];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TownSingleInteractivePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public TownSingleInteractivePush()
  {
  }

  [DebuggerNonUserCode]
  public TownSingleInteractivePush(TownSingleInteractivePush other)
    : this()
  {
    this.townInteractiveInfo_ = other.townInteractiveInfo_ != null ? other.townInteractiveInfo_.Clone() : (TownInteractiveInfo) null;
    this.type_ = other.type_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TownSingleInteractivePush Clone() => new TownSingleInteractivePush(this);

  [DebuggerNonUserCode]
  public TownInteractiveInfo TownInteractiveInfo
  {
    get => this.townInteractiveInfo_;
    set => this.townInteractiveInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TownSingleInteractivePush);

  [DebuggerNonUserCode]
  public bool Equals(TownSingleInteractivePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.TownInteractiveInfo, (object) other.TownInteractiveInfo) && this.Type == other.Type && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.townInteractiveInfo_ != null)
      hashCode ^= this.TownInteractiveInfo.GetHashCode();
    if (this.Type != 0)
      hashCode ^= this.Type.GetHashCode();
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
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Type);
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
    if (this.Type != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TownSingleInteractivePush other)
  {
    if (other == null)
      return;
    if (other.townInteractiveInfo_ != null)
    {
      if (this.townInteractiveInfo_ == null)
        this.TownInteractiveInfo = new TownInteractiveInfo();
      this.TownInteractiveInfo.MergeFrom(other.TownInteractiveInfo);
    }
    if (other.Type != 0)
      this.Type = other.Type;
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
          if (this.townInteractiveInfo_ == null)
            this.TownInteractiveInfo = new TownInteractiveInfo();
          input.ReadMessage((IMessage) this.TownInteractiveInfo);
          continue;
        case 16 /*0x10*/:
          this.Type = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
