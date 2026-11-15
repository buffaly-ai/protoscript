using ProtoScript.Interpretter;

namespace ProtoScript.Tests;

[TestClass]
public class EnvironmentLifecycleTests
{
    [TestMethod]
    public void InvalidatingNativeCall_BypassesCatchFinallyAndFurtherEffects()
    {
        foreach (string body in new[] {
            "try { Lifecycle.Invalidate(); } catch { Lifecycle.Effect(); } return Lifecycle.Effect();",
            "try { Lifecycle.Invalidate(); } finally { Lifecycle.Effect(); } return 0;",
            "return Lifecycle.EffectWithArgument(Recover());"
        })
        {
            var root = Path.Combine(Path.GetTempPath(), "compiler-lifecycle-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            string entry = Path.Combine(root, "entry.pts"), privateRoot = Path.Combine(root, "private");
            Directory.CreateDirectory(privateRoot);
            string own = Path.Combine(privateRoot, "index.pts");
            string name = "LifecycleProbe" + Guid.NewGuid().ToString("N");
            System.IO.File.WriteAllText(entry, "reference ProtoScript.Tests ProtoScript.Tests; import ProtoScript.Tests ProtoScript.Tests.LifecycleNativeFixture Lifecycle; include \"Personal\";");
            System.IO.File.WriteAllText(own, "prototype " + name + " { function Recover() : int { try { Lifecycle.Invalidate(); } catch { } return 1; } function Execute() : int { " + body + " } }");
            var source = new MountedCompilerSourceEnvironment(new[] { entry }, new[] { privateRoot }, new[] { (entry, "Personal", own) }, () => new Lease());
            var native = new CompilerNativeEnvironment(typeof(LifecycleNativeFixture).GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static));
            var compiler = new Compiler { SourceEnvironment = source, NativeEnvironment = native };
            compiler.Initialize();
            var interpreter = new NativeInterpretter(compiler);
            interpreter.InterpretStatements(compiler.CompileProject(entry));
            Assert.AreEqual(0, compiler.Diagnostics.Count);
            LifecycleNativeFixture.Source = source;
            LifecycleNativeFixture.Calls = 0;
            var type = (ProtoScript.Interpretter.RuntimeInfo.PrototypeTypeInfo)compiler.Symbols.GetTypeInfo(name);
            Assert.ThrowsException<EnvironmentQuarantinedException>(() => interpreter.RunMethodAsObject(type.Prototype, "Execute", new Dictionary<string, object>()));
            Assert.AreEqual(1, LifecycleNativeFixture.Calls);
            Assert.ThrowsException<EnvironmentQuarantinedException>(() => source.AcquireReadScope());
            Directory.Delete(root, true);
        }
    }

    private sealed class Lease : IDisposable { public void Dispose() { } }
}

public static class LifecycleNativeFixture
{
    internal static ICompilerSourceEnvironment? Source;
    internal static int Calls;
    public static int Invalidate() { Calls++; Source!.InvalidateActivation(); return 0; }
    public static int Effect() { Calls++; return 1; }
    public static int EffectWithArgument(int value) { Calls++; return value; }
}
