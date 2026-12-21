namespace VPet.TravelPet.Interface;

/// <summary>零版银行本地账户快照。</summary>
public class BankAccountSnapshot
{
    /// <summary>是否启用数据计算。</summary>
    public bool DataEnabled { get; set; }
    /// <summary>当前是否为本地模拟股市模式（未开启 HashCheck）。</summary>
    public bool IsLocalStockMode { get; set; }
    /// <summary>当前是否具备公开股市联网鉴权条件（正式版 Steam 登录）。</summary>
    public bool CanAuthenticateStock { get; set; }
    /// <summary>无法联网鉴权股市时的原因说明（可鉴权时为空）。</summary>
    public string StockAuthReason { get; set; } = "";
    /// <summary>当前可用钱包余额。</summary>
    public double AvailableMoney { get; set; }
    /// <summary>是否存在未结清贷款。</summary>
    public bool HasActiveLoan { get; set; }
    /// <summary>是否可办理首航周转金。</summary>
    public bool CanApplyStarterLoan { get; set; }
    /// <summary>未还贷款本金。</summary>
    public double LoanPrincipal { get; set; }
    /// <summary>累计已还贷款。</summary>
    public double LoanTotalRepaid { get; set; }
    /// <summary>个人贷款额度。</summary>
    public double PersonalLoanQuota { get; set; }
    /// <summary>旅行自动还款保留钱包线。</summary>
    public double LoanReserveLine { get; set; }
    /// <summary>总存款本金上限。</summary>
    public double TotalSavingsLimit { get; set; }
    /// <summary>当前总存款本金（活期+定期）。</summary>
    public double TotalSavingsPrincipal { get; set; }
    /// <summary>活期本金。</summary>
    public double DemandPrincipal { get; set; }
    /// <summary>活期预计可领利息。</summary>
    public double DemandPreviewInterest { get; set; }
    /// <summary>单日股票交易额度。</summary>
    public double StockTradeQuota { get; set; }
    /// <summary>今日已实现收益。</summary>
    public double TodayProfit { get; set; }
    /// <summary>本月已实现收益。</summary>
    public double MonthProfit { get; set; }
    /// <summary>定期存单列表。</summary>
    public List<BankFixedDepositSnapshot> Deposits { get; set; } = new();
    /// <summary>当前持仓列表。</summary>
    public List<BankHoldingSnapshot> Holdings { get; set; } = new();
    /// <summary>当前未成交委托列表。</summary>
    public List<BankPendingOrderSnapshot> PendingOrders { get; set; } = new();
}

/// <summary>定期存单快照。</summary>
public class BankFixedDepositSnapshot
{
    /// <summary>存单 ID。</summary>
    public string Id { get; set; } = "";
    /// <summary>本金。</summary>
    public double Principal { get; set; }
    /// <summary>期限（天）。</summary>
    public int TermDays { get; set; }
    /// <summary>在线日利率。</summary>
    public double OnlineRate { get; set; }
    /// <summary>离线日利率。</summary>
    public double OfflineRate { get; set; }
    /// <summary>剩余到期秒数。</summary>
    public double RemainingSeconds { get; set; }
    /// <summary>预计累计利息。</summary>
    public double PreviewInterest { get; set; }
    /// <summary>是否已到期。</summary>
    public bool Matured { get; set; }
}

/// <summary>单只股票持仓快照。</summary>
public class BankHoldingSnapshot
{
    /// <summary>公司代码。</summary>
    public string CompanyCode { get; set; } = "";
    /// <summary>可用股数。</summary>
    public int Shares { get; set; }
    /// <summary>挂卖冻结股数。</summary>
    public int FrozenShares { get; set; }
    /// <summary>平均买入成本。</summary>
    public double AverageBuyPrice { get; set; }
}

/// <summary>股票待成交委托快照。</summary>
public class BankPendingOrderSnapshot
{
    /// <summary>客户端操作编号。</summary>
    public string OpId { get; set; } = "";
    /// <summary>服务端委托编号（本地模拟单为 0）。</summary>
    public long ServerOrderId { get; set; }
    /// <summary>公司代码。</summary>
    public string CompanyCode { get; set; } = "";
    /// <summary>true 为买单，false 为卖单。</summary>
    public bool IsBuy { get; set; }
    /// <summary>限价。</summary>
    public double LimitPrice { get; set; }
    /// <summary>委托股数。</summary>
    public int Qty { get; set; }
    /// <summary>已成交股数。</summary>
    public int FilledQty { get; set; }
    /// <summary>冻结金额。</summary>
    public double FrozenMoney { get; set; }
    /// <summary>是否本地模拟委托。</summary>
    public bool IsLocalOnly { get; set; }
    /// <summary>下单时间（UTC）。</summary>
    public DateTime? CreatedUtc { get; set; }
}

/// <summary>贷款方案预览。</summary>
public class LoanOfferSnapshot
{
    /// <summary>旧账清零补助（仅首航）。</summary>
    public double OldDebtSubsidy { get; set; }
    /// <summary>贷款本金。</summary>
    public double Principal { get; set; }
    /// <summary>随贷补给总费用。</summary>
    public double SupplyCost { get; set; }
    /// <summary>净到账现金。</summary>
    public double NetCash { get; set; }
    /// <summary>办理后预计钱包余额。</summary>
    public double BalanceAfter { get; set; }
}

/// <summary>全市场股票行情快照。</summary>
public class BankMarketSnapshot
{
    /// <summary>下次集中撮合时间（UTC）。</summary>
    public DateTime? NextMatchUtc { get; set; }
    /// <summary>12 家公司行情列表。</summary>
    public List<BankStockQuoteSnapshot> Stocks { get; set; } = new();
    /// <summary>最近市场成交明细。</summary>
    public List<BankStockTradeSnapshot> RecentTrades { get; set; } = new();
}

/// <summary>单笔市场成交明细。</summary>
public class BankStockTradeSnapshot
{
    /// <summary>成交编号。</summary>
    public long Id { get; set; }
    /// <summary>公司代码。</summary>
    public string CompanyCode { get; set; } = "";
    /// <summary>true 为主动买成交，false 为主动卖成交。</summary>
    public bool IsBuy { get; set; }
    /// <summary>成交价格。</summary>
    public double Price { get; set; }
    /// <summary>成交股数。</summary>
    public int Qty { get; set; }
    /// <summary>成交方名称。</summary>
    public string TraderName { get; set; } = "";
    /// <summary>对手方名称。</summary>
    public string Counterparty { get; set; } = "";
    /// <summary>撮合时间（UTC）。</summary>
    public DateTime MatchedUtc { get; set; }
}

/// <summary>单家公司行情报价。</summary>
public class BankStockQuoteSnapshot
{
    /// <summary>公司代码。</summary>
    public string Code { get; set; } = "";
    /// <summary>公司名称。</summary>
    public string Name { get; set; } = "";
    /// <summary>当日参考价。</summary>
    public double RefPrice { get; set; }
    /// <summary>昨日参考价。</summary>
    public double PrevRefPrice { get; set; }
    /// <summary>最近成交价。</summary>
    public double LastTradePrice { get; set; }
    /// <summary>NPC 顺势方向（1 买 / -1 卖 / 0 中性）。</summary>
    public int NpcDirection { get; set; }
    /// <summary>允许挂单偏离参考价的涨跌幅上限。</summary>
    public double BandLimit { get; set; }
    /// <summary>较昨日参考价涨跌幅。</summary>
    public double ChangePct { get; set; }
}

/// <summary>单家公司详情（含 7 日指标与盘口）。</summary>
public class BankStockDetailSnapshot
{
    /// <summary>公司代码。</summary>
    public string Code { get; set; } = "";
    /// <summary>公司名称。</summary>
    public string Name { get; set; } = "";
    /// <summary>公司说明。</summary>
    public string Description { get; set; } = "";
    /// <summary>决定指标名称。</summary>
    public string MetricLabel { get; set; } = "";
    /// <summary>当日参考价。</summary>
    public double RefPrice { get; set; }
    /// <summary>最新价。</summary>
    public double LastPrice { get; set; }
    /// <summary>涨跌幅。</summary>
    public double ChangePct { get; set; }
    /// <summary>最近 7 天指标明细。</summary>
    public List<BankStockMetricDaySnapshot> Days { get; set; } = new();
    /// <summary>日内分时价格点。</summary>
    public List<BankStockPricePointSnapshot> IntradayPoints { get; set; } = new();
    /// <summary>卖盘档位。</summary>
    public List<BankOrderBookLevelSnapshot> Asks { get; set; } = new();
    /// <summary>买盘档位。</summary>
    public List<BankOrderBookLevelSnapshot> Bids { get; set; } = new();
}

/// <summary>股票分时价格点。</summary>
public class BankStockPricePointSnapshot
{
    /// <summary>时间桶（UTC）。</summary>
    public DateTime BucketUtc { get; set; }
    /// <summary>统计日期（yyyy-MM-dd）。</summary>
    public string StatDate { get; set; } = "";
    /// <summary>价格。</summary>
    public double Price { get; set; }
    /// <summary>当日参考价。</summary>
    public double RefPrice { get; set; }
    /// <summary>成交量。</summary>
    public int Volume { get; set; }
}

/// <summary>单日指标与参考价明细。</summary>
public class BankStockMetricDaySnapshot
{
    /// <summary>日期（yyyy-MM-dd）。</summary>
    public string StatDate { get; set; } = "";
    /// <summary>指标值。</summary>
    public double Value { get; set; }
    /// <summary>参与统计账号数。</summary>
    public int Accounts { get; set; }
    /// <summary>当日参考价。</summary>
    public double RefPrice { get; set; }
    /// <summary>当日涨跌幅。</summary>
    public double ChangePct { get; set; }
    /// <summary>展示摘要文本。</summary>
    public string SummaryText { get; set; } = "";
}

/// <summary>盘口单档价格与数量。</summary>
public class BankOrderBookLevelSnapshot
{
    /// <summary>价格。</summary>
    public double Price { get; set; }
    /// <summary>股数。</summary>
    public int Qty { get; set; }
}
