namespace VPet.TravelPet.Interface;

/// <summary>零版银行（储蓄、贷款、旅行股市）跨插件接口。</summary>
public interface ITravelBankApi
{
    /// <summary>读取当前存档的银行账户、存单、持仓与挂单快照。</summary>
    BankAccountSnapshot? GetAccount();

    /// <summary>拉取 12 家公司最新行情（联网失败时返回 null）。</summary>
    Task<BankMarketSnapshot?> GetMarketAsync(CancellationToken ct = default);

    /// <summary>拉取单家公司的 7 日指标与盘口详情。</summary>
    Task<BankStockDetailSnapshot?> GetStockDetailAsync(string code, CancellationToken ct = default);

    /// <summary>存入活期。</summary>
    TravelActionResult DepositDemand(double amount);

    /// <summary>支取活期。</summary>
    TravelActionResult WithdrawDemand(double amount);

    /// <summary>领取已累积的活期利息。</summary>
    TravelActionResult ClaimDemandInterest();

    /// <summary>开立定期存单（1/3/7/14 天）。</summary>
    TravelActionResult OpenFixedDeposit(double amount, int termDays);

    /// <summary>到期兑付或提前支取指定定期存单。</summary>
    TravelActionResult RedeemFixedDeposit(string depositId);

    /// <summary>预览首航周转金方案。</summary>
    LoanOfferSnapshot? PreviewStarterLoan();

    /// <summary>办理首航周转金。</summary>
    TravelActionResult ApplyStarterLoan();

    /// <summary>预览普通贷款方案。</summary>
    LoanOfferSnapshot? PreviewNormalLoan(double principal);

    /// <summary>办理普通个人额度贷款。</summary>
    TravelActionResult ApplyNormalLoan(double principal);

    /// <summary>使用钱包可用金额偿还贷款。</summary>
    TravelActionResult RepayLoan(double amount);

    /// <summary>提交股票限价买单或卖单（自动适配公开股市或本地模拟模式）。</summary>
    Task<TravelActionResult> PlaceStockOrderAsync(string companyCode, bool isBuy, double limitPrice, int qty, CancellationToken ct = default);

    /// <summary>撤销未成交股票委托。</summary>
    Task<TravelActionResult> CancelStockOrderAsync(string opId, CancellationToken ct = default);

    /// <summary>向服务器同步增量股票成交并更新本地持仓、委托与账本（本地模拟模式下直接返回成功）。</summary>
    Task<TravelActionResult> SyncStockAsync(CancellationToken ct = default);
}
