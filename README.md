# E-Commerce Web Application

A full-stack e-commerce platform built with **Blazor WebAssembly** and **ASP.NET Core Web API**
by Muhammad Raza Aqeel.

**Live demo:** https://aqeelshah.github.io/e-commerce-web-application/

Live site: https://aqeelshah.github.io/e-commerce-web-application/

## Features

- **User authentication** — customer and administrator roles
  - Demo admin: `admin@shop.dk` / `admin123`
  - Demo customer: `user@shop.dk` / `user123`
- **Product catalog** — search, category filtering, stock levels, prices in Danish kroner
- **Shopping cart** — quantities, remove item, shipping and totals, demo checkout
- **Admin Dashboard** — add / edit / delete products (admin role only)
- **RESTful API integration** — ASP.NET Core Web API with product CRUD and login endpoints
- **Responsive, accessible UI** — WCAG-minded components, keyboard focus states, ARIA labels

## Architecture

```
src/
  ECommerce.Client/   Blazor WebAssembly front end
  ECommerce.Api/      ASP.NET Core Web API (REST)
    GET    /api/products
    GET    /api/products/{id}
    POST   /api/products
    PUT    /api/products/{id}
    DELETE /api/products/{id}
    POST   /api/auth/login
```

GitHub Pages is static hosting, so the published site uses an in-browser demo data store with
the same operations. To use the real API, deploy `ECommerce.Api` anywhere that runs .NET and set
`ApiBaseUrl` in `src/ECommerce.Client/wwwroot/appsettings.json` to its address — no UI code
changes needed.

## Run locally

```bash
# API (http://localhost:5000)
dotnet run --project src/ECommerce.Api

# Client (http://localhost:5001)
dotnet run --project src/ECommerce.Client
```

## Deployment

GitHub Pages via GitHub Actions (`.github/workflows/deploy.yml`): on push to `main` the workflow
publishes the Blazor WebAssembly client and deploys it to Pages.
