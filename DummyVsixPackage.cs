using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.VisualStudio.Shell;
using Task = System.Threading.Tasks.Task;

namespace DummyVsix
{
    /// <summary>
    /// A minimal async VSPackage. It does nothing useful — it exists only so the
    /// project produces a valid, installable .vsix artifact for CI demonstrations.
    /// </summary>
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [Guid(PackageGuidString)]
    public sealed class DummyVsixPackage : AsyncPackage
    {
        public const string PackageGuidString = "d2ecda1a-6e04-458b-a63c-232f20a81d95";

        protected override Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            return Task.CompletedTask;
        }
    }
}
