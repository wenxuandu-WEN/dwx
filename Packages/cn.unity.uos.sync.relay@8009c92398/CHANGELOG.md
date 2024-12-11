# Sync Relay SDK CHANGELOG

All notable changes to for Sync Relay SDK will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/[1.0.0/) and this project adheres to [Semantic Versioning](https://semver.org/spec/v-0.0.html).

## [1.1.5] - 2024-10-31
### Fixed
- 修复 Mirror Transport 在调用 StopHost 时，可能重复关闭传输层的问题 

## [1.1.4] - 2024-10-29
### Fixed
- 修复示例项目导入问题

## [1.1.3] - 2024-10-12
### Changed
- 修改部分 Lobby API 相关的日志等级

## [1.1.2] - 2024-09-24
### Fixed
- 移除自带的Websocket package

## [1.1.1] - 2024-09-12
### Changed
- RelayTransportMirror，新增心跳超时配置项
- 修改部分与Lobby交互的字段

### Fixed
- 优化示例项目逻辑

## [1.1.0] - 2024-09-10
### Changed
- 增加 Sync Relay Netcode 示例项目
- 添加部分日志

## [1.0.38]
- 移除Inspector UI上可配置的Uos App相关信息
- 在Netcode框架下，保持UTP的断连超时时间和Relay的心跳超时时间一致

## [1.0.37]
- LobbyService新增AsyncQueryRoomByRoomName接口，支持根据房间名搜索房间信息（房间名若有重复，仅返回一个）

## [1.0.36]
- 统一 API Endpoints 地址

## [1.0.35]
- netcode transport断线重连功能支持KCP协议

## [1.0.34]
- netcode transport支持短期内的断线重连功能（UTP协议）Inspector页面上勾选Auto Reconnect）

## [1.0.33]
- 支持Unity Transport -0及以上版本
- LobbyService的UpdateRoom接口，支持更新MaxPlayers属性（新值不能低于当前在线玩家数）

## [1.0.32]
- 优化Rtt相关功能的实现
- 优化SDK对Unity Transport -0及以上版本Package的兼容性（暂不支持用-0或以上版本的UTP进行通信）

## [1.0.31]
- 优化Fishnet Transport在调用StopConnection时的状态重置逻辑
- 优化Netcode Transport在通过DisconnectRemoteClient方式断开玩家后的回调逻辑

## [1.0.30]
- RelayTransportNetcode新增配置DebugMode，用于决定是否显示调试相关信息
- RelayTransportNetcode新增配置UtpQueueCapacity，用于自定义UTP协议的收发队列长度

## [1.0.29]
- 添加一些Development模式的日志，会在Editor或Development Build下打印
- 更新Lobby域名

## [1.0.28]
- 新增通过RoomCode查询房间接口，LobbyService.AsyncQueryRoomByRoomCode
- 新增UpdateRoomEvent，用于维持本地房间的Status和Visibility属性和服务器一致

## [1.0.27]
- 新增更新房间属性接口 LobbyService.AsyncUpdateRoom，目前仅支持更新Visibility和JoinCode

## [1.0.26]
- 修复调用快速加入房间接口时，未屏蔽私人房间的问题

## [1.0.25]
- 查询房间接口的返回值 QueryRoomResponse，添加 PlayerCount 字段表示当前的房间人数

## [1.0.24]
- 新增查询房间（符合特定状态）接口，LobbyService.AsyncQueryRoomUntilReady，主要用于和Matchmaking对接，匹配成功后调用该接口加入房间

## [1.0.23]
- 删除 UNITY_UOS_COMMON 条件编译

## [1.0.22]
- 移除 Google.Protobuf.dll，使用 UOS Launcher 中的 Google.Protobuf.dll

## [1.0.21]
- LobbyService相关接口，返回值新增ErrorMessage字段，用于显示具体的报错信息
- 新增快速加入接口，LobbyService.QuickJoinRoom()

## [1.0.20]
- 新增 SetInitHeartbeatTimeout 接口，用于设置初次加入房间时的心跳超时阈值

## [1.0.19]
- 与 UOS Launcher 关联，UOS AppID 等信息一次填写，多处使用，简化 SDK 使用

## [1.0.18]
- 修复了Mirror Transport在WebGL下的兼容性

## [1.0.17]
- 更新API认证相关信息

## [1.0.16]
- 添加对 CreateRoomRequest 的 OwnerId 字段检测，此字段为必填项
- 完善SDK的版本标识
- Netcode Transport 在被动关闭时发出 LeaveRoomRequest
