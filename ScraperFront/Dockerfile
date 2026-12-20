FROM node:22-slim AS build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm install --global npm@11.6.2
RUN npm ci

COPY . ./
RUN npm run build

FROM nginx:alpine AS final
COPY --from=build /app/dist/ScraperFront/browser/ /usr/share/nginx/html/
COPY nginx/default.conf.template /etc/nginx/templates/default.conf.template

ENV API_UPSTREAM=http://127.0.0.1:8080 \
    NGINX_ENVSUBST_FILTER="API_UPSTREAM|PORT" \
    PORT=8080
EXPOSE 8080
