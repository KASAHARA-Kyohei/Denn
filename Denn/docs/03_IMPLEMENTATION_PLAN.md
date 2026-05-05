# Implementation Plan

## M0: プロジェクト初期化
- Blazor Web Appを確認
- SQL Server接続文字列をappsettings.jsonに追加
- EF Core SQL Serverを追加
- Markdigを追加

## M1: EF Core
- AppDbContext作成
- Entity作成
- ArticleStatus enum作成
- Migration作成
- Database update実行

## M2: 記事CRUD
- 記事一覧
- 記事詳細
- 記事作成
- 記事編集
- 記事削除

## M3: Markdown
- MarkdigでMarkdownをHTML変換
- 詳細画面でHTML表示
- 作成/編集画面でプレビュー

## M4: タグ
- タグ入力
- ArticleTag保存
- タグ別一覧

## M5: 検索
- タイトル・本文LIKE検索