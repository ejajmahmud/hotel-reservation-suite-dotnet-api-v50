# Production Container Specification for hotel-reservation-suite-dotnet-api-v50
FROM alpine:3.19
RUN apk add --no-cache bash curl
WORKDIR /app
COPY . /app
EXPOSE 8080
CMD ["echo", "hotel-reservation-suite-dotnet-api-v50 container environment ready."]
