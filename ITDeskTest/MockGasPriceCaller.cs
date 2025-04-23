using ITDesk.ResourceClasses;

namespace ITDeskTest;
using ITDesk;

/// <summary>
/// Author: Tin Tran
/// Creates a gas price caller that only returns one value
/// </summary>
public class MockGasPriceCaller : GasPriceCaller {
    public override double? GetGasCost() => 145.5;
}