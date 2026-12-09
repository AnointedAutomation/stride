// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Collections.Concurrent;
using Stride.Core.Serialization;
using Stride.Core.Storage;

namespace Stride.Engine.Design
{
    /// <summary>
    /// Makes the clone serializer selector use a <see cref="CloneSerializer{T}"/> for every <see cref="EntityComponent"/>
    /// type, so that a component reference is shared or cloned by the same rule as an <see cref="Entity"/>.
    /// Other types are resolved with the normal serializers of the given selector.
    /// </summary>
    internal sealed class CloneEntityComponentSerializerFactory : SerializerFactory
    {
        private readonly SerializerSelector serializerSelector;
        private readonly ConcurrentDictionary<Type, DataSerializer> serializers = new();
        private readonly ConcurrentDictionary<ObjectId, DataSerializer> serializersById = new();

        public CloneEntityComponentSerializerFactory(SerializerSelector serializerSelector)
        {
            this.serializerSelector = serializerSelector;
        }

        public override DataSerializer GetSerializer(SerializerSelector selector, ref ObjectId typeId)
        {
            return serializersById.TryGetValue(typeId, out var serializer) ? serializer : serializerSelector.GetSerializer(ref typeId);
        }

        public override DataSerializer GetSerializer(SerializerSelector selector, Type type)
        {
            if (serializers.TryGetValue(type, out var serializer))
                return serializer;

            if (typeof(EntityComponent).IsAssignableFrom(type))
            {
                serializer = (DataSerializer)Activator.CreateInstance(typeof(CloneSerializer<>).MakeGenericType(type));
                // Cached before it is initialized, so that a component type that references itself finds this serializer.
                serializers.TryAdd(type, serializer);
                selector.EnsureInitialized(serializer);
            }
            else
            {
                serializer = serializerSelector.GetSerializer(type);
                if (serializer == null)
                    return null;

                serializers.TryAdd(type, serializer);
            }

            serializersById.TryAdd(serializer.SerializationTypeId, serializer);
            return serializer;
        }
    }
}
