# Imagem do front: build com Node e entrega com Nginx.
#   docker build -t pokemonapi-web frontend

FROM node:22-alpine AS build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci --no-audit --no-fund

COPY . .
# Vazio: o front chama /api no mesmo endereço e o Nginx repassa para a API.
ENV VITE_API_URL=""
RUN npm run build

FROM nginx:1.29-alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
