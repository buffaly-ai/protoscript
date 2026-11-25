using System.Reflection;

namespace ProtoScript.Interpretter;

/// <summary>Native members supplied at compiler construction; not names of agent tools.</summary>
public sealed class CompilerNativeEnvironment
{
	private readonly HashSet<MemberInfo> _members;
	private readonly HashSet<System.Type> _types = new();

	// The host constructs the native language surface. No script can add to it.
	public CompilerNativeEnvironment(IEnumerable<MemberInfo> members)
	{
		_members = new HashSet<MemberInfo>(members);
		foreach (MemberInfo member in _members)
		{
			System.Type declaringType = member.DeclaringType ?? throw new ArgumentException("Native member has no declaring type.");
			// Prototype is an input language value, never a CLR member surface. In particular
			// NativeValuePrototype handles must not become reachable through member composition.
			if (typeof(Ontology.Prototype).IsAssignableFrom(declaringType) && !IsLanguageWrapper(declaringType))
				throw new ArgumentException("Native composition cannot expose CLR members of Prototype.");
			if (!IsValueType(declaringType) && !IsLanguageWrapper(declaringType) &&
				!(declaringType.IsAbstract && declaringType.IsSealed && !declaringType.ContainsGenericParameters))
				throw new ArgumentException("Native composition requires a language value or static facade declaring type.");
			_types.Add(declaringType);
			if (member is MethodInfo method)
			{
				if (method.IsGenericMethod || method.ContainsGenericParameters ||
					method.ReturnType == typeof(Ontology.Prototype) || !IsValueType(method.ReturnType) || method.GetParameters().Any(p => !IsInputValueType(p.ParameterType)))
					throw new ArgumentException("Native method exposes a non-value contract: " + member.Name);
			}
			else if (member is PropertyInfo property && property.PropertyType != typeof(Ontology.Prototype) && IsValueType(property.PropertyType) && property.SetMethod == null && property.GetIndexParameters().Length == 0) { }
			else if (member is ConstructorInfo constructor && IsLanguageWrapper(constructor.DeclaringType) &&
				constructor.GetParameters().All(p => IsValueType(p.ParameterType))) { }
			else throw new ArgumentException("Native composition accepts value methods and read-only value properties only.");
		}
	}

	public void RequireMember(MemberInfo member)
	{
		if (!_members.Contains(member)) throw new InvalidOperationException("Native member is not part of this environment.");
	}

	// Imports must not introduce arbitrary conversion targets. ValueConversions can invoke
	// a target's single-argument constructor without a DotNetMethodEvaluation operation.
	public void RequireImportedType(System.Type type)
	{
		if (type.ContainsGenericParameters || type.IsGenericType ||
			(!IsInputValueType(type) && !IsLanguageWrapper(type) && !_types.Contains(type)))
			throw new InvalidOperationException("Native type is not part of this environment.");
	}

	// Prototype values remain language values; raw native handles, delegates, Task and CLR reflection do not.
	private static bool IsLanguageWrapper(System.Type? type) => type == typeof(Ontology.Simulation.StringWrapper) ||
		type == typeof(Ontology.Simulation.IntWrapper) || type == typeof(Ontology.Simulation.BoolWrapper) ||
		type == typeof(Ontology.Simulation.DoubleWrapper);

	// JSON object arguments are data passed into a composed facade, not a returned native handle.
	// No constructor, property or method of JsonObject is added to the member surface by this admission.
	private static bool IsInputValueType(System.Type type) => IsValueType(type) || type == typeof(BasicUtilities.JsonObject);

	private static bool IsValueType(System.Type type) => type == typeof(void) || type == typeof(string) ||
		type == typeof(bool) || type == typeof(byte) || type == typeof(char) || type == typeof(short) ||
		type == typeof(int) || type == typeof(long) || type == typeof(float) || type == typeof(double) ||
		type == typeof(decimal) || type == typeof(Ontology.Prototype);
}
