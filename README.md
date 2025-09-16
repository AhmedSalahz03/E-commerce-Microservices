# How to Run Product and Cart Services

## Product Service (Spring Boot + MySQL)

### Prerequisites
- Java 17+
- Maven
- MySQL running (default port 3306)

### Setup
1. Create a MySQL database (e.g., `productdb`).
2. Update `src/main/resources/application.properties` with your DB credentials.
3. Ensure `mysql-connector-j` is in your `pom.xml`.

### Run
```sh
cd services/product-service/ecommerce
mvn spring-boot:run
```

- The service will start on [http://localhost:8080](http://localhost:8080)
- Test endpoints like `/api/products`

---

## Cart Service (ASP.NET Core + Redis)

### Prerequisites
- .NET 6+ SDK
- Redis running (default port 6379)

### Setup
1. Ensure Redis is running locally or update `appsettings.json` with your Redis connection string.
2. Install dependencies:
   - `StackExchange.Redis`
   - `Microsoft.AspNetCore.Mvc`

### Run
```sh
cd services/cart-service
# If using CLI:
dotnet build
dotnet run
```

- The service will start on [http://localhost:5000](http://localhost:5000) or another port if configured.
- Test endpoints like `/api/cart/{userId}`

---

