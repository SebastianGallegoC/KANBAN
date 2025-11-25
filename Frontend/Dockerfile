## Build stage
FROM node:18-alpine AS build
WORKDIR /app

# Install dependencies
COPY Frontend/package.json Frontend/package-lock.json* ./
RUN npm ci --silent

# Copy source and build
COPY Frontend/ ./
RUN npm run build --silent

## Production stage (nginx)
FROM nginx:stable-alpine AS production
# Copy the built Angular files into nginx html root.
COPY --from=build /app/dist/kanban-frontend/browser/ /usr/share/nginx/html/

# Use custom nginx configuration to enable SPA fallback (rewrite 404s to index.html)
COPY Frontend/nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["/usr/sbin/nginx", "-g", "daemon off;"]
