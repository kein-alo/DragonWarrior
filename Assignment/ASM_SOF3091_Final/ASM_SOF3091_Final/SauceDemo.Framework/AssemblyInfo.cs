// Y6: số luồng tối đa khi chạy song song theo Fixture.
// Muốn chạy tuần tự để so sánh: dotnet test -- NUnit.NumberOfTestWorkers=1
[assembly: LevelOfParallelism(4)]
