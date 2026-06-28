# Step 1: Build
FROM node:22 AS build
WORKDIR /app
COPY . .
RUN npm install
RUN npm run build --c=production

# Step 2: Serve
FROM nginx:alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/TaskManagerFrontend/browser /usr/share/nginx/html
EXPOSE 80