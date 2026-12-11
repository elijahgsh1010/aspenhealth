# Aspenhealth.Web

Bill calculator for `Aspenhealth.Host`. Scaffolded with [create-vue](https://github.com/vuejs/create-vue)
(Vue 3, TypeScript, Vite, Vue Router, Vitest, ESLint, Prettier).

## Run

The API needs SQL Server and Redis, with the database migrated by `Aspenhealth.DbMigrator`.

```sh
# terminal 1, from the repository root
dotnet run --project src/Aspenhealth.Host --launch-profile http

# terminal 2, from src/Aspenhealth.Web
npm install
npm run dev
```

Open http://localhost:5173. `/api` is proxied to `http://localhost:5031`; set `API_URL` to change it.

## Check

```sh
npm run test:unit -- --run
npm run build
npm run lint
```
