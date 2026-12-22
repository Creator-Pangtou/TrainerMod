# 驯兽师 TrainerMod

《杀戮尖塔 2》角色模组。驯兽师初始拥有狼，首次击败普通敌人、精英、Boss 后各招募一只野兽。最多上阵三只，休息处免费编队，骨哨开场唤醒上阵成员。玩法和卡牌见[设计稿](docs/cards_trainer.md)。

每只野兽固定拥有一个指令栏，本能跨回合保留。默认每消耗 3 点本能行动一次，特训后只需 2 点。回合末的行动在弃牌前结算。骨哨负责召唤和编队，鹰与条件反射响应成功触发的牌。当前实现 47 张角色牌，另有 10 张野兽选择牌。

## 构建独立版

当前本地测试环境为 Windows、游戏 v0.115.0、BaseLib 3.4.10、.NET 10 SDK（目标框架 net9.0）、Godot 4.5.1 .NET 和 PowerShell 7。请先安装游戏与 BaseLib。将示例中的路径替换为本机路径，在仓库根目录运行以下命令。

```powershell
./standalone/Build.ps1 -GameData 'D:/SteamLibrary/steamapps/common/Slay the Spire 2/data_sts2_windows_x86_64' -BaseLibDir 'D:/SteamLibrary/steamapps/workshop/content/2868840/3737335127/BaseLib' -Godot 'D:/Godot/Godot_v4.5.1-stable_mono_win64_console.exe'
```

脚本编译 DLL、打包 PCK，并在空项目中验证卡图、选人背景、角色图标和能量界面。成功后将 `dist/TrainerMod` 整个目录复制到游戏的 `mods` 下。构建脚本不会改动游戏安装目录。

已接入 24 张卡图、选人背景、角色图标和能量界面美术，其余卡牌缺图时使用游戏内占位资源。独立版 0.1.10 支持在战后招募和休息处编队时查看野兽动画、稀有度与特性。已接入驯兽师及十只野兽的待机、攻击、施法、受击和死亡动画。地面野兽按召唤顺序填入左侧、右侧近位和右侧远位，离场后优先补最左空位。鹰和缝合兽共享独立空中站位，同时在场时左右分列，死亡落至驯兽师脚下的地面高度。指令的施加、执行与重放不算出牌。尚未完成实机和联机验证。

## 其他构建入口

- 根目录的 `TrainerMod.csproj` 保留旧版 0.107.1 纯 DLL 构建，默认会复制到游戏目录。军团版本仅以独立版为构建和验证目标，请使用上面的独立版脚本。
- [中古尖塔合编预检](INTEGRATION.md) 需要同级的 StS2Mod-beta 源码。已包含驯兽师的合编版与独立版不能同时启用。
