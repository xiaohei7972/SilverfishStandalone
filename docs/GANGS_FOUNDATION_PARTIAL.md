# 加基森前置补丁（未完成）

基线：`26030ea832f647e716a9baf5eb28f57405558855` 用户提供的 GitHub 源码 ZIP。
目标：CardDefs build 256589 / CARD_SET 25。

本补丁只增加公共机制及验收工具，不宣称任何新单卡实现完成。基线有 33 个加基森 Sim（包括 2 个注册的普通 Sim、30 个未注册普通 Sim 和 1 个附魔）。原始 CardDefs.xml 不在 ZIP 中，现有 Generated.g.cs 没有 DBF ID、CARD_SET 和本地化文本。不能据此按目标构建完整审计或编写新卡。

## 修改

- `StatTarget.RandomFriendlyHandMinion`：追加枚举成员（保留旧数值）；按当前操控方的手牌和实体过滤条件选择一个随从，使用原有随机分支机制。无候选时不消耗随机数。沿用现有手牌属性附魔及入场重算路径；手牌附魔事件补录附魔 ID。
- `GameSimulationTests.GadgetzanFoundation.cs`：增加 6 个 xUnit 用例（2 Fact + 2 Theory 各两种参数），分别覆盖随机手牌增益分支、非法目标、无候选、存档后入场、对手手牌召唤（含满场、不发动战吼）、当前牌库无重复判断。使用合成卡，不注册新单卡。
- `tools/audit_gadgetzan.py`：从 XML 读取构建、CARD_SET、DBF ID、COLLECTIBLE、类型和双语文本，要求精确匹配 132 + 106 及指定首末项，输出 DBF ID 升序 TSV；扫描注册状态、目录和注释。功能性审计必须人工逐项补全，脚本不把注册当作完成，也不会自动判定非收集条目为客户端专用。
- `tools/test_audit_gadgetzan.py`：使用合成 XML 验证严格数量、排序、构建号及注册状态不等于行为覆盖。

## 实际测试结果

| 命令 | 结果 |
|---|---|
| `python -X utf8 tools/test_audit_gadgetzan.py` | 3/3 通过（合成 XML） |
| `python -X utf8 tools/sim_comments.py --check` | 2683 个 Sim 通过 |
| `python -X utf8 tools/test_sim_comments.py` | 2/2 通过 |
| `git diff --check` | 通过 |
| `dotnet --info` | 失败：命令不存在 |
| `dotnet test SilverfishStandalone.sln -c Release` | 未执行（无 .NET SDK） |
| `python -X utf8 tools/migrate_play_requirements.py <legacy Silverfish> --check` | 未执行（缺完整旧版目录和 XML） |
| `python -X utf8 tools/audit_gadgetzan.py <CardDefs.xml> <output.tsv>` | 未执行（缺原始 XML） |
| 132 张 CLI 出牌冒烟检查 | 未编写/未执行 |

## 运行命令

```powershell
python -X utf8 tools/audit_gadgetzan.py "D:/path/CardDefs.xml" docs/gadgetzan-coverage.tsv
python -X utf8 tools/test_audit_gadgetzan.py
python -X utf8 tools/sim_comments.py --check
python -X utf8 tools/test_sim_comments.py
python -X utf8 tools/migrate_play_requirements.py "D:/path/legacy/Silverfish" --check
dotnet test SilverfishStandalone.sln -c Release --nologo
```

## 剩余阻塞及范围

- 需要完整、未裁剪的 256589 CardDefs.xml（包含全部系列及双语文本）；同构建 JSON 可用于单卡核对，但当前迁移脚本和新增清单脚本需要 XML。
- 迁移检查需要旧版 Silverfish 目录，其中 `cards` 为旧版 Sim，`data/CardDefs.xml` 为原始卡库。
- 新增 C# 公共机制和测试均未编译/执行，不能视为通过。手牌复制、玉莲计数、三职业卡池、卡扎库斯选择、帕奇斯触发及实际单卡尚未新增实现。
- README 的扩展包完成数不变，下一扩展包仍为 GANGS。
