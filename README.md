# Room Booking API
A simple hotel room booking API built with ASP.NET Core and Entity Framework Core, using an underlying SQLite database.
This project was completed as a technical take-home assignment.

The API allows clients to:
* Search for hotel by name
* Find available rooms between two dates for a given number of guests
  * As guests may wish to split their group across multiple rooms, rooms are returned which are suitable for groups of a size up to and including the group size i.e. groups of 1 will only be returned single rooms, groups of 2 will be returned single and double rooms, etc.
* Create a booking for a given hotel room at a given hotel between two dates (inclusive)
* Retrieve booking details by reference
* Reset and seed the database for testing purposes
* Explore / test the API via Swagger

# Business Rules

* Hotels have 3 room types - single, double, deluxe
  * Deluxe was interpreted as being for 3 or more people (like a suite)
* Hotels have 6 rooms each
  * This is only enforced through seeding, which will create 6 rooms per hotel in the database
* A room cannot be double booked for any given night
  * Each booking slot for a room (representing one night at a room in a given hotel) has a nullable booking reference GUID which is checked in a transaction when attempting to make a booking (and also when searching for available rooms)
* Any booking at the hotel must not require guests to change rooms at any point during their stay
  * Bookings are associated with a single room within a contiguous date range, and when searching for available rooms, only rooms which are available for the entire duration of the specified date range are returned.
* Booking numbers should be unique - they should not overlap at any given time
  * Booking numbers are GUIDs, making it extremely mathematically unlikely for them to overlap (essentially impossible in practice)
* A room cannot be occupied by more people than its capacity
  * As there is no number of guests associated with a booking when it is made, this is not satisfied currently - when making a booking it is assumed that it is for an appropriate number of guests.

# Limitations
* As mentioned, a booking is made by setting a booking number on a booking slot, but it is not checked or enforced whether or not there are too many people for the room being booked. This could be corrected by taking a group size when creating a booking for a particular room and validating at that point. Group size could also be stored together with the booking slot, so that it can be retrieved when retrieving a booking by booking reference.
* Seeding is semi-random. Therefore without easy direct access to the database (i.e. when running in Azure) it is not easy to test whether or not the endpoint responses align with the seeded data. Seeding also currently only creates single night bookings (although you can create multi-night bookings with the API), and only creates booking slots for the first 30 days of October 2025.
* The use of 'booking slots' means that there are a finite number of booking slots based on the slots in the database - you cannot create bookings beyond the dates to which booking slots have been created. It is assumed that this system might have a separate periodic job that creates new slots - for example so that you're covered for bookings for the next two years.

# How to use

Either -
* Build and run source code
* Swagger UI for instance deployed in Azure can be accessed at https://roombookingapi20251002171102-ephhepd8g0a8b6e7.ukwest-01.azurewebsites.net/swagger/index.html
