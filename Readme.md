# DiscordChatExporter

[![Status](https://img.shields.io/badge/status-maintenance-ffd700.svg)](https://github.com/nukecat/.github/blob/prime/docs/project-status.md)
[![Build](https://img.shields.io/github/actions/workflow/status/nukecat/DiscordChatExporter/main.yml?branch=prime)](https://github.com/nukecat/DiscordChatExporter/actions)
[![Release](https://img.shields.io/github/release/nukecat/DiscordChatExporter.svg)](https://github.com/nukecat/DiscordChatExporter/releases)
[![Downloads](https://img.shields.io/github/downloads/nukecat/DiscordChatExporter/total.svg)](https://github.com/nukecat/DiscordChatExporter/releases)

<p align="center">
    <img src="favicon.png" alt="Icon" />
</p>

Fork of **DiscordChatExporter**, without protestware stuff and with russian language.

**DiscordChatExporter** is an application that can be used to export message history from any [Discord](https://discord.com) channel to a file.
It works with direct messages, group messages, and server channels, and supports Discord's dialect of markdown as well as most other rich media features.

> [!WARNING]
> While **DiscordChatExporter** allows it, automating user accounts is against Discord TOS and may result in you getting banned.
> If possible, use a bot to export chat logs from accessible channels.

**See also**:
- 📦 [mlomb/chat-analytics](https://github.com/mlomb/chat-analytics) — solution for analyzing chat patterns of Discord users, using exports produced by **DiscordChatExporter**
- 📦 [slatinsky/DiscordChatExporter-frontend](https://github.com/slatinsky/DiscordChatExporter-frontend) — convenient viewer for exports produced by **DiscordChatExporter**

## Download

- **Graphical user interface** (desktop app):
  - 🟢 **[Stable release](https://github.com/nukecat/DiscordChatExporter/releases/latest)**: look for `DiscordChatExporter.*.zip`
  - 🟠 [CI build](https://github.com/nukecat/DiscordChatExporter/actions/workflows/main.yml): look for `DiscordChatExporter.*.zip`
- **Command-line interface** (terminal app):
  - 🟢 **[Stable release](https://github.com/nukecat/DiscordChatExporter/releases/latest)**: look for `DiscordChatExporter.Cli.*.zip`
  - 🟠 [CI build](https://github.com/nukecat/DiscordChatExporter/actions/workflows/main.yml): look for `DiscordChatExporter.Cli.*.zip`

> [!NOTE]
> Community-maintained packages are published independently from this repository and may not always be up to date with the latest release.

> [!NOTE]
> If you're unsure which build is right for your system, consult with [this page](https://useragent.cc) to determine your OS and CPU architecture.

## Features

- Cross-platform graphical and command-line interfaces
- Authentication via either a user or a bot token
- Multiple output formats: HTML (dark/light), TXT, CSV, JSON
- Support for markdown, attachments, embeds, emoji, and other rich media features
- File partitioning, date ranges, message filtering, and other export options
- Self-contained exports that can be viewed offline

## Screenshots

| Application | Output |
| :---: | :---: |
| ![Application](.assets/list.png) | ![Output](.assets/output.png) |
