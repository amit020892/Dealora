# Dealora offer content standard

Dealora's vendor and admin offer studios use a Groupon-inspired, customer-transparency-first content structure. This is an original Dealora field model informed by Groupon's public customer help and merchant campaign guidance; it does not copy Groupon page copy or branding.

## Offer creation sections

### 1. Basic campaign information
- Offer title and short subtitle
- Category and merchant/vendor
- Short summary and full "About this deal" story
- Primary cover image and optional image gallery

### 2. Highlights and value
- Customer-facing highlights (one per line)
- Exact inclusions and exclusions
- Current selling price, original/reference price, discount and savings
- Optional offer tiers / variants with a clear description of what each tier includes

### 3. Redemption and booking
- Redemption method: in-store, online, appointment, delivery or event
- Step-by-step redemption instructions
- Whether booking is required or recommended
- Booking URL and contact phone
- Valid days and hours, blackout dates and advance notice
- Voucher validity period

### 4. Fine print and policies
- Prominent fine print and material restrictions
- Per-customer purchase limit, total voucher cap and daily redemption capacity
- Guest/group limit, age restrictions and service duration
- Cancellation, rescheduling and refund policy

### 5. Location and fulfilment
- Branch/location name, complete address, landmark, PIN code and map link
- Additional redemption locations
- Product SKU and stock quantity when applicable
- Shipping/delivery areas, charges and estimated timelines for goods

### 6. Campaign scheduling and discoverability
- Start/end date, featured placement and moderation status
- SEO title and description fields are reserved in the persisted detail model for the next metadata UI pass.

## Validation and publishing rules

- The vendor must be approved before creating an offer.
- Offer title, summary, category, price, reference price, cover image and active dates are required.
- Offer price cannot exceed the original/reference price; dates must be valid.
- Require accurate inclusion/exclusion and redemption information. Material limitations must be disclosed in fine print and cannot contradict the offer summary.
- Never publish claims that cannot be substantiated, misleading reference prices, unavailable inventory, or terms that differ from what the customer receives.
- Admin moderation remains required before a vendor offer is published.
- The customer offer card exposes a "View deal details" section for highlights, inclusions, exclusions, redemption, validity, fine print, policies and location.

## Data storage

Offer detail fields are stored in `Offers.DetailsJson` as a structured JSON object. SQLite demo startup adds this column to existing databases without requiring users to delete their local database. SQL Server uses migration `202612240002_AddOfferDetails`.

## Reference material

- [Groupon — Buying Groupons](https://www.groupon.com/faq/getting-started-with-groupon/buying-groupons): explains Highlights, About the Deal and Need to Know sections.
- [Groupon — Merchant FAQ](https://www.groupon.com/merchant/frequently-asked-questions/): describes campaign price, discount, redemption limits, expiration, fine print, images and multiple locations.
- [Groupon — Customer Transparency Policy](https://www.groupon.com/legal/customer-transparency): emphasizes accurate descriptions, available inventory and visible, non-contradictory disclaimers.
- [Groupon — Merchant campaign overview](https://partner.groupon.com/merchant): discusses option tiers, capacity, redemption rules, business verification and payout reporting.

Dealora uses these as product research references only. Dealora's own policies, applicable Indian consumer law, tax treatment and vendor contracts must govern the actual marketplace.
