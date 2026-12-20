# Render Deployment

The API and Angular frontend run as separate Render web services. The API image is built from `ScraperApi/Dockerfile`; the frontend image is built from `ScraperFront/Dockerfile`. Nginx on the frontend service proxies `/api` requests to the API service, so browser requests stay same-origin and production CORS is not needed.

## API service

1. Create a Render Web Service using the GHCR image `ghcr.io/ZackMayern/Website-Scraper:latest`. If the package is private, configure GHCR read credentials in Render.
2. Set the health check path to `/health`.
3. Add `ConnectionStrings__MongoDb` with the MongoDB deployment connection string.
4. Add the Render deploy hook URL as the GitHub Actions repository secret `RENDER_DEPLOY_HOOK_URL`, and add `API_BASE_URL` with the API service's public URL, without a trailing slash.

The CI workflow builds the API Dockerfile from the `ScraperApi` context and deploys commit-specific GHCR images through the Render deploy hook. The API needs an always-on Render instance if its background scraper must run every minute while idle.

## Frontend service

1. Create a second Render Web Service from this repository and select the Docker runtime.
2. Set the root directory to `ScraperFront`, use `Dockerfile` as the Dockerfile path, and set the health check path to `/`.
3. Set `API_UPSTREAM` to `https://website-scraper-p346.onrender.com` (or the API service's public URL), without a trailing slash.
4. Enable automatic deploys so frontend changes trigger a fresh Angular production build.

Both local and production Angular builds use the relative `/api` path. Locally, Angular's development proxy forwards requests to the local API; in production, Nginx forwards them to `API_UPSTREAM`.
