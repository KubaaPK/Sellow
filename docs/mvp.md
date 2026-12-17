# Sellow MVP

The first complete version supports fixed-price sales between private individuals in Poland. Buyers can purchase items from multiple sellers in one checkout, pay in a sandbox and follow each order through simulated delivery. Transactions use PLN. The interface supports Polish and English.

## Release roadmap

| Version | Release | Demonstrable outcome |
| --- | --- | --- |
| v0.1.0 | Identity | Users register, verify email, sign in and out, recover access and manage a personal profile. |
| v0.2.0 | Marketplace | Sellers publish, edit and manage listings. |
| v0.3.0 | Discovery | Buyers browse, search, filter and sort listings. |
| v0.4.0 | Shopping | Buyers manage a multi-seller cart. |
| v0.5.0 | Ordering | Buyers place orders without overselling stock. |
| v0.6.0 | Payments | Buyers complete one sandbox payment through hosted Stripe Checkout. Sellow handles payment success and failure even if the buyer closes the browser. |
| v0.7.0 | Fulfillment | Sellers process orders and simulate delivery. |
| v0.8.0 | Administration | Administrators moderate users and listings. |
| v0.9.0 | Hardening | Verify end-to-end workflows and address performance and reliability issues. |
| v1.0.0 | MVP | Demonstrate the complete marketplace on a deployed instance. |

### Identity and onboarding

Delegate registration, email verification, sign-in and account recovery to [Microsoft Entra External ID](technology-stack.md#customer-authentication). Keep passwords and password hashes out of Sellow. Store the marketplace profile and its link to the external identity locally. Sellow remains responsible for validating authentication, managing its own sessions and enforcing permissions.

On authenticated access, check whether the external identity already has a local profile. An existing user continues without repeating onboarding, subject to Sellow's permissions. A new user chooses a username, provides required profile details and accepts the marketplace terms before Sellow creates the profile. Signing in alone does not create one.

If a user leaves before completing onboarding, prompt them again on their next authenticated visit. If the profile lookup fails, offer a retry. Only a successful lookup can establish that a profile is missing. Retrying or submitting concurrently must create at most one profile for the same external identity.

## Included capabilities

| Area | Scope |
| --- | --- |
| Accounts | Registration, authentication, email verification, password recovery, personal profiles and account management |
| Listings | Create, edit, publish and remove standalone listings with images and fixed prices |
| Discovery | Basic category hierarchy, browsing, search, filters and sorting |
| Inventory | Manage stock and prevent overselling when purchases overlap |
| Cart and checkout | Manage quantities across sellers, enter a delivery address and place orders with one sandbox payment |
| Orders | Create one independently managed order per seller, maintain order history and simulate shipping and delivery |
| Notifications | Essential transactional emails, including order confirmation |
| Administration | Basic user and listing moderation |

## End-to-end demonstration

1. Register and verify two private seller accounts. Publish an item with images from each account.
2. Use a separate buyer account to find both listings and add them to one cart.
3. Enter a delivery address and complete a single sandbox payment.
4. Verify that the buyer receives confirmation and can see both orders in their history.
5. Have each seller process their own order. Simulate shipping and delivery independently.
6. Verify that the buyer can see both completed orders and that each listing's stock reflects the purchase.

## Engineering expectations from the first release

Use the [architectural priorities](architecture/quality-attributes.md) to evaluate trade-offs. During hardening, check responsiveness on representative workflows and address measured problems.

Use automated tests, continuous integration, database migrations, structured logging, consistent error handling, security and authorization checks, responsive and accessible interfaces, technical documentation and incremental deployment. Keep local development and testing Docker-free. Use containerization in CI and deployment as described in the [technology decisions](technology-stack.md#database).

## Deferred beyond the MVP

- Business profiles, verification, organization membership and role-based permissions.
- Shared catalog, product variants, advanced dynamic attributes, advanced search and recommendations.
- Auctions, negotiations, real-time messaging, reviews and reputation.
- Seller wallets, advanced settlements, disputes, returns and external shipping integrations.

See the [product vision](product-vision.md) for longer-term workflows. Capabilities outside the agreed scope require a separate scope decision.
