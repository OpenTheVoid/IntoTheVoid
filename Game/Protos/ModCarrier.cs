// Decompiled with JetBrains decompiler
// Type: Protos.ModCarrier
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

public sealed class ModCarrier : 
  IMessage<ModCarrier>,
  IMessage,
  IEquatable<ModCarrier>,
  IDeepCloneable<ModCarrier>
{
  private static readonly MessageParser<ModCarrier> _parser = new MessageParser<ModCarrier>((Func<ModCarrier>) (() => new ModCarrier()));
  private UnknownFieldSet _unknownFields;
  public const int LoadModInfoFieldNumber = 1;
  private static readonly FieldCodec<Protos.LoadModInfo> _repeated_loadModInfo_codec = FieldCodec.ForMessage<Protos.LoadModInfo>(10U, Protos.LoadModInfo.Parser);
  private readonly RepeatedField<Protos.LoadModInfo> loadModInfo_ = new RepeatedField<Protos.LoadModInfo>();
  public const int NameFieldNumber = 2;
  private string name_ = "";
  public const int GroupIDFieldNumber = 3;
  private int groupID_;
  public const int ExtraElectricityFieldNumber = 4;
  private int extraElectricity_;

  [DebuggerNonUserCode]
  public static MessageParser<ModCarrier> Parser => ModCarrier._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[103];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModCarrier.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModCarrier()
  {
  }

  [DebuggerNonUserCode]
  public ModCarrier(ModCarrier other)
    : this()
  {
    this.loadModInfo_ = other.loadModInfo_.Clone();
    this.name_ = other.name_;
    this.groupID_ = other.groupID_;
    this.extraElectricity_ = other.extraElectricity_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModCarrier Clone() => new ModCarrier(this);

  [DebuggerNonUserCode]
  public RepeatedField<Protos.LoadModInfo> LoadModInfo => this.loadModInfo_;

  [DebuggerNonUserCode]
  public string Name
  {
    get => this.name_;
    set => this.name_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int GroupID
  {
    get => this.groupID_;
    set => this.groupID_ = value;
  }

  [DebuggerNonUserCode]
  public int ExtraElectricity
  {
    get => this.extraElectricity_;
    set => this.extraElectricity_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModCarrier);

  [DebuggerNonUserCode]
  public bool Equals(ModCarrier other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.loadModInfo_.Equals(other.loadModInfo_) && !(this.Name != other.Name) && this.GroupID == other.GroupID && this.ExtraElectricity == other.ExtraElectricity && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.loadModInfo_.GetHashCode();
    if (this.Name.Length != 0)
      hashCode ^= this.Name.GetHashCode();
    if (this.GroupID != 0)
      hashCode ^= this.GroupID.GetHashCode();
    if (this.ExtraElectricity != 0)
      hashCode ^= this.ExtraElectricity.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.loadModInfo_.WriteTo(output, ModCarrier._repeated_loadModInfo_codec);
    if (this.Name.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Name);
    }
    if (this.GroupID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.GroupID);
    }
    if (this.ExtraElectricity != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.ExtraElectricity);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.loadModInfo_.CalculateSize(ModCarrier._repeated_loadModInfo_codec);
    if (this.Name.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Name);
    if (this.GroupID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GroupID);
    if (this.ExtraElectricity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ExtraElectricity);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModCarrier other)
  {
    if (other == null)
      return;
    this.loadModInfo_.Add((IEnumerable<Protos.LoadModInfo>) other.loadModInfo_);
    if (other.Name.Length != 0)
      this.Name = other.Name;
    if (other.GroupID != 0)
      this.GroupID = other.GroupID;
    if (other.ExtraElectricity != 0)
      this.ExtraElectricity = other.ExtraElectricity;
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
          this.loadModInfo_.AddEntriesFrom(input, ModCarrier._repeated_loadModInfo_codec);
          continue;
        case 18:
          this.Name = input.ReadString();
          continue;
        case 24:
          this.GroupID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.ExtraElectricity = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
