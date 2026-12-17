# Sellow product vision

Sellow is a general-purpose marketplace where consumers can buy from private individuals and registered businesses. Anyone can sell privately without registering a business.

## Product strategy

Sellow aims to make it quick and easy to list an item, find the right offer and complete a purchase. Evaluate the design by watching where people hesitate, repeat information, make mistakes or abandon these tasks. Track successful completion alongside time spent.

One-button purchasing is a long-term design goal. The eligibility rules and exact meaning of the action remain open. The MVP uses hosted Stripe Checkout.

## Seller identities

A person can use one login to sell privately and on behalf of a company. Each listing identifies one seller profile. Buyers see the seller responsible for that listing.

- A private listing shows the person's public username and links to their personal profile.
- A company listing shows the business name and links to its business profile. Sellow checks the business registration during business profile creation. Only a verified business may display the verified business badge on its profile and listings.

For example, a person can list keyboards for their company and sell their own bicycle. The bicycle appears under their username and carries no company badge.

## Business verification

The MVP supports private sellers only. In the first business release, administrators review applications using fictional business data and simulated checks for both registration and authority to represent the business. Clearly label simulated results and badges in the demo. Do not collect real identity documents for demonstrations.

Later, check registration through CEIDG or KRS as appropriate. A registry match alone cannot establish that the applicant may represent the business. Require a separate authority check before granting verified status.

## Account sessions

The long-term goal is for users to view active Sellow sessions and sign out of one or all of them. A full account suspension must revoke existing Sellow sessions and prevent new ones while the suspension remains in effect.

## Seller reputation and enforcement

Each seller profile has its own public identity, listings, sales history, ratings and reviews. A sale and any resulting review count only toward the profile that made the sale. Sharing a login does not combine profiles or transfer reputation between them.

For example, if the company has sold 5,000 keyboards and the person has never sold privately, the bicycle listing shows a new private seller with no ratings.

Sellow can apply restrictions across the entire account for serious violations. An account-wide restriction can affect both profiles without changing how their reputations are calculated.

## Business ownership and management

Initially, only the owner can manage a business profile. Each owner signs in with their own account.

Long term, a business can have multiple members, and a person can own or work for multiple businesses. Members use their own accounts. Each business assigns roles to its members to control what they can do within that business.

For example, someone who owns Keyboard World and manages listings for another business has owner permissions only at Keyboard World. Neither business gains access to that person's private seller profile.

## Product catalog and listings

Sellow supports both shared catalog products and standalone listings. This applies to private and business sellers alike.

For standardized goods, a catalog product describes the item. Each seller's offer specifies the price, condition and sale terms. Buyers can compare offers for the same product. A used keyboard can share a catalog entry with a new one while its offer describes wear or missing accessories.

For unique goods, such as an original painting, the seller can describe the item directly in a standalone listing without creating a shared catalog entry.

## Catalog moderation

When a standardized product is missing, a seller can propose a shared catalog entry and publish a standalone listing while the proposal is under review. The proposal becomes visible in the shared catalog only after approval.

Moderators initially review proposals manually. They can approve a new product, identify an existing match, request changes or reject the proposal. Once a new product is approved or an existing match is found, the listing can be linked to that product as an offer.

## Sales mechanisms

Sellow's long-term scope includes fixed-price purchases, price negotiations and time-limited auctions. In a negotiation, a buyer proposes a price and the seller can accept, decline or counter. In an auction, buyers compete by placing bids.

The proposed rollout starts with fixed-price purchases, followed by negotiations and then auctions. The MVP scope is still open.

## Shopping cart and checkout

Buyers can add items from multiple sellers to one cart, complete one checkout and make one payment for the entire purchase. Sellow groups the purchased items by seller profile and creates one order per seller. Each seller manages fulfillment, shipping, cancellations and returns for their own order independently.

## Payments and seller settlements

Use hosted Stripe Checkout for sandbox payments. Introduce Stripe Connect later for simulated seller settlements. No real money moves.

Initially, private and business sellers follow the same rule. After checkout, each seller's proceeds remain pending for their own order. They become eligible for simulated withdrawal when the buyer accepts that order or 48 hours after confirmed delivery, whichever comes first. An open dispute blocks release for the affected order until resolution. Other sellers' orders follow their own timelines.

Long term, Sellow may adjust release timing based on seller and transaction risk. The criteria and timing are still open.

## Order history

Each order line captures the purchased item's name, selected configuration, quantity, agreed unit price and currency. Order history reads those values from the order even after a product is renamed, a price changes or a listing is deleted. Rendering the purchase record must work without calling Catalog or Listings.

## Cancellations and refunds

If a seller cannot fulfill an order after payment, Sellow automatically cancels that seller's order and refunds the buyer for its items and applicable shipping costs. Other orders continue unless the buyer chooses to cancel eligible orders that have not yet shipped.

Long term, buyers can cancel all eligible orders from a purchase, one seller's order, an individual order item or part of the quantity ordered. For example, a buyer who ordered five identical units can cancel two and keep three.

## Shipping and delivery

Sellers can offer delivery through carriers integrated with Sellow, arrange their own shipping or offer personal collection. The MVP uses simulated shipping and tracking. InPost is the first planned external carrier after the MVP. Additional carriers, shipping labels and automated delivery updates can follow.

## Delivery confirmation

Confirmed receipt starts the 48-hour protection period. Receipt alone does not mean the buyer accepts the product. Explicit acceptance allows earlier release of funds under the settlement rules.

- For integrated couriers, the carrier confirms delivery. For lockers and pickup points, the carrier confirms collection by the buyer. Arrival at the pickup location does not start the clock.
- For personal collection, the buyer gives the seller a one-time pickup code at handover. Sellow confirms receipt when the seller successfully redeems the code.
- For untracked shipments, the buyer confirms receipt. If the buyer remains unresponsive after reminders, the seller can submit delivery evidence for administrative review. Approval confirms receipt. Buyer silence alone never triggers automatic confirmation.

## Returns, complaints and disputes

Buyers and sellers first try to resolve issues directly through Sellow. The reason for the request determines the initial workflow.

- A return covers a change of mind.
- A complaint covers a problem such as damage, a defect or an inaccurate description.
- A dispute escalates an unresolved issue to Sellow. An administrator reviews evidence from both parties and decides the outcome.

Possible resolutions include a full or partial refund, a replacement, or a return followed by a refund. Reporting a problem suspends release of any pending proceeds for the affected order while the issue is open. Other sellers' orders continue independently.

## Messaging

Sellow supports real-time conversations tied to a listing, seller order, price negotiation, complaint, dispute or support request. Personal and business profiles have separate inboxes. Only authorized business members can access the business inbox.

Messages can document an agreement. Accepting a price proposal, issuing a refund or resolving a dispute requires a separate authorized action.

The proposed rollout starts with persistent text conversations for listings and orders. Real-time delivery, unread counts and attachments follow. Later additions include read receipts, typing indicators, moderation and dispute integration.

## Notifications

Users can choose how to receive notifications by category across in-app notifications, email and web push. Categories include orders, payments, shipping, messages, price changes, auctions, disputes, account security and marketing.

A failed notification must leave the underlying business action intact. For example, if email delivery fails after checkout, Sellow retries the confirmation independently of the completed order.

The proposed rollout starts with in-app notifications and transactional email, followed by real-time updates and notification preferences. Web push, grouping, digests and quiet hours can follow.

## Search and product discovery

Buyers can switch between product and offer views for the same search.

- Product view groups matching offers under each catalog product and shows the lowest matching price and number of matching offers.
- Offer view shows each matching seller offer separately.

Standalone listings appear individually in both views.

## Categories and product attributes

Administrators manage a category tree and configure attributes for each category. Child categories inherit relevant attributes from their parents and can add their own. For example, keyboards can inherit brand from electronics and add keyboard layout and switch type.

Administrators can define an attribute's data type, allowed values and whether it is required, searchable, filterable or comparable. Sellow uses the applicable attributes to generate seller forms and buyer search filters.

The proposed rollout starts with a small category tree and configurable attributes. Inheritance and advanced validation can follow.

## Product variants

Category settings determine which attributes distinguish variants of a catalog product. For example, a phone can vary by color and storage capacity, while shoes can vary by color and size.

Buyers select a configuration on the product page and see only offers for that variant. Each seller manages price and stock independently for each configuration they offer. Selling the last black 128 GB phone from one seller leaves that seller's other configurations and other sellers' stock unchanged.

Products without meaningful variations and unique standalone listings do not require variant selection.

## Product and seller reviews

Only verified buyers can leave reviews. Buyers rate the seller separately from the product. Seller ratings contribute to the reputation of the seller profile that fulfilled the order.

Catalog products have an overall rating based on all their product reviews. For products with variants, each review identifies the purchased configuration. Buyers can filter reviews by variant and see its rating and review count. Standalone listings support seller reviews only.

Reviews support written feedback, photo attachments, editing, helpful votes, reporting, seller responses and administrative moderation.

## Launch market and localization

Sellow launches in Poland with domestic shipping, PLN transactions and verification for Polish businesses. Buyers and sellers can use the interface in Polish or English. Changing the interface language leaves the marketplace, transaction currency and shipping coverage unchanged.

Support localization from the beginning. Use English for source code and technical documentation. Additional markets, currencies and cross-border shipping remain possible future expansions.

## Open questions

- How should Sellow handle a refund if the seller has already withdrawn the proceeds?
- What return and complaint policies apply to private and business sales, and when can either party escalate?

- What evidence will establish an applicant's authority to represent a real business?
- What can a business profile do while verification is pending?
- What should happen to a live listing if its catalog proposal is rejected?
- How should shipping charges be recalculated when only part of a seller's order is cancelled?
