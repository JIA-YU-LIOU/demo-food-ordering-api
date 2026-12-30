# Food Ordering API

以 ASP.NET Core 9 建立的餐飲點餐後端，提供菜單、帳號驗證、訂單與餐點評分 API。使用 SQL Server、EF Core、ASP.NET Core Identity 與 JWT Bearer。

搭配 [Vue 3 前端](https://github.com/JIA-YU-LIOU/demo-food-ordering-web) 使用，API 啟動後可透過 Scalar 瀏覽端點。

## 功能

- 公開查詢菜單與平均評分。
- 註冊顧客帳號、登入並取得七天有效的 JWT。
- 管理員新增、更新、刪除餐點，支援 JPG、PNG、WebP 圖片，上限 5 MB。
- 顧客建立及查詢自己的訂單，管理員可查詢全部訂單並更新狀態。
- 顧客可為自己的訂單明細評分。訂單金額、品名與帳號由伺服器決定。
- EF Core 遷移建立資料表並匯入九筆示範餐點。

## 需求

- .NET 9 SDK
- SQL Server 或 SQL Server Express / LocalDB
- 可連線至 NuGet 的網路環境

## API

除公開端點外，請使用 `Authorization: Bearer <token>`。

| 方法   | 路徑                                | 權限  | 用途                             |
| ------ | ----------------------------------- | ----- | -------------------------------- |
| POST   | `/api/Auth/register`                | 公開  | 註冊                             |
| POST   | `/api/Auth/login`                   | 公開  | 登入                             |
| GET    | `/api/MenuItem`                     | 公開  | 查詢菜單                         |
| GET    | `/api/MenuItem/{id}`                | 公開  | 查詢餐點                         |
| POST   | `/api/MenuItem`                     | Admin | 新增餐點，表單上傳               |
| PUT    | `/api/MenuItem/{id}`                | Admin | 更新餐點，表單上傳               |
| DELETE | `/api/MenuItem/{id}`                | Admin | 刪除未被訂購的餐點               |
| GET    | `/api/OrderHeader`                  | 登入  | 查詢訂單，Admin 可用 userId 篩選 |
| GET    | `/api/OrderHeader/{orderId}`        | 登入  | 查詢訂單                         |
| POST   | `/api/OrderHeader`                  | 登入  | 建立訂單                         |
| PUT    | `/api/OrderHeader/{orderId}`        | 登入  | 更新取餐資訊或狀態               |
| PUT    | `/api/OrderDetail/{orderDetailsId}` | 登入  | 評分                             |
| GET    | `/api/AuthTest`                     | 登入  | 驗證身分                         |
| GET    | `/api/AuthTest/{someValue}`         | Admin | 驗證角色                         |
