# モジュール間は ID 参照のみとし DbContext を分離する

販売管理を Product / Customer / SalesOrder の3モジュールに分割するにあたり、各モジュールは独立した `DbContext` と EF Core マイグレーションを持つ。モジュール間の関連(受注 → 顧客、受注明細 → 商品)は値としての ID(`customerId`, `productId`)で参照し、DB レベルの跨ぎ外部キー(FK)は張らない。存在チェックなどの整合性は Application 層(UseCase)で担保する。

受注明細は単価・商品名をスナップショットとして保持する([[CONTEXT.md]] 参照)ため、商品マスタへの実 FK がなくても表示・金額計算は自己完結する。

## Status

accepted

## Considered Options

- **単一 DbContext + 跨ぎ FK** — 却下。DB レベルで整合性が保証されシンプルだが、モジュール独立性が崩れ、将来モジュールを別サービスへ切り出す余地を失う。
- **DbContext 分離 + ID 参照のみ (採用)** — モジュラモノリスの境界原則に忠実。スナップショット採用と整合する。

## Consequences

- 参照整合性は DB ではなく UseCase の責務になる(例: 受注作成時に customerId/productId の存在を検証)。
- マイグレーションはモジュールごとに分かれるため、同一 hanbai DB 内でスキーマ(またはテーブル接頭辞)をモジュール単位で分けて管理する。
