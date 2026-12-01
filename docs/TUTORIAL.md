# 首次部署与创建农场教程

从零开始：把服务器跑起来、在画面里亲手建好房主的农场、再让它做到重启零点击自动托管。以下步骤均在 RK3568（飞牛 fnOS，Debian 12）上实测走通。

## 前提

- 一台 ARM64 Linux 设备，装好 Docker 与 Docker Compose；
- 一份**正版**《星露谷物语》1.6.15 游戏文件（从你自己购买的游戏安装目录取得）；
- [ValleyCore](https://github.com/a9ix/ValleyCore) 1.6.15g 发布包；
- 给容器留出约 2GB 内存、2 核 CPU（`docker-compose.yml` 默认 `mem_limit: 2g`、`cpus: 2.0`）。

## 第一步：组装 `game/` 目录

把游戏文件放进 `game/`，然后依次补齐 ARM 上缺的件：

1. 叠加 ValleyCore 1.6.15g 的 ARM64 apphost 与 SMAPI 覆盖层；
2. 放进 .NET 6 ARM64 运行时：从 NuGet 官方包 `Microsoft.NETCore.App.Runtime.linux-arm64`（6.0.36）提取。**只取 `runtimes/linux-arm64/native/` 里的原生库**，不要整包覆盖——整包里的 `libclrjit.so` 是交叉编译版，覆盖上去游戏起不来；
3. 补 5 个游戏包里缺失的程序集，源码在 `build/`，编译后放进 `game/`：
   - `BmFont.dll`（真实现）、`System.Data.HashFunction.xxHash.dll` 及接口（真实现）、`TextCopy.dll`（桩）、`GalaxyCSharp.dll`（桩）、`SkiaSharp.dll`（桩）；
4. `Steamworks.NET.dll` 做 1 字节架构标记修正（PE 头 machine 字段 AMD64 → ARM64），否则在 ARM 上加载不了；
5. 放好两个 `deps.json`（`Stardew Valley.deps.json`、`StardewModdingAPI.deps.json`）与各自的 `runtimeconfig.json`（用 self-contained 的 `includedFrameworks` 写法）。

> **铁规矩**：往 `game/` 里新增任何 dll，必须同时登记进上面两个 `deps.json`，否则运行时根本不会加载它。`build/assemble.sh` 是组装时的脚本，里面的文件清单可以对照着核，路径按你自己的目录改。

## 第二步：配置并首次启动

1. 改 `docker-compose.yml` 里的 `VNC_PASSWORD` 为你自己的密码；
2. 启动：

   ```bash
   ./up.sh        # 等价于 docker compose up -d，脚本已处理好 Docker 的 HOME 目录
   ```

3. 看日志确认游戏进程起来了。日志里出现 Steam 连接失败、`steam_api` 报错是**正常现象**：设备上没有 Steam 客户端，游戏会以离线/LAN 模式运行，联机不受影响。

## 第三步：打开画面

建农场要在游戏画面里点，所以先把画面栈打开：

1. 把 `docker-compose.yml` 里的 `DISPLAY_STACK` 改为 `on`；
2. `docker compose up -d` 重建容器（游戏会重启，等几分钟）；
3. 浏览器打开 `http://<设备IP>:5801/vnc.html`，输入刚才设的 VNC 密码，就能看到游戏画面（也可以用 VNC 客户端连 5901 端口）。

> 画面只在建农场、排查问题时需要，平时关着省资源（见第六步）。

## 第四步：在画面里创建农场（房主世界）

1. 游戏主菜单点 **合作 → 主持 → 创建新农场**；
2. 填写房主角色与农场信息：
   - 角色名、农场名、最喜欢的东西（随意，显示用）；
   - 农场类型：新手建议**标准农场**；
   - **小屋数量**：打算几个人一起玩就建几间（每多一位玩家要一间小屋），布局选「附近」方便互相串门；
   - 利润边际选正常，钱包按需选共享或独立；
   - 可以勾选「跳过开场动画」；
3. 确认创建，等游戏载入，房主站在农场小屋前，世界就建好了。此时先别急着关画面，下一步要用存档名。

## 第五步：设置自动托管（重启零点击恢复）

1. 找到存档文件夹名：看 `saves/` 目录下形如 `<名字>_<一串数字>` 的文件夹，那就是刚才建的农场；
2. 编辑 AutoLoadGame 的配置 `game/Mods/AutoLoadGame/config.json`：
   - `LastFileLoaded`：填上面的存档文件夹名；
   - `LoadIntoMultiplayer`：`true`；
   - `ForgetLastFileOnTitle`：`false`；
3. 确认 `game/Mods/` 里 Always On Server 已启用（它负责无人时自动暂停、有玩家时接待加入）；
4. 重启容器验证：`docker compose restart` 后**什么都不点**，等几分钟看 SMAPI 日志（`saves/ErrorLogs/SMAPI-latest.txt`），出现 `Starting LAN server` 和 `Auto Mode On` 字样，就是自动托管成功了。以后每次重启都会自己回到这个状态。

## 第六步：关掉画面栈

把 `DISPLAY_STACK` 改回 `off`，再 `docker compose up -d`。游戏会在无画面状态下继续托管，CPU 占用略降。

## 第七步：玩家加入

玩家在游戏里点 **合作 → 加入 → 加入局域网游戏**，输入 `<设备IP>:24644` 即可（局域网地址、Tailscale 地址、内网穿透地址都可以）。

> 本方案没有 Steam/GOG 邀请码，只能这样输地址直连。

## 第八步（可选）：开启真休眠

没人玩时游戏仍在满帧软渲染、CPU 占用约 200%。开启看守后，无人满 10 分钟自动冻结（CPU 0%），有人连接自动解冻：

```bash
cd hibernate && docker compose up -d
```

- 停用看守：在 `hibernate/` 里放一个 `DISABLED` 文件；
- 冻结/解冻记录在 `hibernate/watchdog.log`，含每次唤醒的来源地址；
- 原理与注意事项见主 README 的「真休眠」一节。

## 常见问题

- **画面打不开/黑屏**：先确认 `DISPLAY_STACK=on` 且容器已重建；本项目的 entrypoint 已处理 Xvfb 残留锁导致的起不来问题，若仍黑屏看容器日志里 x11vnc 是否报错。
- **日志里一堆 Steam 报错**：正常，离线/LAN 模式，不影响联机。
- **朋友搜不到我的房间**：本方案不用游戏大厅，必须用「加入局域网游戏」输 IP 和端口。
- **游戏内「拍摄地图全图」用不了**：`SkiaSharp.dll` 是桩实现，该功能不可用，其余玩法不受影响。
- **CPU 一直很高**：软渲染的固有成本，开第八步的真休眠解决空闲占用。
