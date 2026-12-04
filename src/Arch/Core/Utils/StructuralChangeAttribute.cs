namespace Arch.Core;

/// <summary>
///     Marks a particular public method on a <see cref="World"/> as causing a structural change.
///     Structural changes must never be invoked as another thread is accessing the <see cref="World"/> in any way.
///     On a query method of the <c>Arch.System.SourceGenerator</c> it says that the method makes structural changes while it iterates,
///     the generated query then iterates with a <see cref="StructuralPass"/> and the method may add, remove and destroy any entities.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class StructuralChangeAttribute : Attribute
{
}
