# 04: Send stock changes to regional queues

**What to build:** An application developer can send a stock change to the EU
or US queue with `POST /stock/{region}`. Both queues carry the same message
type. The endpoint selects the keyed sender for the region, and one consumer
class handles both queues.

The US queue has its own serializer that writes enums as integers. The EU queue
writes them as strings. The developer can compare the two message bodies and see
that the consumer reads both.

See the "Stock" section and user stories 21-28 and 40 in
`.scratch/sample-api-new-features/spec.md`.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] `StockChanged` is registered for the queues with the logical entity names
  `stock-eu` and `stock-us`. Both use the existing `ServiceBus` connection and
  are created on startup.
- [x] One consumer class is registered for each queue by its logical entity
  name.
- [x] `POST /stock/eu` and `POST /stock/us` use the keyed sender of their
  queue.
- [x] An unknown region returns 404.
- [x] The message carries its region and an enum with the reason of the change.
  `GET /received` shows the region.
- [x] `stock-us` sets `MessageSerializer` to a JSON serializer that writes enums
  as integers. `stock-eu` uses the application-wide serializer.
- [x] The prices scenario and its unkeyed sender don't change.
- [x] The HTTP request file has a request for each region.
- [x] The sample README describes several entities per message type, keyed
  senders, and the serializer per entity. It says that the serializer of
  `stock-us` ignores `UseCustomMessageSerializer` and the application-wide
  JSON options.
- [x] With hosted services disabled and a placeholder connection string, the
  sample starts and returns 404 for an unknown region.
- [x] The solution builds, and existing tests pass unchanged. If Docker isn't
  available for the integration tests, the ticket says they didn't run.
- [x] Changed Markdown files pass markdownlint.
- [x] The ticket lists sending and consuming through both queues, and comparing
  the message bodies in a real namespace, as not run.

## Comments

Implemented on 2026-12-24. The changes are uncommitted in the working tree.

Decisions:

- The request body has `productId`, `quantityChange`, and `reason`. The region
  comes from the route.
- Region names are case-sensitive, so `POST /stock/EU` returns 404. The message
  and the README use lowercase names.
- The 404 is a problem response that lists the valid regions. ASP.NET Core binds
  the body first, so an invalid body returns 400 even for an unknown region.
- The endpoint gets both senders with `[FromKeyedServices]`, which keeps its
  dependencies explicit.
- The queue settings are in `ServiceBus:Stock:Eu` and `ServiceBus:Stock:Us`. The
  queues are named `sample-stock-eu` and `sample-stock-us`.
- The HTTP request file also has a request for an unknown region.
- No automated tests were added, because the spec rules out a test project for
  the sample.

Checks that ran:

- The solution built in Release with no warnings or errors.
- All 246 existing integration tests passed unchanged against the emulator in
  Docker.
- The sample ran with hosted services disabled and a placeholder connection
  string. `POST /stock/apac` and `POST /stock/EU` returned 404, and
  `GET /received` returned an empty list.
- A throwaway program, since deleted, ran the sample against the emulator with
  the other enabled entities turned off. Startup created both queues. The `eu`
  body had `"reason":"Sold"` and the `us` body had `"reason":1`. With
  `UseCustomMessageSerializer` on, only the `eu` message had the `messageType`
  property. After a restart with consumers, `StockChangedConsumer` read both
  messages, and `GET /received` showed their regions.
- markdownlint passed for the sample README and this ticket.
- The code review found no standards violations and no missing requirements. One
  README sentence was reworded after it.

Checks not run, because they need a real namespace:

- Sending and consuming through `stock-eu` and `stock-us`.
- Comparing the message bodies of the two queues.
