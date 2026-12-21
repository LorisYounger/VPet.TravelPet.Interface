[简体中文](#zh-cn) · [English](#en)

<a id="zh-cn"></a>

# 旅行桌宠 DLC · 超模 MOD 限制清单

## 总纲

**每趟旅行由玩家发起。MOD 可以简化途中操作，也可以让玩家花费资源或完成挑战来跳过某些环节。** 如果跳过环节仍能拿到奖励，所需代价或解锁条件应与奖励相称。本体的超模限制同样适用。

## 开发限制

- **不允许自动旅行。** 可以推荐路线、预填背包、提醒出发。每趟都要由玩家确认，不能定时出发、返程后自动续跑，或一次确认连续出发多趟。
- **不允许绕过出发条件。** 自制出发界面也要检查载具、路线、背包容量、库存、补给和桌宠状态。调用 `TravelService.Start()` 前，先用本次出发参数检查 `CanStart()`，返回 `null` 才能出发。
- **不允许无条件跳过事件并领取奖励。** 可以像原版智能驾驶那样自动处理路遇，或像员工证那样消耗耐久直达成功结局。MOD 也可以通过高价购买或完成指定挑战来解锁这类功能。单纯快进对话不受限制。
- **不允许绕过正常结算获取收益或免除消耗。** 包括直接修改旅行数据、改到达时间冒领赶路收益、使用道具后自动补回耐久、反复进入同一剧情节点无成本领奖。可以用加速道具缩短行程，跳过的路段不发赶路收益。
- **不允许伪造旅行进度。** 包括把提前返程记为完成一趟、直接增加旅行次数、将未通关景点标为已通关，或直接解锁 CG 和收藏。
- **不允许绕过小屋的库存和技能要求。** 可以预览完整装修方案，实际摆放要有对应家具。学习技能要满足前置条件并扣除技能点，洗点后不能保留原加成。
- **不允许绕过银行和股票交易规则。** 包括直接清除欠款、重复计息、篡改持仓或成交价、绕过手续费和交易额度、将本地成交冒充联网成交，以及禁止做空 VPET、创意工坊等与游戏强关联的股票。

## 结算参考

- 赶路收益选择金钱和经验兼得时，两项各按单选的 50% 计算。有效离线赶路时间按在线收益的 20% 结算。
- 小屋评分时，普通、稀有、罕见家具每件分别计 2、4、8 个技能点。

插件含作弊功能时，请在该功能生效前调用 `MW.HashCheckOff();`。关闭校验后，股票交易将进入本地模式。

---

<a id="en"></a>

# Travel Pet DLC · Mod Balance Rules

## General principle

**Players must start each trip themselves. Mods can simplify actions during a trip or let players spend resources or complete challenges to skip certain steps.** If players still receive rewards for a skipped step, the cost or unlock requirement should reflect the value of those rewards. The base game's balance rules also apply.

## Rules for mod developers

- **Do not automate departures.** You can recommend routes, prefill the backpack, and remind players to leave. Players must confirm each trip. Do not schedule departures, start a new trip automatically on return, or queue multiple trips under one confirmation.
- **Check all departure requirements.** Custom departure screens must also check the vehicle, route, backpack capacity, inventory, supplies, and pet's condition. Before calling `TravelService.Start()`, run `CanStart()` with the parameters for this trip. Proceed only if it returns `null`.
- **Do not let players skip events and claim rewards unconditionally.** Mods can handle road events automatically like Autopilot or spend durability to reach a successful ending like the Staff Badge. You can also unlock these features through an expensive purchase or a specific challenge. Players may freely fast-forward dialogue.
- **Respect the game's reward and cost calculations.** Do not edit trip data directly, change arrival times to claim unearned income, automatically restore spent durability, or let players collect free rewards by repeatedly entering the same story node. Speed-up items may shorten trips. Skipped travel time earns no income.
- **Do not falsify travel progress.** Do not count an early return as a completed trip, increase the trip counter directly, mark unfinished destinations as cleared, or directly unlock CGs and collectibles.
- **Respect house inventory and skill requirements.** Players may preview a complete design but must own the furniture they place. Learning a skill requires meeting its prerequisites and spending skill points. Resetting skills must remove the old bonuses.
- **Follow banking and stock trading rules.** Do not erase debt, credit interest twice, alter holdings or execution prices, bypass fees or trading limits, present local trades as online trades, or short game-linked stocks such as VPET or Steam Workshop.

## Reward and skill point reference

- When players choose both money and XP, each pays 50% of its single-reward rate. Eligible offline travel time earns 20% of the online rate.
- Each piece of furniture contributes skill points according to its LPS rarity value. Common (`普通`) gives 2 points, rare (`稀有`) gives 4, and very rare (`罕见`) gives 8.

If your plugin includes a cheat, call `MW.HashCheckOff();` before it takes effect. Disabling save verification switches stock trading to local mode.
