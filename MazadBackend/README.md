# Mazad Backend

NestJS backend for the Mazad Arabic-first auction marketplace.

## Stack

- NestJS
- TypeScript
- MySQL
- Prisma ORM
- Redis
- JWT access and refresh tokens
- Argon2
- class-validator and class-transformer
- Swagger / OpenAPI
- Jest and Supertest

## Setup

1. Copy `.env.example` to `.env`.
2. Install dependencies with `npm install`.
3. Generate Prisma Client with `npm run prisma:generate`.

## Development

```bash
npm run dev
```

## Build

```bash
npm run build
```

## Tests

```bash
npm test
npm run test:e2e
```

## Prisma

```bash
npm run prisma:validate
npm run prisma:generate
```

## API

- `GET /api/v1/health`
- `POST /api/v1/auth/request-otp`
- `POST /api/v1/auth/verify-otp`
- `GET /api/v1/users`
- `GET /api/v1/sellers`
- `GET /api/v1/categories`

## Swagger

Run the app and open `/api/docs`.

## Deployment

This project deployment is non-containerized.

Prisma production migration command:

```bash
npm run prisma:migrate:deploy
```

Deployment sequence:

1. Inject runtime environment variables, including `DATABASE_URL`.
2. Run `npm run prisma:migrate:deploy` once as a controlled deployment step.
3. Start the application with `npm run start`.
4. Confirm service health endpoints.

CI validation checks in `.github/workflows/ci.yml`:

- `npm ci`
- `npm run prisma:validate`
- `npm run build`
- `npm test -- --runInBand`
- `npm run test:e2e` (with MySQL service)
