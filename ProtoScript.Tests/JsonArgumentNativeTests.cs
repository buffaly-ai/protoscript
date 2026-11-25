using System.Reflection;
using BasicUtilities;
using ProtoScript.Interpretter;

namespace ProtoScript.Tests;

[TestClass]
public sealed class JsonArgumentNativeTests
{
	// Data-only object arguments are accepted without authorizing JSON methods, constructors or properties.
	[TestMethod]
	public void JsonObjectInputDoesNotGrantMemberAuthority()
	{
		var environment = new CompilerNativeEnvironment(new MemberInfo[] { typeof(JsonArgumentFixture).GetMethod(nameof(JsonArgumentFixture.Read))! });
		environment.RequireImportedType(typeof(JsonObject));
		Assert.ThrowsException<InvalidOperationException>(() => environment.RequireMember(typeof(JsonObject).GetConstructor(System.Type.EmptyTypes)!));
		Assert.ThrowsException<InvalidOperationException>(() => environment.RequireMember(typeof(JsonObject).GetMethod("ToJSON", System.Type.EmptyTypes)!));
	}

	// This input-specific extension must not permit opaque returns, reflection, arbitrary object arguments or tasks.
	[TestMethod]
	public void NonValueContractsRemainRejected()
	{
		foreach (string method in new[] { nameof(JsonArgumentFixture.ReturnJson), nameof(JsonArgumentFixture.ObjectInput), nameof(JsonArgumentFixture.TaskInput) })
			Assert.ThrowsException<ArgumentException>(() => new CompilerNativeEnvironment(new MemberInfo[] { typeof(JsonArgumentFixture).GetMethod(method)! }));
	}
}

public static class JsonArgumentFixture
{
	public static string Read(JsonObject args) => args.GetStringOrNull("text") ?? "";
	public static JsonObject ReturnJson() => new();
	public static string ObjectInput(object value) => "";
	public static string TaskInput(Task value) => "";
}
