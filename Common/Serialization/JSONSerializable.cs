/*
 * Copyright 2025 Inglobor
 */
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace WW.Radium.Common.Serialization
{
    [DataContract]
    public class JSONSerializable<TargetType> where TargetType : JSONSerializable<TargetType>
    {
        public void Save(string path, List<Type>? knownTypes = null)
        {
            var serializer = SerializerCache<TargetType>.Get(knownTypes);

            using FileStream stream = File.Open(path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
            
            serializer.WriteObject(stream, this);
        }

        public void SaveToStream(Stream stream, List<Type>? knownTypes = null)
        {
            SerializerCache<TargetType>.Get(knownTypes).WriteObject(stream, this);
        }

        public string SaveToString(List<Type>? knownTypes = null)
        {
            using MemoryStream stream = new();
            
            SaveToStream(stream, knownTypes);

            using StreamReader reader = new(stream);
            
            stream.Position = 0;

            return reader.ReadToEnd();
        }

        public static TargetType Load(string path, List<Type>? knownTypes = null)
        {
            using FileStream stream = File.OpenRead(path);
            
            return LoadFromStream(stream, knownTypes);
        }

        private static TargetType LoadFromStream(Stream stream, List<Type>? knownTypes)
        {
            var serializer = SerializerCache<TargetType>.Get(knownTypes);

            if (serializer.ReadObject(stream) is TargetType instance)
            {
                return instance;
            }

            throw new InvalidCastException($"Cannot cast deserialized object to {typeof(TargetType)}");
        }

        public static TargetType LoadFromString(string content, List<Type>? knownTypes = null)
        {
            using MemoryStream stream = new();
            using (StreamWriter writer = new(stream, Encoding.Default, 1, true))
            {
                writer.Write(content);
            }

            stream.Position = 0;

            return LoadFromStream(stream, knownTypes);
        }

        public static bool TryLoad(string path, out TargetType? instance)
        {
            try
            {
                if (File.Exists(path) == false)
                {
                    instance = null;

                    return false;
                }

                var serializer = SerializerCache<TargetType>.Get();

                using FileStream stream = File.OpenRead(path);

                instance = (serializer.ReadObject(stream) as TargetType);

                return (instance != null);
            }
            catch (Exception)
            {
                instance = null;

                return false;
            }
        }

        class SerializerCache<Type>
        {
            public static DataContractJsonSerializer Get(List<System.Type>? knownTypes = null) => ((knownTypes == null) ? (new DataContractJsonSerializer(typeof(Type))) : (new DataContractJsonSerializer(typeof(Type), knownTypes)));
        }
    }

    [DataContract]
    public class JSONSerializable2
    {
        public static OtherType Load<OtherType>(string path, List<Type>? knownTypes = null) where OtherType : class
        {
            var serializer = SerializerCache<OtherType>.Get(knownTypes);

            using FileStream stream = File.OpenRead(path);
            
            if (serializer.ReadObject(stream) is OtherType instance)
            {
                return instance;
            }

            throw new InvalidCastException($"Cannot cast deserialized object to {typeof(OtherType)}");
        }
        public static void Save<OtherType>(OtherType instance, string path, List<Type>? knownTypes = null)
        {
            var serializer = SerializerCache<OtherType>.Get(knownTypes);

            using FileStream stream = File.Open(path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);

            serializer.WriteObject(stream, instance);
        }

        class SerializerCache<Type>
        {
            public static DataContractJsonSerializer Get(List<System.Type>? knownTypes = null) => ((knownTypes == null) ? (new DataContractJsonSerializer(typeof(Type))) : (new DataContractJsonSerializer(typeof(Type), knownTypes)));
        }
    }
}
