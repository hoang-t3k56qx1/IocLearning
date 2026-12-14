# Lộ trình học Backend ASP.NET Core qua dự án IOC/ERP

> Mục tiêu: học Backend bằng cách xây dựng một hệ thống IOC/ERP thực tế
> dành cho doanh nghiệp/khu công nghiệp.\
> Thời lượng: 3--4 giờ/ngày, 5 buổi/tuần, dự kiến 12 tuần (60 buổi).\
> Công nghệ chính: C#, ASP.NET Core Web API, .NET 10 LTS.

------------------------------------------------------------------------

## 1. Bối cảnh và mục tiêu học tập

### Nền tảng hiện tại

-   Có khoảng 4 năm kinh nghiệm phát triển Flutter/Dart.
-   Đã quen với API, JSON, async/await, quản lý trạng thái, mô hình dữ
    liệu và tổ chức mã nguồn phía Mobile.
-   Chưa có kinh nghiệm Backend chuyên sâu.
-   Môi trường phát triển chính: macOS trên Apple Silicon.

### Mục tiêu sau khóa học

Có thể tự thiết kế, xây dựng, kiểm thử và triển khai một Backend đủ nền
tảng cho hệ thống IOC/ERP, bao gồm:

1.  Thiết kế RESTful API có cấu trúc và quy ước rõ ràng.
2.  Thiết kế cơ sở dữ liệu quan hệ, truy vấn SQL và tối ưu truy vấn.
3.  Xây dựng nghiệp vụ bằng ASP.NET Core và Entity Framework Core.
4.  Xác thực, phân quyền theo vai trò, quyền chức năng và phạm vi dữ
    liệu.
5.  Tổ chức dự án theo Clean Architecture ở mức phù hợp.
6.  Xây dựng dashboard, báo cáo, thông báo và tác vụ nền.
7.  Tích hợp hệ thống bên ngoài, GIS, IoT và dịch vụ AI ở mức cơ bản.
8.  Viết unit/integration test, đóng gói Docker và triển khai ứng dụng.

------------------------------------------------------------------------

## 2. Dự án xuyên suốt: Industrial Park IOC & ERP

Trong toàn bộ lộ trình, các bài học sẽ được áp dụng vào một dự án duy
nhất thay vì làm các ví dụ rời rạc.

### Bài toán

Xây dựng hệ thống quản lý và điều hành khu công nghiệp/doanh nghiệp, tập
trung vào dữ liệu tập trung, quản lý nghiệp vụ, theo dõi vận hành và
dashboard.

### Các phân hệ dự kiến

  Phân hệ                   Chức năng chính
  ------------------------- -----------------------------------------------
  Authentication            Đăng nhập, đăng xuất, refresh token
  User & Organization       Người dùng, đơn vị, phòng ban, cơ cấu tổ chức
  Company                   Quản lý doanh nghiệp trong khu công nghiệp
  Department & Employee     Phòng ban và nhân sự
  Asset                     Quản lý tài sản, thiết bị
  Ticket / Work Order       Yêu cầu hỗ trợ, sự cố, giao việc và xử lý
  Infrastructure            Hạ tầng, tuyến đường, công trình, vị trí
  Utilities / Environment   Điện, nước, môi trường và chỉ số vận hành
  Dashboard / KPI           Tổng quan, thống kê, biểu đồ và chỉ tiêu
  Notification              Thông báo và cập nhật realtime
  Integration               Tích hợp GIS, IoT, ERP và dịch vụ bên ngoài

Có thể mở rộng nghiệp vụ theo yêu cầu thực tế trong quá trình học. Không
cần xây tất cả phân hệ ngay từ đầu; ưu tiên một luồng nghiệp vụ hoàn
chỉnh.

### Luồng nghiệp vụ mẫu

1.  Quản trị viên tạo doanh nghiệp.
2.  Tạo phòng ban và tài khoản người dùng.
3.  Người dùng gửi yêu cầu xử lý sự cố.
4.  Hệ thống phân công người phụ trách.
5.  Người phụ trách cập nhật tiến độ và kết quả.
6.  Hệ thống lưu lịch sử xử lý.
7.  Dashboard tổng hợp số lượng yêu cầu theo trạng thái, đơn vị và thời
    gian.
8.  Người dùng nhận thông báo khi trạng thái thay đổi.

------------------------------------------------------------------------

## 3. Công nghệ và công cụ

### Stack học tập đề xuất

  -----------------------------------------------------------------------
  Thành phần                          Công nghệ
  ----------------------------------- -----------------------------------
  Ngôn ngữ                            C#

  Runtime / Framework                 .NET 10 LTS, ASP.NET Core Web API

  API documentation                   OpenAPI / Swagger

  Database                            PostgreSQL (ưu tiên khi học local
                                      trên Mac)

  ORM                                 Entity Framework Core 10

  Cache                               Redis

  Authentication                      JWT, refresh token; tìm hiểu OpenID
                                      Connect khi tích hợp SSO

  Realtime                            SignalR

  Background jobs                     Hangfire

  Message broker                      RabbitMQ

  Logging                             Serilog

  Testing                             xUnit

  Container                           Docker

  CI/CD                               GitHub Actions

  Client kiểm thử                     Swagger UI, Postman hoặc Bruno

  Mobile client                       Flutter

  Web client                          Có thể dùng React hoặc công nghệ
                                      phù hợp
  -----------------------------------------------------------------------

### Lưu ý môi trường macOS Apple Silicon

-   Có thể cài .NET SDK và phát triển ASP.NET Core trực tiếp trên macOS.
-   PostgreSQL chạy local hoặc bằng Docker là lựa chọn thuận tiện để
    học.
-   SQL Server Linux container không có hỗ trợ ARM64 chính thức tương
    đương môi trường x64; nếu cần SQL Server, có thể dùng máy chủ SQL
    Server từ xa hoặc môi trường x64 phù hợp.
-   Không cần cài toàn bộ Redis, RabbitMQ, Docker và các dịch vụ phụ trợ
    ngay buổi đầu. Chỉ bổ sung khi lộ trình đi đến nội dung tương ứng.

### Cài đặt và kiểm tra .NET

Tải .NET 10 SDK:\
https://dotnet.microsoft.com/download/dotnet/10.0

Kiểm tra:

``` bash
dotnet --version
dotnet --list-sdks
dotnet --info
```

Tạo ứng dụng console đầu tiên:

``` bash
dotnet new console -n IocLearning
cd IocLearning
dotnet run
```

------------------------------------------------------------------------

## 4. Kiến trúc mục tiêu

Giai đoạn đầu sử dụng **Modular Monolith kết hợp Clean Architecture ở
mức vừa đủ**. Chưa tách Microservices khi chưa có nhu cầu rõ ràng.

### Cấu trúc solution dự kiến

``` text
IocErp/
├── src/
│   ├── Ioc.Api/
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   ├── Extensions/
│   │   └── Program.cs
│   ├── Ioc.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Common/
│   ├── Ioc.Application/
│   │   ├── Abstractions/
│   │   ├── Features/
│   │   ├── DTOs/
│   │   └── Validators/
│   ├── Ioc.Infrastructure/
│   │   ├── Persistence/
│   │   ├── Repositories/
│   │   ├── Identity/
│   │   ├── Caching/
│   │   └── Integrations/
│   └── Ioc.Contracts/
│       ├── Requests/
│       └── Responses/
├── tests/
│   ├── Ioc.UnitTests/
│   └── Ioc.IntegrationTests/
├── deploy/
│   ├── docker/
│   └── compose/
├── docs/
└── README.md
```

### Trách nhiệm các lớp

-   **API:** nhận HTTP request, gọi Application và trả HTTP response.
-   **Domain:** mô hình nghiệp vụ cốt lõi, entity, enum và quy tắc miền.
-   **Application:** use case, điều phối nghiệp vụ, DTO, validation và
    abstraction.
-   **Infrastructure:** triển khai truy cập dữ liệu, repository, cache,
    tích hợp và dịch vụ kỹ thuật.
-   **Contracts:** hợp đồng request/response dùng giữa API và client khi
    cần tách riêng.
-   **Tests:** kiểm thử logic và luồng tích hợp.

Không cần tạo đầy đủ mọi project/folder ngay ngày đầu. Cấu trúc sẽ được
hình thành dần khi kiến thức đã đủ.

### API dự kiến

``` text
/api/v1/auth/login
/api/v1/auth/refresh
/api/v1/users
/api/v1/companies
/api/v1/departments
/api/v1/employees
/api/v1/assets
/api/v1/tickets
/api/v1/infrastructure
/api/v1/dashboard/overview
/api/v1/notifications
```

------------------------------------------------------------------------

## 5. Kế hoạch học 12 tuần -- 60 buổi

Mỗi tuần gồm 5 buổi. Mỗi buổi cần có: lý thuyết ngắn, code mẫu, thực
hành trong dự án, bài tập và sản phẩm đầu ra.

### Tuần 1 -- C# nền tảng cho lập trình viên Flutter

  ------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- ---------------------
                            01 C# và .NET; SDK,      Chạy project console
                               Runtime, project, cấu đầu tiên
                               trúc chương trình     

                            02 Biến, kiểu dữ liệu,   Mô hình dữ liệu doanh
                               nullable, string,     nghiệp
                               DateTime              

                            03 Điều kiện, vòng lặp,  Chương trình xử lý
                               method, tham số và    danh sách doanh
                               giá trị trả về        nghiệp

                            04 Class, object,        Các class Company,
                               property,             Employee
                               constructor, access   
                               modifier              

                            05 OOP: encapsulation,   Mô hình nghiệp vụ cơ
                               inheritance,          bản
                               polymorphism,         
                               interface             
  ------------------------------------------------------------------------

### Tuần 2 -- C# thực hành và tư duy thiết kế

  ------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- ---------------------
                            06 Array, List,          Quản lý danh sách dữ
                               Dictionary, HashSet   liệu

                            07 Generics,             Tìm kiếm và lọc doanh
                               IEnumerable, LINQ     nghiệp

                            08 Exception, file, JSON Đọc/ghi dữ liệu JSON
                               serialization         

                            09 Async/await, Task,    Xử lý tác vụ bất đồng
                               CancellationToken     bộ

                            10 SOLID, interface,     Tách service và
                               Dependency Injection  abstraction
  ------------------------------------------------------------------------

### Tuần 3 -- ASP.NET Core Web API

  ------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- ---------------------
                            11 HTTP, REST,           Phác thảo hợp đồng
                               request/response,     API
                               status code           

                            12 Tạo ASP.NET Core Web  API đầu tiên
                               API, routing,         
                               controller            

                            13 DTO, JSON, model      API nhận và trả DTO
                               binding               

                            14 Middleware và HTTP    Middleware xử lý
                               pipeline              request

                            15 DI, Service layer,    API Company có phân
                               cấu hình ứng dụng     lớp
  ------------------------------------------------------------------------

### Tuần 4 -- Thiết kế API tốt

  ------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- ---------------------
                            16 Validation và Data    Kiểm tra dữ liệu đầu
                               Annotations           vào

                            17 Global exception      Chuẩn lỗi API thống
                               handling,             nhất
                               ProblemDetails        

                            18 Pagination,           API danh sách có phân
                               filtering, sorting,   trang
                               searching             

                            19 OpenAPI, Swagger và   Tài liệu API có thể
                               mô tả endpoint        kiểm thử

                            20 API versioning và quy Bộ API v1 nhất quán
                               ước thiết kế API      
  ------------------------------------------------------------------------

### Tuần 5 -- Cơ sở dữ liệu và SQL

  ------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- ---------------------
                            21 Thiết kế bảng, PK,    ERD bản đầu
                               FK, constraint,       
                               normalization         

                            22 SQL SELECT, INSERT,   Script CRUD
                               UPDATE, DELETE        

                            23 JOIN, GROUP BY,       Truy vấn báo cáo
                               aggregate, subquery   

                            24 Transaction, ACID,    Luồng cập nhật dữ
                               isolation cơ bản      liệu an toàn

                            25 Index, execution      Truy vấn được phân
                               plan, tối ưu truy vấn tích và tối ưu
  ------------------------------------------------------------------------

### Tuần 6 -- Entity Framework Core

  ----------------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- -------------------------------
                            26 DbContext, DbSet,     Kết nối API với database
                               entity configuration  

                            27 One-to-one,           Quan hệ
                               one-to-many,          Company--Department--Employee
                               many-to-many          

                            28 Migration, seeding,   Database có migration
                               quản lý schema        

                            29 LINQ, Include,        API đọc dữ liệu liên kết
                               projection, query dữ  
                               liệu                  

                            30 Tracking,             CRUD có kiểm soát
                               no-tracking,          
                               transaction,          
                               concurrency           
  ----------------------------------------------------------------------------------

### Tuần 7 -- Authentication và JWT

  ------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- ---------------------
                            31 User, password        Mô hình User an toàn
                               hashing, bảo quản     
                               thông tin đăng nhập   

                            32 Luồng đăng nhập và    API login
                               xác thực              

                            33 JWT access token,     Phát hành access
                               claims, expiry        token

                            34 Refresh token,        Luồng refresh token
                               rotation, revoke      

                            35 Role-based            Phân quyền theo vai
                               authorization         trò
  ------------------------------------------------------------------------

### Tuần 8 -- Authorization và bảo mật

  ------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- ---------------------
                            36 Permission-based      Quyền theo chức năng
                               authorization         

                            37 Policy-based          Policy cho endpoint
                               authorization         

                            38 Data-level            Người dùng chỉ xem dữ
                               authorization / phạm  liệu được phép
                               vi dữ liệu            

                            39 Audit log, lịch sử    Ghi nhận thao tác
                               thay đổi              

                            40 CORS, rate limiting,  Checklist bảo mật API
                               OWASP API Security    
  ------------------------------------------------------------------------

### Tuần 9 -- Kiến trúc và kiểm thử

  ------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- ---------------------
                            41 Clean Architecture và Tổ chức lại solution
                               Modular Monolith      

                            42 Repository và Unit of Abstraction truy cập
                               Work: khi nào nên     dữ liệu phù hợp
                               dùng                  

                            43 CQRS và MediatR: khái Một use case tách
                               niệm, trade-off       command/query

                            44 Mapping và validation Luồng xử lý nghiệp vụ
                               ở Application         rõ ràng

                            45 xUnit, mocking, unit  Bộ unit test đầu tiên
                               test                  
  ------------------------------------------------------------------------

### Tuần 10 -- Cache, background job và realtime

    Buổi Nội dung                          Sản phẩm đầu ra
  ------ --------------------------------- --------------------------------------
      46 Redis và cache strategy           Cache dữ liệu tra cứu
      47 Hangfire và background jobs       Job tổng hợp dữ liệu định kỳ
      48 SignalR và realtime               Thông báo trạng thái ticket realtime
      49 Upload/download file và lưu trữ   API quản lý tệp đính kèm
      50 Dashboard, KPI, aggregate API     API dashboard IOC

### Tuần 11 -- Tích hợp hệ thống

  ------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- ---------------------
                            51 RabbitMQ, exchange,   Producer gửi message
                               queue, routing key    

                            52 Consumer, retry,      Consumer xử lý
                               dead-letter queue     message

                            53 Tích hợp REST API bên Một tích hợp dịch vụ
                               ngoài, timeout, retry ngoài

                            54 GIS: tọa độ, dữ liệu  API dữ liệu hạ tầng
                               không gian, bản đồ    có vị trí

                            55 IoT/time-series: tiếp API tiếp nhận dữ liệu
                               nhận và tổng hợp dữ   cảm biến mẫu
                               liệu                  
  ------------------------------------------------------------------------

### Tuần 12 -- Đóng gói, triển khai và hoàn thiện

  ------------------------------------------------------------------------
                          Buổi Nội dung              Sản phẩm đầu ra
  ---------------------------- --------------------- ---------------------
                            56 Dockerfile, Docker    Chạy API và database
                               Compose               bằng Docker

                            57 Linux, reverse proxy, Môi trường triển khai
                               Nginx/IIS, HTTPS      thử

                            58 CI/CD với GitHub      Pipeline build và
                               Actions               test

                            59 Logging, health       Checklist vận hành
                               check, backup, cấu    
                               hình môi trường       

                            60 Kiểm thử tổng thể,    Phiên bản IOC/ERP MVP
                               hiệu năng, bảo mật,   
                               demo                  
  ------------------------------------------------------------------------

------------------------------------------------------------------------

## 6. Nhịp học mỗi ngày

Thời lượng mục tiêu: 3--4 giờ/ngày.

      Thời gian Hoạt động
  ------------- ------------------------------------------
        45 phút Học lý thuyết và đọc tài liệu
        90 phút Code theo ví dụ và áp dụng vào dự án
        60 phút Tự làm bài tập, không nhìn lời giải ngay
    15--30 phút Kiểm thử, ghi chú, commit Git

### Quy tắc học

-   Học một khái niệm mới phải áp dụng vào dự án IOC/ERP.
-   Không chỉ copy code; cần giải thích được vì sao dùng class,
    interface, DI, DTO hoặc middleware.
-   Mỗi buổi phải có sản phẩm chạy được hoặc một phần chức năng hoàn
    chỉnh.
-   Ưu tiên hiểu luồng request → API → Application →
    Domain/Infrastructure → Database → response.
-   Không học Microservices quá sớm; hoàn thiện Modular Monolith trước.
-   Sau mỗi tuần, dành thời gian xem lại code, sửa tên, tách lớp và viết
    test.
-   Sử dụng Git để lưu tiến độ theo từng buổi.

### Definition of Done cho mỗi buổi

-   [ ] Đọc và hiểu phần lý thuyết.
-   [ ] Tự viết lại được code mẫu.
-   [ ] Hoàn thành bài tập.
-   [ ] Chạy thử và kiểm tra kết quả.
-   [ ] Ghi lại ít nhất 3 điều đã học hoặc vấn đề còn vướng.
-   [ ] Commit mã nguồn lên Git.

------------------------------------------------------------------------

## 7. Các mốc nghiệm thu

  -----------------------------------------------------------------------
  Mốc                                 Kết quả cần đạt
  ----------------------------------- -----------------------------------
  Cuối tuần 2                         Viết được chương trình C# quản lý
                                      dữ liệu đơn giản, hiểu OOP, LINQ và
                                      async

  Cuối tuần 4                         Có Web API CRUD, validation, phân
                                      trang và Swagger

  Cuối tuần 6                         API kết nối database, có quan hệ dữ
                                      liệu và migration

  Cuối tuần 8                         Đăng nhập JWT, refresh token và
                                      phân quyền cơ bản

  Cuối tuần 10                        Có kiến trúc rõ ràng, test, cache,
                                      background job, realtime và
                                      dashboard

  Cuối tuần 12                        Có bản MVP đóng gói, triển khai thử
                                      và tài liệu vận hành
  -----------------------------------------------------------------------

------------------------------------------------------------------------

## 8. Nguyên tắc thiết kế nghiệp vụ IOC/ERP

1.  Dữ liệu phải có định danh rõ ràng và quan hệ nhất quán.
2.  Không trả trực tiếp entity database ra API; sử dụng request/response
    DTO.
3.  Kiểm tra dữ liệu đầu vào ở server, không tin dữ liệu từ client.
4.  Phân biệt Authentication (người dùng là ai) và Authorization (được
    phép làm gì).
5.  Phân quyền không chỉ theo role; hệ thống doanh nghiệp thường cần
    permission và phạm vi dữ liệu.
6.  Những thao tác quan trọng cần audit log.
7.  Các tác vụ lâu hoặc chạy định kỳ nên cân nhắc background job/message
    queue.
8.  Dashboard nên có API tổng hợp phù hợp, tránh tải toàn bộ dữ liệu thô
    về client.
9.  Tích hợp bên ngoài cần timeout, retry có kiểm soát và logging.
10. Bảo mật thông tin cấu hình; không commit secret, connection string
    nhạy cảm hoặc token lên Git.

------------------------------------------------------------------------

## 9. Cách sử dụng tài liệu này trong dự án học tập

Tài liệu này là roadmap gốc của dự án. Khi bắt đầu từng buổi, hãy yêu
cầu trợ lý:

> Tiếp tục lộ trình Backend ASP.NET Core trong file
> `BACKEND_IOC_ERP_ROADMAP.md`. Bắt đầu Buổi XX. Hãy dạy theo trình tự:
> mục tiêu, kiến thức nền, giải thích so sánh với Flutter khi phù hợp,
> code mẫu từng bước, giải thích từng đoạn code, bài tập thực hành trong
> dự án IOC/ERP, tiêu chí nghiệm thu và câu hỏi kiểm tra. Không chuyển
> sang buổi tiếp theo khi tôi chưa hoàn thành buổi hiện tại.

### Mẫu yêu cầu cho một buổi học

``` text
Học Buổi XX theo roadmap.

Yêu cầu:
1. Nêu mục tiêu và sản phẩm đầu ra.
2. Giải thích lý thuyết từ cơ bản đến thực tế.
3. So sánh với Flutter/Dart nếu giúp tôi dễ hiểu.
4. Hướng dẫn tạo/sửa file cụ thể trong solution.
5. Viết code mẫu có thể chạy được.
6. Giải thích luồng chạy và các quyết định thiết kế.
7. Giao bài tập áp dụng vào IOC/ERP.
8. Đưa checklist nghiệm thu và câu hỏi tự kiểm tra.
9. Chỉ chuyển buổi khi tôi xác nhận đã hoàn thành.
```

------------------------------------------------------------------------

## 10. Buổi 01 -- điểm bắt đầu

### Mục tiêu

-   Hiểu C# và .NET khác nhau thế nào.
-   Hiểu SDK, Runtime và project.
-   Tạo và chạy ứng dụng console đầu tiên.
-   Biết cấu trúc cơ bản của một chương trình C#.

### Bước chuẩn bị

``` bash
dotnet --version
dotnet --list-sdks
```

Nếu chưa có SDK phù hợp, cài .NET 10 SDK từ trang tải chính thức.

### Tạo project

``` bash
mkdir IocLearning
cd IocLearning
dotnet new console -n IocLearning
cd IocLearning
dotnet run
```

### Bài tập mở đầu

Tạo chương trình console quản lý 3 doanh nghiệp trong khu công nghiệp.
Mỗi doanh nghiệp có:

-   Id
-   Name
-   TaxCode
-   Address
-   EmployeeCount

Yêu cầu:

1.  Khởi tạo ít nhất 3 doanh nghiệp.
2.  In danh sách doanh nghiệp ra màn hình.
3.  Tìm doanh nghiệp theo tên.
4.  Lọc doanh nghiệp có số nhân viên lớn hơn một ngưỡng cho trước.
5.  Tính tổng số nhân viên của tất cả doanh nghiệp.

### Sản phẩm đầu ra

-   Project `IocLearning` chạy được.
-   Có dữ liệu 3 doanh nghiệp.
-   Có chức năng hiển thị, tìm kiếm, lọc và thống kê.
-   Commit mã nguồn buổi 01.

------------------------------------------------------------------------

## Tài liệu tham khảo chính thức

-   .NET: https://dotnet.microsoft.com/
-   .NET 10 documentation: https://learn.microsoft.com/dotnet/
-   C# documentation: https://learn.microsoft.com/dotnet/csharp/
-   ASP.NET Core: https://learn.microsoft.com/aspnet/core/
-   Entity Framework Core: https://learn.microsoft.com/ef/core/
-   PostgreSQL: https://www.postgresql.org/docs/
-   Docker: https://docs.docker.com/
-   GitHub Actions: https://docs.github.com/actions

------------------------------------------------------------------------

**Nguyên tắc cốt lõi:** Học Backend bằng cách xây dựng và hoàn thiện
từng phần của một sản phẩm IOC/ERP có nghiệp vụ thực tế. Mục tiêu không
phải học thuộc framework, mà là hiểu cách thiết kế, xây dựng, bảo mật,
kiểm thử và vận hành một hệ thống Backend.
