# Data Model

## Article
- Id: int
- Title: string, required, max 200
- Slug: string, required, max 250
- BodyMarkdown: string, required
- Status: ArticleStatus
- CreatedAt: DateTime
- UpdatedAt: DateTime
- PublishedAt: DateTime?

## Tag
- Id: int
- Name: string, required, max 50

## ArticleTag
- ArticleId: int
- TagId: int

## ArticleStatus
- Draft
- Published
- Archived

## ルール
- Article と Tag は多対多
- Slugはタイトルから自動生成
- PublishedAtは公開時にセット
- 一覧にはPublishedのみ表示
- 編集画面ではDraftも扱う