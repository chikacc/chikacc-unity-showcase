using System.Diagnostics.CodeAnalysis;

// ReSharper disable CheckNamespace

namespace System.Runtime.CompilerServices {
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
    [ExcludeFromCodeCoverage]
    public sealed class InterpolatedStringHandlerAttribute : Attribute { }
}
