using Novolis.Rendering.Backends.Cpu;
using Novolis.Rendering.Backends.Igpu;
using Novolis.Rendering.Runtime;
using Novolis.Rendering.Testing;
using TUnit.Core;

namespace Novolis.Rendering.Backends.Cpu.Tests;

public sealed class BackendParityTests
{
    /// <summary>Uses CPU fallback; does not exercise ILGPU buffer upload. See <c>IlgpuSceneBufferTests</c>.</summary>
    [Test]
    public async Task Ilgpu_MatchesCpu_OnDeterministicFrame()
    {
        var scene = DemoSceneFactory.UnitCubeRoom();
        var camera = CameraSnapshot.LookAt(
            new(1.2f, 0.8f, 2f),
            System.Numerics.Vector3.Zero,
            System.Numerics.Vector3.UnitY,
            55f,
            32f / 24f);

        var cpu = new CpuRayTracingBackend(deterministic: true);
        await cpu.ResizeAsync(32, 24);
        await cpu.UploadSceneAsync(scene);
        await cpu.RenderAsync(camera, 0);
        await cpu.RenderAsync(camera, 1);

        using var igpu = new IlgpuRayTracingBackend(deterministic: true);
        await igpu.ResizeAsync(32, 24);
        await igpu.UploadSceneAsync(scene);
        await igpu.RenderAsync(camera, 0);
        await igpu.RenderAsync(camera, 1);

        var hash = FramebufferGoldenAssert.Sha256Hex(cpu.Output);
        await Assert.That(FramebufferGoldenAssert.Sha256Hex(igpu.Output)).IsEqualTo(hash);
        await Assert.That(hash).IsEqualTo("a7a5866c868971bd92e18d96db8fede2c3799702b0bb67c2765ae7fb78f13459");
    }
}
