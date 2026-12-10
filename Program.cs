
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// Service Booking Model
public class ServiceBooking
{
    public int BookingId { get; set; }
    public string CustomerName { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public decimal Amount { get; set; }
}

// Custom Exception
public class InvalidBookingException : Exception
{
    public InvalidBookingException(string message)
        : base(message)
    {
    }
}

// Booking Service
public class BookingService
{
    private readonly HashSet<string> availableServices = new()
    {
        "AC Repair",
        "Plumbing",
        "Electrical",
        "TV Repair"
    };

    // Booking Validation
    public void ValidateBooking(ServiceBooking booking)
    {
        if (booking.BookingId <= 0)
        {
            throw new InvalidBookingException(
                "Invalid booking ID.");
        }

        if (string.IsNullOrWhiteSpace(booking.CustomerName))
        {
            throw new InvalidBookingException(
                "Customer name is required.");
        }

        if (!availableServices.Contains(booking.ServiceName))
        {
            throw new InvalidBookingException(
                "Requested service is not available.");
        }

        if (booking.Amount <= 0)
        {
            throw new InvalidBookingException(
                "Booking amount must be greater than zero.");
        }
    }

    // Asynchronous Booking Processing
    public async Task ProcessBookingAsync(ServiceBooking booking)
    {
        try
        {
            Console.WriteLine(
                $"\nProcessing Booking: {booking.BookingId}");

            ValidateBooking(booking);

            // Simulate asynchronous service processing
            await Task.Delay(2000);

            Console.WriteLine(
                $"Booking {booking.BookingId}: Confirmed");

            Console.WriteLine(
                $"Customer: {booking.CustomerName}");

            Console.WriteLine(
                $"Service: {booking.ServiceName}");

            Console.WriteLine(
                $"Amount: Rs.{booking.Amount:F2}");
        }
        catch (InvalidBookingException ex)
        {
            Console.WriteLine(
                $"Booking {booking.BookingId} Failed: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Unexpected Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine(
                $"Booking {booking.BookingId}: Processing Finished");
        }
    }
}

class Program
{
    static async Task Main()
    {
        Console.WriteLine("FIXIT - SERVICE HUB");
        Console.WriteLine("Module 4 - Exception Handling & Async");
        Console.WriteLine("=====================================");

        BookingService bookingService = new();

        // Valid Booking
        ServiceBooking booking1 = new()
        {
            BookingId = 101,
            CustomerName = "Anbu",
            ServiceName = "AC Repair",
            Amount = 1200m
        };

        // Invalid Amount
        ServiceBooking booking2 = new()
        {
            BookingId = 102,
            CustomerName = "Babu",
            ServiceName = "Plumbing",
            Amount = -450m
        };

        // Invalid Service
        ServiceBooking booking3 = new()
        {
            BookingId = 103,
            CustomerName = "Chitra",
            ServiceName = "Car Repair",
            Amount = 1500m
        };

        // Valid Booking
        ServiceBooking booking4 = new()
        {
            BookingId = 104,
            CustomerName = "David",
            ServiceName = "Electrical",
            Amount = 900m
        };

        // Process multiple bookings concurrently
        await Task.WhenAll(
            bookingService.ProcessBookingAsync(booking1),
            bookingService.ProcessBookingAsync(booking2),
            bookingService.ProcessBookingAsync(booking3),
            bookingService.ProcessBookingAsync(booking4)
        );

        Console.WriteLine(
            "\nAll Booking Requests Processed.");

        Console.WriteLine(
            "Module 4 Executed Successfully.");
    }
}
