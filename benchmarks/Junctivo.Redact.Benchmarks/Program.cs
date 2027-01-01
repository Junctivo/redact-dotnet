using BenchmarkDotNet.Running;

BenchmarkSwitcher.FromAssembly(typeof(Junctivo.Redact.Benchmarks.JsonRedactorBenchmarks).Assembly).Run(args);
