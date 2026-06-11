# E-Commerce Catalog

A simple full-stack e-commerce catalog built with .NET 8 Web API, Angular, MongoDB, and Docker Compose.

## Overview

- Backend: .NET 8 Web API with a controller and repository layer
- Frontend: Angular standalone components with a localStorage-backed cart
- Database: MongoDB with startup seeding for sample products
- Infrastructure: Docker and Docker Compose for the full stack

## Features

- Browse seeded products from MongoDB
- View a product list in a responsive grid
- Add items to a cart and persist cart state across reloads
- Update quantities, remove items, and see the running total
- Simulated checkout that clears the cart and shows a success message

## Project Structure

- [backend/](backend/) - .NET API, MongoDB repository, and seeding logic
- [frontend/](frontend/) - Angular app, cart service, and UI pages
- [docker-compose.yml](docker-compose.yml) - Orchestrates MongoDB, backend, and frontend

## Prerequisites

- Docker and Docker Compose
- .NET 8 SDK for local backend development
- Node.js 20+ for local frontend development

## Run with Docker Compose

From the repository root:

```bash
docker compose up --build
```

After startup:

- Frontend: http://localhost:4200
- Backend API: http://localhost:8080
- Swagger: http://localhost:8080/swagger

If you use MongoDB Compass, connect to:

```text
mongodb://127.0.0.1:27018
```

The app publishes MongoDB on host port `27018` because port `27017` is commonly used by a local MongoDB installation on Windows.

## Local Development

### Backend

```bash
dotnet run --project backend/Ecommerce.Api.csproj
```

The backend reads the MongoDB connection string from environment variables. The default placeholder lives in [backend/appsettings.json](backend/appsettings.json).

### Frontend

```bash
cd frontend
npm install
npm start
```

The Angular app proxies API requests through Nginx in the containerized setup. In local development, it calls the API at `/api/products`.

## Configuration

The backend expects these environment variables in Docker Compose:

- `MongoSettings__ConnectionString`
- `MongoSettings__DatabaseName`
- `MongoSettings__ProductsCollectionName`

## MongoDB Compass

Use the Docker-published host port when opening the database in Compass:

- URI: `mongodb://127.0.0.1:27018`
- Database: `EcommerceDb`
- Collection: `Products`

## Seeded Data

On first startup, the backend seeds the `Products` collection with a small set of sample products if the collection is empty.

## Notes

- The cart is stored in browser `localStorage`.
- Checkout is simulated and does not create orders in the backend.
- The frontend is served by Nginx in the production Docker image.