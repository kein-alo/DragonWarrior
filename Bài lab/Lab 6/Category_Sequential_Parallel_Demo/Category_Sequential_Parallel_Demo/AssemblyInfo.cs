using NUnit.Framework;

// Chỉ cho phép các TestFixture khác nhau chạy song song.
[assembly: Parallelizable(ParallelScope.Fixtures)]

// Tối đa 4 worker chạy đồng thời.
[assembly: LevelOfParallelism(4)]
