# 驯兽师接入中古尖塔的预检

当前目标为 StS2Mod-beta。保留 TrainerMod 命名空间、TRAINERMOD- 键和自定义枚举字段名。独立版与合编版不能同时启用，否则会重复注册。未验证跨模组清单的旧存档迁移。

## 重跑

在工作区根目录使用 PowerShell 7，两个项目需要已完成 NuGet 还原并配置各自的 local.props。

```powershell
dotnet build TrainerMod/TrainerMod.csproj --no-restore "-p:ModsPath=$PWD/builds/trainer-test/"
./TrainerMod/Test-Integration.ps1
```

独立版使用 0.107.1 和 BaseLib 3.4.7。合编使用主项目当前的 0.111.0 和 BaseLib 3.4.9，定义 TRAINER_INTEGRATED，适配 FromCard、CardPlay.Player 和伤害来源参数。TrainerIntegration.targets 链接源码并排除独立入口，依赖 MainFile 逐类挂补丁。预检读取中英文文案，检查与主表的同名键，生成分析器用的临时合并表，再检查 DLL 内的角色、补丁和入口类型。输出在 builds/trainer-test，未导出 PCK，不能直接作为发布包。

## 正式接入前

- 主项目正常构建尚未启用驯兽师。正式纳入时沿用 targets 的源码排除项和条件常量，保持唯一入口。将七张表的增量合入主项目实际打包的各语言 JSON 后再移除运行时注入器与三个 Loc 补丁。预检临时表不可覆盖主项目原表。
- ThiefConfig 按程序集识别本模组角色，合编后默认能偷到驯兽师卡。检查角色开关、卡池过滤与其他角色拿到指令牌但没有野兽时的行为。
- 只有继承 TrainerCommandCard 并实现 ExecuteAsBeast 的卡牌可以交付。单独添加关键词不会让普通牌进入指令栏。
- 野兽与角色仍使用占位美术。新增中英文台词待作者确认。

## 实机验收

1. 关闭独立版，只启用合编版及其依赖。确认日志无补丁失败、选角只出现一次。中英文互切，检查指令、能力、野兽名及建筑师对话。
2. 确认打击不能交付，再把连爪分别拖到敌人、狼与指令槽。对敌正常攻击，交付只扣一次费用，野兽不受伤。检查狼回合开始执行、鹰重放一次后消耗、熊满槽替换、旧牌回手和亢奋叠加。
3. 检查连续战斗、退回菜单重开、野兽离场、无野兽角色选敌。联机双方分别交付和替换，核对牌堆、目标、掉血和战斗同步日志。
