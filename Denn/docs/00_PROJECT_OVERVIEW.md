# IntraZenn Project Overview

## 目的
社内向けのZenn風ナレッジ共有アプリを作る。

## 技術
- C# / .NET 8
- Blazor Web App（Interactive Server）
- SQL Server 2022
- Entity Framework Core
- Markdig

## 方針
- Code FirstでDBを管理する
- 手動SQLでテーブルを作らない
- EF Core Migrationでスキーマ更新する
- DBアクセスはIDbContextFactoryを使う
- まずは認証なし、後でWindows認証/AD連携を検討する