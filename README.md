# CloudOrderFlow

A .NET 8 microservices demo. OrderService receives an order, asks InventoryService to reserve stock, then sends the outcome to NotificationService. Inventory resets when the service restarts. NotificationService simulates delivery.

## Run locally

Install the .NET 8 SDK. From the solution directory, run one command per terminal.

```powershell
dotnet run --project InventoryService
dotnet run --project NotificationService
dotnet run --project OrderService
```

Open [OrderService Swagger](http://localhost:5001/swagger) and submit the sample in [OrderService.http](OrderService/OrderService.http) to `POST /api/orders`. A fresh instance returns `Confirmed` for two units of product 1. Requesting more units than are in stock returns `Rejected`.

## Run on a local Kubernetes cluster

Build the images from the solution directory.

```powershell
docker build -t cloudorderflow-inventoryservice:latest InventoryService
docker build -t cloudorderflow-notificationservice:latest NotificationService
docker build -t cloudorderflow-orderservice:latest OrderService
```

Make the images available to the cluster. For a default kind cluster, run the following commands.

```powershell
kind load docker-image cloudorderflow-inventoryservice:latest cloudorderflow-notificationservice:latest cloudorderflow-orderservice:latest
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/
kubectl -n cloudorderflow port-forward svc/order-service 5001:80
```

Stop any local OrderService process on port 5001 before port forwarding. This demo uses sample data and has no authentication.
