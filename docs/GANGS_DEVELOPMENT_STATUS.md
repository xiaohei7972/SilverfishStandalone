# GANGS 增量交付状态（未完成，未经 C# 编译）

基线：`26030ea832f647e716a9baf5eb28f57405558855`，目标分支 `feat/standalone-foundation`。使用上传的源码 ZIP（归档注释等于指定 SHA；无原始 Git 对象，因此不是独立的 Git 内容签名验证）及 `CardDefs.xml` build `256589`。未修改远端分支。

- 源码 ZIP SHA256：`8ef21ba95f1d39e452721ace398a92102cf4a80994d5164d42f79abc5454545a`
- CardDefs SHA256：`ac6a657a921ae441455daeddd3e2dfe1bb342b9d790b5578e6dba68475a8a0df`
- XML 实际筛选：`CARD_SET=25`，132 可收集（首项 CFM_039/40213，末项 CFM_672/41841）及 106 非收集，共 238 个条目。具体 DBF 编号以 `gadgetzan-coverage.tsv` 为准。

## 本增量内容

| 类型 | 数量与状态 |
| --- | --- |
| 可收集 | 104/132 带注册规则，其中新增 102；全部仍待编译/行为核验 |
| 非收集 | 19 带注册规则，31 独立附魔草稿，5 未注册骨架，51 缺失 |
| 可收集剩余 | 28 张未注册 |
| C# 回归 | 11 个新增参数化/普通测试用例（含前置补丁），未执行 |

清单按 DBF ID 升序，分别标明静态注册、附魔待审查、缺失与骨架状态。未认定任何缺失条目为客户端专用；未逐项建立排除证据。注册不等同于正确模拟。保留已有迁移原始记录，手工修正的规则仍需复核。

新增机制草稿：随机手牌随从增益、属性附魔入场与存档，三职业发现过滤及敌方牌库发现、宇宙条件/英雄技能费用、真实全额治疗、部分伤害筛选和亡语攻击力快照、动态青玉身材与每玩家计数、实体印刷属性覆盖及部分复制/复活路径、牌库触发及原实体召唤、攻击后武器触发。新增青玉、帕奇斯、脏鼠、魅影歹徒及多张其他卡牌 Sim 草稿。已有前置补丁的历史说明见 `GANGS_FOUNDATION_PARTIAL.md`，其统计不代表此次状态。

## 规则依据与限制

1. 印刷属性及四行注释：本次用户上传的 build 256589 `CardDefs.xml`。使用此构建而非早期 2016 卡面，例如青玉闪电 3 伤害、强效治疗药水额外抽牌、法力晶簇过量治疗。动态描述保留原模板及显示备用文本。现有卡库编译文件仍沿用基线，不另行生成全库。
2. [暴雪 2016-11-29 加基森更新公告](https://hearthstone.blizzard.com/en-gb/news/20382066/hearthstone-update-november-29-2016-11-29-2016) 为三职业家族的历史依据；具体职业过滤、现代卡池排除规则仍需同版本日志验证。
3. [Jade Golem](https://hearthstone.wiki.gg/wiki/Jade_Golem) 为渐增机制的社区资料，当前实现假设尺寸上限 30、满场召唤尝试仍推进计数；按 XML 的四个模板 1/4/7/20 建立实体动态印刷属性。模板选择、生成失败和跨区域复制、随机变形/牌库判重中同模板不同身材均须进一步验证，不能把草稿视为最终规则。
4. [Advanced rulebook](https://hearthstone.wiki.gg/wiki/Advanced_rulebook) 是触发时机的社区参考；牌库触发现放在完成出牌的普通触发之后，攻击后武器触发位于战斗伤害后、扣除耐久前，精确相对顺序须用同版本日志确认。脏鼠沿用对手手牌原实体召唤，非出牌。
5. [Kazakus](https://hearthstone.wiki.gg/wiki/Kazakus) 是多阶段选择参考；本增量**没有实现**完整的三阶段选材、组合药水、跨存档续跑。药水模板和材料不可因仅含显示文本便自动归为无功能。

未找到目标构建真实对局日志，以上历史/社区资料不代表已验证的 256589 结算依据。包括全部 106 个非收集条目的功能性排除理由仍待补齐。

## 尚未注册的可收集牌（DBF 顺序）

CFM_025, CFM_616, CFM_617, CFM_619, CFM_621, CFM_620, CFM_634, CFM_643, CFM_095, CFM_752, CFM_755, CFM_756, CFM_759, CFM_760, CFM_800, CFM_806, CFM_328, CFM_333, CFM_699, CFM_697, CFM_696, CFM_342, CFM_344, CFM_781, CFM_652, CFM_670, CFM_671, CFM_672。

## 实测与待执行

| 检查 | 实际结果 |
| --- | --- |
| XML 数量、首末 Card ID、排序 | 通过，132+106 |
| `python tools/sim_comments.py --check` | 2811 个 Sim 通过（注释格式，不是效果） |
| `python tools/test_audit_gadgetzan.py` | 3/3 通过 |
| `python tools/test_sim_comments.py` | 2/2 通过 |
| `python -m py_compile tools/smoke_gadgetzan.py` | 通过，CLI 脚本语法检查 |
| `dotnet --info` | command not found；SDK 获取也受网络限制 |
| `dotnet test SilverfishStandalone.sln -c Release` | 未执行 |
| `tools/migrate_play_requirements.py ... --check` | 无完整旧版源码目录，无法执行完整迁移核对 |
| `tools/smoke_gadgetzan.py` | 已增加 132 卡固定场景单次出牌工具；本机缺 Release DLL，未实际跑任何卡 |
| `git diff --cached --check` | 通过 |

在 .NET 8 环境与完整旧版 Silverfish 源码目录中运行：

```powershell
python -X utf8 tools/sim_comments.py --check
python -X utf8 tools/test_sim_comments.py
python -X utf8 tools/test_audit_gadgetzan.py
python -X utf8 tools/migrate_play_requirements.py "D:/path/legacy/Silverfish" --check
dotnet test SilverfishStandalone.sln -c Release --nologo
dotnet build src/Silverfish.Cli/Silverfish.Cli.csproj -c Release
python -X utf8 tools/smoke_gadgetzan.py "D:/path/CardDefs.xml" artifacts/gadgetzan-smoke.tsv
```

最后一条输出目录须先创建。固定场景冒烟只尝试首个合法动作，不覆盖全部目标、选择和触发；无合法动作、待决选择、错误均标记为需复核，不算通过。此增量不能直接作为已完成扩展包合并，后续先修复 Release 编译/注册校验并补齐行为，再完成剩余卡和非收集审计。README 保留 GANGS 为当前未完成包；后续为勇闯安戈洛（UNG）。
