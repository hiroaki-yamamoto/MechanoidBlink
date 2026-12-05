using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MechanoidBlink.Tests;

/// <summary>
/// Standalone console test runner supporting MSTest attributes and explicit reporting
/// of passed, skipped (ignored or inconclusive), and failed tests.
/// </summary>
public static class TestRunner
{
    public static int Main(string[] args)
    {
        AssemblyLoadContext.Default.Resolving += static (context, name) =>
        {
            if (string.IsNullOrEmpty(name.Name))
            {
                return null;
            }

            string candidate = Path.Combine(AppContext.BaseDirectory, name.Name + ".dll");
            return File.Exists(candidate) ? context.LoadFromAssemblyPath(candidate) : null;
        };

        var assembly = Assembly.GetExecutingAssembly();
        Console.WriteLine($"=== Running {assembly.GetName().Name} ===");
        int passed = 0;
        int skipped = 0;
        int failed = 0;

        foreach (var type in assembly.GetTypes())
        {
            if (type.GetCustomAttribute<TestClassAttribute>() == null)
            {
                continue;
            }

            Console.WriteLine($"\nRunning {type.Name}...");
            var classIgnore = type.GetCustomAttribute<IgnoreAttribute>();
            var testMethods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance);
            var initMethod = Array.Find(testMethods, m => m.GetCustomAttribute<TestInitializeAttribute>() != null);
            var cleanupMethod = Array.Find(testMethods, m => m.GetCustomAttribute<TestCleanupAttribute>() != null);

            foreach (var method in testMethods)
            {
                if (method.GetCustomAttribute<TestMethodAttribute>() == null)
                {
                    continue;
                }

                var ignoreAttr = classIgnore ?? method.GetCustomAttribute<IgnoreAttribute>();
                if (ignoreAttr != null)
                {
                    WriteSkipped(method.Name, ignoreAttr.IgnoreMessage ?? "Marked with [Ignore].");
                    skipped++;
                    continue;
                }

                object? instance = Activator.CreateInstance(type);
                try
                {
                    initMethod?.Invoke(instance, null);
                    method.Invoke(instance, null);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("  [PASS] ");
                    Console.ResetColor();
                    Console.WriteLine(method.Name);
                    passed++;
                }
                catch (TargetInvocationException ex)
                {
                    Exception root = UnwrapException(ex);
                    if (root is AssertInconclusiveException)
                    {
                        WriteSkipped(method.Name, root.Message);
                        skipped++;
                    }
                    else
                    {
                        WriteFailed(method.Name, root);
                        failed++;
                    }
                }
                catch (AssertInconclusiveException ex)
                {
                    WriteSkipped(method.Name, ex.Message);
                    skipped++;
                }
                catch (Exception ex)
                {
                    WriteFailed(method.Name, ex);
                    failed++;
                }
                finally
                {
                    try
                    {
                        cleanupMethod?.Invoke(instance, null);
                    }
                    catch
                    {
                        // Ignore cleanup errors after reporting test outcome
                    }
                }
            }
        }

        Console.WriteLine($"\n=== Test Results: {passed} Passed, {skipped} Skipped, {failed} Failed ===");
        return failed > 0 ? 1 : 0;
    }

    private static Exception UnwrapException(Exception ex)
    {
        Exception root = ex;
        while (root is TargetInvocationException tie && tie.InnerException is not null)
        {
            root = tie.InnerException;
        }

        return root;
    }

    private static void WriteSkipped(string testName, string reason)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("  [SKIP] ");
        Console.ResetColor();
        Console.WriteLine($"{testName}: {reason}");
    }

    private static void WriteFailed(string testName, Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("  [FAIL] ");
        Console.ResetColor();
        Console.WriteLine($"{testName}: {ex.GetType().Name}: {ex.Message}");
        if (ex.StackTrace is not null)
        {
            Console.WriteLine(ex.StackTrace);
        }
    }
}
