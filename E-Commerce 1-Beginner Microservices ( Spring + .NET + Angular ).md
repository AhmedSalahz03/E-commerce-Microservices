## 1. 🎯 Project Overview

This system is a **basic e-commerce platform** where:

- Users can register & log in with **JWT authentication**.
- Products can be browsed and added to a **cart**.
- Orders can be placed only if **JWT is valid**.
- Payments require **JWT validation** as well.
- **Cart items** expire after **24 hours** unless an order is placed.
    - If order placed → cart items are **held for 7 days**.
    - If payment successful → cart items become **permanent**.

---

## 2. 🏗 System Components

### **Java Spring Boot Microservices**
1. **Product Service** (MySQL)
    - Manage products, categories, inventory.
2. **Order Service** (PostgreSQL)
    - Create/manage orders.
    - Validate JWT before placing order.
    - Works with Cart + Payment.
3. **Auth Service (Spring Boot + JWT)** (PostgreSQL)
    - User registration/login.
    - Generates JWT tokens.
    - API Gateway enforces token validation.
### **C# ASP.NET Microservices**
4. **Cart Service** (Redis)
    - Carts tied to `userId`.
    - Items TTL = 24 hours.
    - If order placed → extend TTL to **7 days**.
    - If payment confirmed → **persist indefinitely**.
5. **Payment Service** (SQL Server)
    - Linked to `orderId` + `userId`.
    - JWT validated before processing.
    - Updates order/payment status.

---
### **Infrastructure**
- **API Gateway (Spring Boot)**
    - Routes traffic.
    - Validates JWT tokens before allowing requests to Order/Payment.
- **Service Discovery (Spring Boot Eureka)**
    - Service registry & discovery.

---
### **Frontend (Angular + PrimeNG)**
- Product listing, cart, checkout, payment.
- Login/register with JWT stored in `localStorage`.
- Angular **HTTP interceptor** attaches JWT to every request.
- PrimeNG components used: `p-table`, `p-card`, `p-dialog`, `p-button`.

---
## 3. 📊 System Architecture

```mermaid
flowchart TD
    User["👤 User (Browser)"]

    subgraph UI["Angular + PrimeNG"]
        Frontend["E-Commerce Frontend (SPA)"]
    end

    subgraph API["API Gateway (Spring Boot)"]
    end

    subgraph DISC["Discovery Service (Eureka)"]
    end

    subgraph JAVA["Java Spring Boot Services"]
        Product["Product Service (MySQL)"]
        Order["Order Service (PostgreSQL)"]
        Auth["Auth Service (PostgreSQL, JWT)"]
    end

    subgraph DOTNET["ASP.NET Core Services"]
        Cart["Cart Service (Redis, TTL logic)"]
        Payment["Payment Service (SQL Server)"]
    end

    User --> Frontend
    Frontend --> API

    API --> Auth
    API --> Product
    API --> Order
    API --> Cart
    API --> Payment

    Product <--> DISC
    Order <--> DISC
    Auth <--> DISC
    Cart <--> DISC
    Payment <--> DISC
```

---
## 4. 📦 Data Models (Simplified)

### Auth Service

```mermaid
erDiagram
    USER {
        int userId PK
        string username
        string email
        string passwordHash
    }
```

---
### Product Service

```mermaid
erDiagram
    PRODUCT {
        int productId PK
        string name
        string description
        double price
        int stock
    }
```

---
### Cart Service (Redis – with TTL)

```mermaid
erDiagram
    CART_ITEM {
        string cartItemId PK
        int userId
        int productId
        int quantity
        datetime expiryTime
    }
```

**TTL Rules:**
- Default: 24 hours.
- On Order placed: expiryTime = +7 days.
- On Payment success: expiryTime = null (permanent).

---
### Order Service

```mermaid
erDiagram
    ORDER {
        int orderId PK
        int userId
        datetime orderDate
        string status
        double totalAmount
    }

    ORDER_ITEM {
        int orderItemId PK
        int orderId FK
        int productId
        int quantity
        double price
    }

    USER ||--o{ ORDER : places
    ORDER ||--o{ ORDER_ITEM : contains
```

---
### Payment Service

```mermaid
erDiagram
    PAYMENT {
        int paymentId PK
        int orderId FK
        int userId FK
        string status
        datetime paymentDate
        double amount
    }
```

---
## 5. 🔄 Functional Flow (JWT validation + Cart TTL)

```mermaid
sequenceDiagram
    actor Customer
    participant UI as Angular Frontend
    participant API as API Gateway
    participant Auth as Auth Service
    participant Cart as Cart Service
    participant Order as Order Service
    participant Payment as Payment Service

    Customer ->> UI: Login
    UI ->> API: POST /auth/login
    API ->> Auth: Validate credentials
    Auth -->> API: JWT Token
    API -->> UI: Store JWT in localStorage

    Customer ->> UI: Add product to cart
    UI ->> API: POST /cart (JWT attached)
    API ->> Cart: Add item (TTL=24 hours)

    Customer ->> UI: Place order
    UI ->> API: POST /order (JWT attached)
    API ->> Order: Validate JWT
    Order ->> Cart: Extend TTL to 7 days
    Order -->> API: Order Created
    API -->> UI: Order Confirmation

    Customer ->> UI: Pay
    UI ->> API: POST /payment (JWT attached)
    API ->> Payment: Validate JWT + Process payment
    Payment ->> Cart: Remove TTL (set permanent)
    Payment -->> API: Payment Success
    API -->> UI: Confirmation
```

---
## 6. ✅ Non-Functional Requirements

- **Security:**
    - JWT signed with HMAC (HS256).
    - API Gateway validates JWT before forwarding.
- **Cart Persistence:**
    - Redis used with TTL support.
    - Business rules enforce expiry updates.
- **Scalability:**
    - Each service can scale independently.
    - Stateless Auth & Order services.
- **Simplicity for beginners:**
    - REST APIs only (no async messaging).
    - Basic error handling.
    - CRUD-first approach.

---
## 7. 📦 Deliverables
- 2 Java services (Product, Order)
- 1 Java Auth service with JWT
- 2 ASP.NET services (Cart, Payment)
- API Gateway + Discovery (Spring Boot)
- Angular frontend with PrimeNG
- Architecture, ERDs, and sequence diagrams
