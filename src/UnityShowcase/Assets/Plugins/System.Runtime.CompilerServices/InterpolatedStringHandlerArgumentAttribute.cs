using System.Diagnostics.CodeAnalysis;

// ReSharper disable CheckNamespace

namespace System.Runtime.CompilerServices {
    [AttributeUsage(AttributeTargets.Parameter)]
    [ExcludeFromCodeCoverage]
    public sealed class InterpolatedStringHandlerArgumentAttribute : Attribute {
        public InterpolatedStringHandlerArgumentAttribute(string argument) {
            Arguments = new[] { argument };
        }

        public InterpolatedStringHandlerArgumentAttribute(params string[] arguments) {
            Arguments = arguments;
        }

        public string[] Arguments { get; }
    }
}
