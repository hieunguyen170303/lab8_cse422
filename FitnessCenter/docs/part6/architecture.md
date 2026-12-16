# Part 6 - Software architecture

## 1. Quality attributes

| Attribute | Requirement | Effect on the architecture |
|---|---|---|
| Scalability | 20 branches, 50,000 members, peak 17:00-20:00 | Stateless services behind a load balancer; the booking service scales out before the peak; Redis caches class lists |
| Availability | A payment failure must not stop booking | Payment is a separate service with its own database; services communicate through a message queue; 2+ instances of each critical part |
| Performance | Many bookings at the same time | Read cache, database indexes, notifications sent asynchronously |
| Consistency / reliability | A class must never be overbooked; no lost events | Seat is taken in one database transaction; outbox pattern; idempotent requests |
| Security | Personal and payment data; mobile and web clients | Firewall/DMZ, JWT authentication and roles at the gateway, HTTPS, databases only in the private network, card data stays with the payment provider |
| Maintainability / observability | Several services to operate | Database per service, central logs, metrics and traces, health checks |

## 2. Solution structure

The current lab is a layered monolith:

```
FitnessCenter.Web            MVC controllers, views, start-up
   |            \
   |             v
   |        FitnessCenter.Infrastructure   repositories, cache, logging, payment and notification adapters
   v             |
FitnessCenter.Core  <---------  domain classes, business rules, interfaces (depends on nothing)
```

- `Web` depends on `Core` and `Infrastructure` (it wires up dependency injection).
- `Infrastructure` depends on `Core` and implements its interfaces (dependency inversion).
- `Core` has no project references, so it can move into the microservices unchanged in design.

## 3. Deployment diagram (target system)

![Deployment diagram](deployment.png)

This diagram is the proposed design for the grown business; the lab code does not implement the microservices.

## 4. Technologies and booking flow

| Concern | Choice |
|---|---|
| Services | ASP.NET Core Web API (.NET 8) |
| Clients | Flutter (mobile), ASP.NET Core MVC (staff web) |
| Gateway / registry | YARP, Consul |
| Data | SQL Server per service, Redis |
| Messaging | RabbitMQ with MassTransit |
| Resilience | Polly (timeout, retry, circuit breaker) |
| Runtime | Docker, Kubernetes |
| Monitoring | OpenTelemetry, Prometheus, Grafana, Seq |

![Booking flow](booking-flow.png)

1. The app sends the booking request with a token and an idempotency key.
2. The booking service checks membership status, plan limit, overlap and seats, then saves the booking and an outbox message in one transaction.
3. The member gets the answer immediately; the confirmation is sent asynchronously.

**When payment fails:** booking does not call the payment service, so it keeps working. The payment service retries, then publishes `PaymentFailed`. The member is notified, keeps booking during a short grace period (assumed 3 days for a renewal), and is suspended if still unpaid. A first purchase that fails does not activate a membership, but other members are not affected.
