# ValleyCore-ARM

在 ARM 设备上原生运行的《星露谷物语》联机专用服务器。

基于 [ValleyCore](https://github.com/a9ix/ValleyCore) 1.6.15g 的 ARM64 程序，让**正版游戏本体直接在 ARM 设备上当房主**跑联机服务器——不是反编译的模拟服务端，玩法与原版游戏一致：节日、过夜存档、村民日程、后期区域都在。

已在瑞芯微 RK3568（3.9GB 内存）的飞牛 fnOS NAS 上长期实测运行。

## 本仓库包含什么、不包含什么

- ✅ 包含：部署用的 Docker 配置、启动脚本、真休眠看守、自编补件库的全部源码。
- ❌ **不包含游戏文件与存档**。游戏是商业作品，本仓库不分发任何游戏本体文件；部署者需自备正版游戏文件放入 `game/` 目录（见下文），存档放在 `saves/`，这两个目录已被 `.gitignore` 排除。

## 它是怎么拼起来的

游戏官方只有 x86 版，这个项目补齐了在 ARM 上跑通所缺的件：

- ValleyCore 1.6.15g 的 ARM64 apphost + SMAPI 覆盖层；
-.NET 6 ARM64 运行时（从 NuGet 官方包提取）；
- 官方游戏包里缺失的 5 个程序集，用游戏元数据审计接口后逐个手写实现/替身，源码在 `build/`：
- `BmFont.dll`（真实现：BMFont XML 字体解析）
- `System.Data.HashFunction.xxHash.dll`（真实现：xxHash32/64）及接口
- `TextCopy.dll`（剪贴板桩）
- `GalaxyCSharp.dll`（GOG SDK 桩）
- `SkiaSharp.dll`（桩——仅游戏内「拍摄全图截图」功能用到它，故该功能在本服务器上不可用）
- Steamworks.NET 官方程序集做了 1 字节架构标记修正以便在 ARM 上加载（无 Steam 客户端时以离线/LAN 模式运行，属预期行为）。

> 新增任何 dll 到 `game/` 后，必须同时登记进 `Stardew Valley.deps.json` 与 `StardewModdingAPI.deps.json`，否则不会被加载。

## 部署概要

> 第一次部署请直接看分步教程：[首次部署与创建农场教程](docs/TUTORIAL.md)——从组装游戏目录、开画面建农场，到设置自动托管、开启真休眠，一步不落。

前置：ARM64 Linux + Docker；一份正版游戏文件（1.6.15）；ValleyCore 1.6.15g 发布包。

1. 把正版游戏文件放入 `game/`，按上节说明补齐运行时与补件库（`build/assemble.sh` 是当年组装游戏目录的脚本，可参考其中的文件清单；脚本内的路径是示例值，按你的实际目录改）。
2. 改 `docker-compose.yml` 里的 `VNC_PASSWORD` 为你自己的密码（仅开启画面栈时用到）。
3. 启动：`./up.sh`（等价于在本目录执行 `docker compose up -d`；脚本把 Docker 的 HOME 指到项目内的 `.dockerhome`，避免某些 NAS 系统上默认目录无权限的问题）。
4. 首次开农场：把 compose 里的 `DISPLAY_STACK` 改为 `on` 重启容器，用 VNC（5901）或网页画面（5801）进游戏手动建农场；之后在 AutoLoadGame 模组配置里填存档名并开启 `LoadIntoMultiplayer`，容器重启即可零点击自动回到托管。
5. 玩家加入：游戏内「合作 → 加入 → 加入局域网游戏」，填服务器地址加端口 `24644`。

## 端口

| 端口 | 用途 |
| --- | --- |
| 24644/udp | 游戏联机（宿主机端口，容器内 24642） |
| 5901/tcp | VNC 远程画面 |
| 5801/tcp | noVNC 网页画面（`/vnc.html`） |

## 画面栈（VNC）默认关闭

游戏无画面时也在内存里按 60 帧软渲染，画面栈（Xvfb + x11vnc + noVNC）只在需要看屏幕/操作时才值得开。`docker-compose.yml` 里 `DISPLAY_STACK=off` 为默认；改成 `on` 后 `docker compose up -d` 重建容器即可开启（游戏会随之重启并自动恢复托管，约几分钟）。

## 真休眠（hibernate/）

游戏空转时 CPU 占用很高（软渲染满帧）。`hibernate/` 是一个独立的小看守容器 `vc-watchdog`（约几 MB 内存）：

- 每 20 秒读 Always On Server 的 `ConnectionsCount.txt` 判在线人数，**0 人持续满 10 分钟**就 `docker pause` 冻结游戏容器，CPU 降到 0%（内存仍保留，换取唤醒速度）；
- 冻结期间用 tcpdump 盯发往 UDP 24644 的包，**一有外部连接敲门就 `docker unpause`** 解冻，游戏从冻结点继续，不用重载存档；冻住期间发来的包会被系统暂存，解冻后照样送达；
- 安全阀：在 `hibernate/` 放一个 `DISABLED` 文件，看守即停手；所有冻结/解冻动作记录在 `hibernate/watchdog.log`（含唤醒包来源地址）。

启动看守：`cd hibernate && docker compose up -d`。看守与游戏容器互不依赖，看守挂了不影响游戏运行。

> 唤醒判定只认「真的抓到了包」（抓包输出文件非空），不信抓包进程的退出码——旧版曾因被杀掉的抓包进程退出码为 0 而把每次冻结都误判成敲门、42 秒自醒，已重写修复，细节写在 `watchdog.sh` 的注释里。

## 已知边界

- 无 Steam/GOG 邀请码，只能用 IP 直连加入；
- 游戏内「拍摄地图全图截图」不可用（SkiaSharp 为桩实现）；
- 渲染为 CPU 软渲染（这类小主机通常没有可用的显示驱动给容器），2 核左右占用是常态——这正是真休眠存在的理由；
- VNC/网页画面仅建议在局域网或可信网络内使用，不要裸露到公网。

## 目录结构

```
.
├── docker-compose.yml # 游戏容器定义
├── Dockerfile
├── entrypoint.sh # 容器入口（画面栈开关 + 启动 SMAPI）
├── up.sh # 一键启动
├── game/ # 正版游戏文件（不入库）
├── saves/ # 存档（不入库）
├── hibernate/ # 真休眠看守 vc-watchdog
├── build/ # 自编补件库源码与当年搭建/审计脚本（路径为示例值）
└── docs/ # 教程文档（TUTORIAL.md：首次部署与创建农场）
```
