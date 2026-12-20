# Render Deployment

The root `Dockerfile` builds the Angular frontend and .NET API, then serves the frontend from the API container. The frontend and API share one Render service and origin, so the existing relative `/api` requests work without a production API URL or cross-origin CORS configuration.

The GitHub Actions workflow publishes `ghcr.io/ZackMayern/Website-Scraper` to GHCR and deploys a commit-specific image through a Render deploy hook.

## Configure the Render service

1. Create a Render **Web Service** that deploys an existing container image. Set its image URL to `ghcr.io/ZackMayern/Website-Scraper:latest`. If the GHCR package is private, configure registry credentials in Render with a GitHub token that can read packages.
2. Set the health check path to `/health`. The container serves the Angular app at `/` and listens on Render's `PORT` environment variable, falling back to port `8080` for local runs.
3. Add `ConnectionStrings__MongoDb` to the Render service's environment variables using the connection string for your MongoDB deployment. Do not put database credentials in the image or repository.
4. Create a Render deploy hook for the service and add its URL as the GitHub Actions repository secret `RENDER_DEPLOY_HOOK_URL`.
5. Add `API_BASE_URL` as a GitHub Actions repository secret, set to the service's public base URL without a trailing slash. The workflow uses it to check `/health` after deployment.

The GitHub workflow publishes both `latest` and `sha-<commit>` tags; the deploy hook selects the commit-specific tag. Keep the image repository and owner the same as the configured Render image URL.

The API's scrape worker runs in the web service process. Use an always-on Render instance if it must continue scraping every minute while the API is idle.
