# Render Deployment

The API and Angular frontend run as separate Render web services. The API image is built from `ScraperApi/Dockerfile`; the frontend image is built from `ScraperFront/Dockerfile`. Nginx on the frontend service proxies `/api` requests to the API service, so browser requests stay same-origin and production CORS is not needed.

The workflow publishes `ghcr.io/<owner>/<repository>-back` and `ghcr.io/<owner>/<repository>-front`, with lowercase owner and repository names. To publish the first images, run the workflow once; deployment will fail until the Render services and GitHub configuration below exist.

## API service

1. Create a Render Web Service using the backend GHCR image published by the deployment workflow. If the package is private, configure GHCR read credentials in Render.
2. Set the health check path to `/health`.
3. Ensure the MongoDB deployment permits connections from Render and the database user can read and write `scraper_db`.

The deployment workflow sets `ConnectionStrings__MongoDb` before triggering the backend deploy. An always-on Render instance is required if the background scraper must run while the service is idle.

## Frontend service

1. Create a second Render Web Service using the frontend GHCR image published by the deployment workflow. If the package is private, configure GHCR read credentials in Render.
2. Set the health check path to `/`.

The deployment workflow sets `API_UPSTREAM` on the frontend service before triggering its deploy. Both local and production Angular builds use the relative `/api` path; Nginx forwards production requests to `API_UPSTREAM`.

## GitHub Actions configuration

In the repository's **Settings**, open **Environments** and configure the `production` environment. The following secrets and variables may also be configured at repository scope.

| Name | Type | Value |
| --- | --- | --- |
| `RENDER_API_TOKEN` | Secret | Render API token authorized to update both services. |
| `MONGODB_CONNECTION_STRING` | Secret | MongoDB connection string for the backend. |
| `RENDER_DEPLOY_HOOK_BACK` | Secret | Backend service deploy hook URL. |
| `RENDER_DEPLOY_HOOK_FRONT` | Secret | Frontend service deploy hook URL. |
| `RENDER_SERVICE_ID_BACK` | Variable | Backend Render service ID. |
| `RENDER_SERVICE_ID_FRONT` | Variable | Frontend Render service ID. |
| `API_UPSTREAM` | Variable | Backend base URL without a trailing slash, for example `https://api.example.com`. |
| `BACK_HEALTH_URL` | Variable | Backend health endpoint URL, for example `https://api.example.com/health`. |
| `FRONT_URL` | Variable | Frontend URL, for example `https://app.example.com/`. |

Use the **deploy** workflow's manual dispatch to select the `develop` branch and services to deploy. The workflow file must exist on the repository's default branch for manual dispatch. Each selected service requires its respective hook, ID, and health URL. Both require the Render API token; the backend also requires the MongoDB connection string, and the frontend requires `API_UPSTREAM`.

The workflow preserves the other service-level environment variables when updating the named variables, then triggers deploy hooks for the newly built image tags. Avoid modifying service-level variables concurrently with the workflow: the Render API replaces the complete list. Render's configured image URL must match the image published for each service. The workflow waits for each hook-triggered deploy to become live before checking HTTP availability; the health checks do not verify MongoDB connectivity. If Render does not return a deploy ID (for example, because an overlapping deploy is waiting), the workflow fails rather than reporting an unverified deployment.
