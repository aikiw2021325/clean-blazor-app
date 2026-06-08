# 永続化は Cosmos DB ではなく EF Core + PostgreSQL を用いる

clean-architecture-guide は Azure Cosmos DB SDK を前提とし、各操作が即時永続化されるため `SaveChangesAsync` パターンは不要としている。しかし本プロジェクトは既存の共有 PostgreSQL(localhost:15432, hanbai DB)を利用する要件のため、Infrastructure 層の永続化を EF Core (Npgsql) + Code-first マイグレーションで実装する。

ガイドのレイヤリング原則(Domain / Application / Infrastructure の3層、UseCase 経由のアクセス、Web は UseCase + DTO のみ参照、リポジトリ抽象を Application に置く)はそのまま踏襲する。Cosmos 固有の部分のみを置き換える: `CosmosContainers` → `DbContext`、即時永続化 → リポジトリ + `SaveChangesAsync`(必要に応じて `IUnitOfWork` でトランザクション境界を抽象化)。

## Status

accepted

## Considered Options

- **ガイドに完全準拠 (Cosmos DB + Aspire)** — 却下。既存 Postgres を使う要件と、外部で稼働済みの DB という制約に合わない。
- **EF Core + PostgreSQL (採用)** — 既存インフラに適合し、リレーショナルな販売データ(受注ヘッダ/明細)に自然。

## Consequences

- ガイド記載の Cosmos 手順(`Microsoft.Azure.Cosmos` パッケージ追加、TransactionalBatch 等)は本プロジェクトでは読み替える。
- .NET Aspire は導入せず、`appsettings` の `ConnectionStrings:hanbai` から接続する標準 ASP.NET Core 構成とする。
