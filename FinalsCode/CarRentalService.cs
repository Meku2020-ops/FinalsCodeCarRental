using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.SqlClient;

namespace FinalsCode
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string Category { get; set; } = "Sedan";
        public string PlateNumber { get; set; } = "";
        public int Seaters { get; set; } = 5;
        public decimal DailyRate { get; set; }
        public string Status { get; set; } = "Available";
        public string ExteriorPhoto { get; set; } = "";
        public string InteriorPhoto { get; set; } = "";
        public string DisplayName => Brand + " " + Model + " (" + Category + ", " + Seaters + "-Seater) - ₱" + DailyRate.ToString("F2") + "/day [" + Status + "]";
    }


    public class Rental
    {
        public int RentalId { get; set; }
        public string CustomerName { get; set; } = "";
        public string CustomerPhone { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string IdType { get; set; } = "";
        public string CustomerAddress { get; set; } = "";
        public int CarId { get; set; }
        public string CarName { get; set; } = "";
        public DateTime RentDate { get; set; } = DateTime.Now;
        public DateTime ReturnDate { get; set; } = DateTime.Now.AddDays(3);
        public int TotalDays { get; set; } = 3;
        public decimal TotalCost { get; set; }
        public decimal RescheduleFee { get; set; }
        public string PickupLocation { get; set; } = "";
        public string PaymentMethod { get; set; } = "";
        public string SpecialRequest { get; set; } = "";
        public string DriverLicensePath { get; set; } = "";
        public string ValidIdPath { get; set; } = "";
        public decimal PenaltyPerHour { get; set; } = 100.00m;
        public int OverdueHours { get; set; }
        public decimal PenaltyAmount { get; set; }
        public decimal GrandTotal => TotalCost + PenaltyAmount;
        public string Status { get; set; } = "Active";
        public bool IsCarCurrentlyRented { get; set; }
    }



    public class DashboardStats
    {
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int RentedCars { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class BookingCartItem
    {
        public int CarId { get; set; }
        public string CarName { get; set; } = "";
        public decimal DailyRate { get; set; }
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public int TotalDays => (ReturnDate.Date - PickupDate.Date).Days;
        public decimal Subtotal => DailyRate * TotalDays;
        public string BookingType => (PickupDate.Date == DateTime.Today) ? "Active (Today)" : "Reserved (Advance)";
    }

    public class RentalDateRange
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class PickupNotification
    {
        public int NotificationId { get; set; }
        public int RentalId { get; set; }
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public string NotificationType { get; set; } = "BookingReady";
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class CustomerProfile
    {
        public string CustomerName { get; set; } = "";
        public string CustomerPhone { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string IdType { get; set; } = "";
        public string CustomerAddress { get; set; } = "";
        public string DriverLicensePath { get; set; } = "";
        public string ValidIdPath { get; set; } = "";
        public int TotalBookings { get; set; }
        public DateTime LastBookingDate { get; set; }
    }

    public static class CarRentalService
    {
        public const decimal RescheduleFeeAmount = 300.00m;

        private static readonly string PrimaryConnectionString =
            "Server=DESKTOP-FQR1QOV\\SQLEXPRESS;Database=CarRentalDB;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=5;";

        private static readonly string SecondaryConnectionString =
            "Server=RIAMU\\SQLEXPRESS;Database=CarRentalDB;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=5;";

        public static string ConnectionString { get; set; } = PrimaryConnectionString;
     private static SqlConnection OpenConnection()
        {
            SqlConnection con = new SqlConnection(ConnectionString);
            try
            {
                con.Open();
                return con;
            }
            catch
            {
                con.Dispose();

                string fallbackConnectionString;
                if (ConnectionString.IndexOf("RIAMU\\SQLEXPRESS", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    fallbackConnectionString = PrimaryConnectionString;
                }
                else
                {
                    fallbackConnectionString = SecondaryConnectionString;
                }

                SqlConnection fallbackCon = new SqlConnection(fallbackConnectionString);
                try
                {
                    fallbackCon.Open();
                    ConnectionString = fallbackConnectionString;
                    return fallbackCon;
                }
                catch
                {
                    fallbackCon.Dispose();
                    throw;
                }
            }
        }
        public static bool EnsureDatabaseTables(out string message)
        {
            try
            {
                using (SqlConnection con = OpenConnection())
                {

                    string createCarsSql = @"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Cars')
BEGIN
    CREATE TABLE Cars (
        CarId INT IDENTITY(1,1) PRIMARY KEY,
        Brand NVARCHAR(50) NOT NULL,
        Model NVARCHAR(50) NOT NULL,
        Category NVARCHAR(50) NOT NULL,
        PlateNumber NVARCHAR(20) UNIQUE NOT NULL,
        Seaters INT NOT NULL DEFAULT 5,
        DailyRate DECIMAL(18,2) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Available',
        IsArchived BIT NOT NULL DEFAULT 0
    );

    EXEC(N'
        INSERT INTO Cars (Brand, Model, Category, PlateNumber, Seaters, DailyRate, Status) VALUES
        (''Toyota'', ''Camry SE'', ''Sedan'', ''ABC-1234'', 5, 45.00, ''Available''),
        (''Honda'', ''CR-V Hybrid'', ''SUV'', ''CRV-5678'', 5, 65.00, ''Available''),
        (''Tesla'', ''Model 3 Long Range'', ''Electric'', ''TSL-9988'', 5, 85.00, ''Available''),
        (''Ford'', ''Mustang GT'', ''Sports'', ''MST-4040'', 4, 95.00, ''Available''),
        (''BMW'', ''330i M Sport'', ''Luxury'', ''BMW-3301'', 5, 110.00, ''Available''),
        (''Hyundai'', ''Tucson Ultimate'', ''SUV'', ''TUC-7721'', 5, 55.00, ''Available''),
        (''Nissan'', ''Altima SV'', ''Sedan'', ''NSN-3344'', 5, 42.00, ''Available''),
        (''Mercedes-Benz'', ''C300 Sedan'', ''Luxury'', ''MBZ-8899'', 5, 125.00, ''Available'');
    ');
END;";

                    string migrateCarsSql = @"
IF COL_LENGTH('Cars', 'Seaters') IS NULL
BEGIN
    ALTER TABLE Cars ADD Seaters INT NOT NULL DEFAULT 5;
    EXEC(N'UPDATE Cars SET Seaters = 4 WHERE PlateNumber = ''MST-4040'';');
END;
IF COL_LENGTH('Cars', 'ExteriorPhoto') IS NULL ALTER TABLE Cars ADD ExteriorPhoto NVARCHAR(260) NULL;
IF COL_LENGTH('Cars', 'InteriorPhoto') IS NULL ALTER TABLE Cars ADD InteriorPhoto NVARCHAR(260) NULL;
IF COL_LENGTH('Cars', 'IsArchived') IS NULL ALTER TABLE Cars ADD IsArchived BIT NOT NULL DEFAULT 0;";

                    string createRentalsSql = @"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Rentals')
BEGIN
    CREATE TABLE Rentals (
        RentalId INT IDENTITY(1001,1) PRIMARY KEY,
        CustomerName NVARCHAR(100) NOT NULL,
        CustomerPhone NVARCHAR(50) NOT NULL,
        CustomerEmail NVARCHAR(100) NULL,
        IdType NVARCHAR(50) NULL,
        CustomerAddress NVARCHAR(200) NULL,
        CarId INT NOT NULL,
        RentDate DATETIME NOT NULL DEFAULT GETDATE(),
        ReturnDate DATETIME NOT NULL,
        TotalDays INT NOT NULL,
        TotalCost DECIMAL(18,2) NOT NULL,
        RescheduleFee DECIMAL(18,2) NOT NULL DEFAULT 0.00,
        PickupLocation NVARCHAR(100) NULL,
        PaymentMethod NVARCHAR(50) NULL,
        SpecialRequest NVARCHAR(300) NULL,
        DriverLicensePath NVARCHAR(300) NULL,
        ValidIdPath NVARCHAR(300) NULL,
        PenaltyPerHour DECIMAL(18,2) NOT NULL DEFAULT 100.00,
        OverdueHours INT NOT NULL DEFAULT 0,
        PenaltyAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
        CONSTRAINT FK_Rentals_Cars FOREIGN KEY (CarId) REFERENCES Cars(CarId)
    );
END;";

                    string migrateRentalsSql = @"
IF COL_LENGTH('Rentals', 'CustomerEmail') IS NULL ALTER TABLE Rentals ADD CustomerEmail NVARCHAR(100) NULL;
IF COL_LENGTH('Rentals', 'IdType') IS NULL ALTER TABLE Rentals ADD IdType NVARCHAR(50) NULL;
IF COL_LENGTH('Rentals', 'CustomerAddress') IS NULL ALTER TABLE Rentals ADD CustomerAddress NVARCHAR(200) NULL;
IF COL_LENGTH('Rentals', 'PickupLocation') IS NULL ALTER TABLE Rentals ADD PickupLocation NVARCHAR(100) NULL;
IF COL_LENGTH('Rentals', 'PaymentMethod') IS NULL ALTER TABLE Rentals ADD PaymentMethod NVARCHAR(50) NULL;
IF COL_LENGTH('Rentals', 'SpecialRequest') IS NULL ALTER TABLE Rentals ADD SpecialRequest NVARCHAR(300) NULL;
IF COL_LENGTH('Rentals', 'DriverLicensePath') IS NULL ALTER TABLE Rentals ADD DriverLicensePath NVARCHAR(300) NULL;
IF COL_LENGTH('Rentals', 'ValidIdPath') IS NULL ALTER TABLE Rentals ADD ValidIdPath NVARCHAR(300) NULL;
IF COL_LENGTH('Rentals', 'PenaltyPerHour') IS NULL ALTER TABLE Rentals ADD PenaltyPerHour DECIMAL(18,2) NOT NULL DEFAULT 100.00;
IF COL_LENGTH('Rentals', 'OverdueHours') IS NULL ALTER TABLE Rentals ADD OverdueHours INT NOT NULL DEFAULT 0;
IF COL_LENGTH('Rentals', 'PenaltyAmount') IS NULL ALTER TABLE Rentals ADD PenaltyAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00;
IF COL_LENGTH('Rentals', 'RescheduleFee') IS NULL ALTER TABLE Rentals ADD RescheduleFee DECIMAL(18,2) NOT NULL DEFAULT 0.00;";

                    using (SqlCommand cmd = new SqlCommand(createCarsSql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(migrateCarsSql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(createRentalsSql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(migrateRentalsSql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string createNotificationsSql = @"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Notifications')
BEGIN
    CREATE TABLE Notifications (
        NotificationId INT IDENTITY(1,1) PRIMARY KEY,
        RentalId INT NOT NULL,
        Title NVARCHAR(150) NOT NULL,
        Message NVARCHAR(500) NOT NULL,
        NotificationType NVARCHAR(50) NOT NULL DEFAULT 'BookingReady',
        IsRead BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END;";

                    using (SqlCommand cmd = new SqlCommand(createNotificationsSql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    message = "Cars, Rentals, and Notifications tables verified / created successfully!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }


        public static List<Car> GetCars()
        {
            return ReadCars("SELECT " + CarColumns + " FROM Cars WHERE IsArchived = 0 ORDER BY CarId ASC");
        }

        public static List<Car> GetAvailableCars()
        {
            return ReadCars("SELECT " + CarColumns + " FROM Cars WHERE IsArchived = 0 AND Status = 'Available' ORDER BY Brand ASC");
        }

        public static List<Car> GetAllCarsForBooking()
        {
            return ReadCars("SELECT " + CarColumns + " FROM Cars WHERE IsArchived = 0 ORDER BY Brand ASC");
        }

        public static List<Car> GetAvailableCarsForDates(
            DateTime pickupDate,
            DateTime returnDate,
            bool requireCurrentlyAvailable = false,
            int excludeRentalId = 0)
        {
            var list = new List<Car>();
            DateTime start = pickupDate.Date;
            DateTime end = returnDate.Date;
            if (end <= start) end = start.AddDays(1);
            bool mustBeAvailableNow = requireCurrentlyAvailable || start == DateTime.Today;

            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    string sql = @"
SELECT c.CarId, c.Brand, c.Model, c.Category, c.PlateNumber, c.Seaters, c.DailyRate, c.Status, c.ExteriorPhoto, c.InteriorPhoto
FROM Cars c
WHERE c.IsArchived = 0
  AND c.Status <> 'Maintenance'
  AND (@MustBeAvailable = 0 OR c.Status = 'Available')
  AND NOT EXISTS (
      SELECT 1 FROM Rentals r
      WHERE r.CarId = c.CarId
        AND r.RentalId <> @ExcludeRentalId
        AND r.Status IN ('Active', 'Overdue', 'Reserved')
        AND r.RentDate <= @ReturnDate
        AND r.ReturnDate >= @PickupDate
  )
ORDER BY c.Brand ASC";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@MustBeAvailable", mustBeAvailableNow ? 1 : 0);
                        cmd.Parameters.AddWithValue("@ExcludeRentalId", excludeRentalId);
                        cmd.Parameters.AddWithValue("@PickupDate", start);
                        cmd.Parameters.AddWithValue("@ReturnDate", end);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapCar(reader));
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return list;
        }

        // Checks if a car already has an active/advance booking that overlaps with the requested dates.
        // Returns true if there IS a conflict (car is NOT free for those dates).
        public static bool HasDateConflict(SqlConnection con, int carId, DateTime pickupDate, DateTime returnDate, int excludeRentalId = 0)
        {
            return HasDateConflict(con, null, carId, pickupDate, returnDate, excludeRentalId);
        }

        public static bool HasDateConflict(SqlConnection con, SqlTransaction? tx, int carId, DateTime pickupDate, DateTime returnDate, int excludeRentalId = 0)
        {
            string sql = @"
SELECT COUNT(*) FROM Rentals
WHERE CarId = @CarId
  AND Status IN ('Active', 'Overdue', 'Reserved')
  AND RentalId <> @ExcludeId
  AND RentDate <= @ReturnDate
  AND ReturnDate >= @PickupDate";

            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddWithValue("@CarId", carId);
                cmd.Parameters.AddWithValue("@ExcludeId", excludeRentalId);
                cmd.Parameters.AddWithValue("@PickupDate", pickupDate.Date);
                cmd.Parameters.AddWithValue("@ReturnDate", returnDate.Date);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private static void LockCarSchedule(SqlConnection con, SqlTransaction tx, int carId)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT CarId FROM Cars WITH (UPDLOCK, HOLDLOCK) WHERE CarId = @CarId AND IsArchived = 0", con, tx))
            {
                cmd.Parameters.AddWithValue("@CarId", carId);
                cmd.ExecuteScalar();
            }
        }

        public static bool TryGetOccupiedDateRanges(
            int carId,
            List<int> excludedRentalIds,
            out List<RentalDateRange> ranges,
            out string error)
        {
            ranges = new List<RentalDateRange>();
            error = "";

            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    string exclusions = "";
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.Parameters.AddWithValue("@CarId", carId);
                        if (excludedRentalIds != null)
                        {
                            for (int index = 0; index < excludedRentalIds.Count; index++)
                            {
                                string parameterName = "@ExcludedRental" + index;
                                exclusions += " AND RentalId <> " + parameterName;
                                cmd.Parameters.AddWithValue(parameterName, excludedRentalIds[index]);
                            }
                        }
                        cmd.CommandText = @"
SELECT RentDate, ReturnDate
FROM Rentals
WHERE CarId = @CarId
  AND Status IN ('Active', 'Overdue', 'Reserved')" + exclusions + @"
ORDER BY RentDate, RentalId";

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ranges.Add(new RentalDateRange
                                {
                                    StartDate = Convert.ToDateTime(reader["RentDate"]).Date,
                                    EndDate = Convert.ToDateTime(reader["ReturnDate"]).Date
                                });
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ranges.Clear();
                error = ex.Message;
                return false;
            }
        }

        public static string DescribeDateConflict(int carId, DateTime pickupDate, DateTime returnDate, int excludeRentalId = 0)
        {
            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    return DescribeDateConflict(con, null, carId, pickupDate, returnDate, excludeRentalId);
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static string DescribeDateConflict(SqlConnection con, SqlTransaction? tx, int carId, DateTime pickupDate, DateTime returnDate, int excludeRentalId = 0)
        {
            string sql = @"
SELECT r.RentalId, r.CustomerName, r.RentDate, r.ReturnDate, r.Status
FROM Rentals r
WHERE r.CarId = @CarId
  AND r.Status IN ('Active', 'Overdue', 'Reserved')
  AND r.RentalId <> @ExcludeId
  AND r.RentDate <= @ReturnDate
  AND r.ReturnDate >= @PickupDate
ORDER BY r.RentDate ASC, r.RentalId ASC";

            var lines = new List<string>();
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddWithValue("@CarId", carId);
                cmd.Parameters.AddWithValue("@ExcludeId", excludeRentalId);
                cmd.Parameters.AddWithValue("@PickupDate", pickupDate.Date);
                cmd.Parameters.AddWithValue("@ReturnDate", returnDate.Date);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lines.Add("#" + Convert.ToInt32(reader["RentalId"]) + " " +
                                  reader["CustomerName"] + " [" + reader["Status"] + "] " +
                                  Convert.ToDateTime(reader["RentDate"]).ToString("yyyy-MM-dd") + " → " +
                                  Convert.ToDateTime(reader["ReturnDate"]).ToString("yyyy-MM-dd"));
                    }
                }
            }

            if (lines.Count == 0)
                return "This vehicle already has another client booked on overlapping dates.";

            return "Same vehicle is already scheduled for another client:\n• " + string.Join("\n• ", lines);
        }

        public static bool RescheduleRental(int rentalId, DateTime newPickup, DateTime newReturn, out string message)
        {
            message = "";
            DateTime pickup = newPickup.Date;
            DateTime due = newReturn.Date;
            int days = (due - pickup).Days;

            if (days < 1)
            {
                message = "Return date must be at least 1 day after the pick-up date.";
                return false;
            }

            try
            {
                using (SqlConnection con = OpenConnection())
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    int carId = 0;
                    string status = "";
                    string customerName = "";
                    string carName = "";
                    decimal dailyRate = 0;
                    decimal previousRescheduleFee = 0;
                    DateTime oldPickup = pickup;
                    DateTime oldReturn = due;

                    using (SqlCommand getCmd = new SqlCommand(@"
SELECT r.CarId, r.Status, r.CustomerName, r.RentDate, r.ReturnDate, ISNULL(r.RescheduleFee, 0.00) AS RescheduleFee,
       c.Brand + ' ' + c.Model AS CarName, c.DailyRate
FROM Rentals r
INNER JOIN Cars c ON r.CarId = c.CarId
WHERE r.RentalId = @RentalId", con, tx))
                    {
                        getCmd.Parameters.AddWithValue("@RentalId", rentalId);
                        using (SqlDataReader reader = getCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                message = "Rental #" + rentalId + " not found.";
                                return false;
                            }

                            carId = Convert.ToInt32(reader["CarId"]);
                            status = reader["Status"].ToString()!;
                            customerName = reader["CustomerName"].ToString()!;
                            carName = reader["CarName"].ToString()!;
                            dailyRate = Convert.ToDecimal(reader["DailyRate"]);
                            previousRescheduleFee = Convert.ToDecimal(reader["RescheduleFee"]);
                            oldPickup = Convert.ToDateTime(reader["RentDate"]);
                            oldReturn = Convert.ToDateTime(reader["ReturnDate"]);
                        }
                    }

                    if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(status, "Overdue", StringComparison.OrdinalIgnoreCase))
                    {
                        message = "Active or overdue rentals cannot be rescheduled because the vehicle has already been picked up.";
                        return false;
                    }

                    if (string.Equals(status, "Returned", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                    {
                        message = status + " rentals cannot be rescheduled.";
                        return false;
                    }

                    if (pickup < DateTime.Today && pickup != oldPickup.Date)
                    {
                        message = "New pick-up date cannot be in the past.";
                        return false;
                    }

                    LockCarSchedule(con, tx, carId);
                    if (HasDateConflict(con, tx, carId, pickup, due, rentalId))
                    {
                        message = "Cannot reschedule " + customerName + " on '" + carName +
                                  "' for " + pickup.ToString("yyyy-MM-dd") + " → " + due.ToString("yyyy-MM-dd") +
                                  ".\n\n" + DescribeDateConflict(con, tx, carId, pickup, due, rentalId);
                        return false;
                    }

                    decimal rescheduleFee = Math.Abs((pickup - oldPickup.Date).Days) > 1
                        ? RescheduleFeeAmount
                        : 0m;
                    decimal cumulativeRescheduleFee = previousRescheduleFee + rescheduleFee;
                    decimal totalCost = dailyRate * days + cumulativeRescheduleFee;
                    using (SqlCommand updateCmd = new SqlCommand(@"
UPDATE Rentals
SET RentDate = @Pickup, ReturnDate = @Return, TotalDays = @Days,
    TotalCost = @Cost, RescheduleFee = @RescheduleFee
WHERE RentalId = @RentalId", con, tx))
                    {
                        updateCmd.Parameters.AddWithValue("@Pickup", pickup);
                        updateCmd.Parameters.AddWithValue("@Return", due);
                        updateCmd.Parameters.AddWithValue("@Days", days);
                        updateCmd.Parameters.AddWithValue("@Cost", totalCost);
                        updateCmd.Parameters.AddWithValue("@RescheduleFee", cumulativeRescheduleFee);
                        updateCmd.Parameters.AddWithValue("@RentalId", rentalId);
                        updateCmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    message = "Rental #" + rentalId + " (" + customerName + ", " + carName + ") rescheduled from " +
                              oldPickup.ToString("yyyy-MM-dd") + " → " + oldReturn.ToString("yyyy-MM-dd") +
                              " to " + pickup.ToString("yyyy-MM-dd") + " → " + due.ToString("yyyy-MM-dd") +
                              " (" + days + " day/s, total ₱" + totalCost.ToString("F2") +
                              "; reschedule fee ₱" + rescheduleFee.ToString("F2") +
                              ", accumulated fees ₱" + cumulativeRescheduleFee.ToString("F2") + ").";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public static bool ChangeReservedRentalCar(int rentalId, int newCarId, out string message)
        {
            message = "";
            if (rentalId <= 0 || newCarId <= 0)
            {
                message = "Invalid rental or vehicle ID.";
                return false;
            }

            try
            {
                using (SqlConnection con = OpenConnection())
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    int oldCarId = 0;
                    int totalDays = 0;
                    string status = "";
                    string customerName = "";
                    string oldCarName = "";
                    DateTime pickupDate = DateTime.Today;
                    DateTime returnDate = DateTime.Today;
                    decimal rescheduleFee = 0m;
                    bool found = false;

                    using (SqlCommand rentalCmd = new SqlCommand(@"
SELECT r.CarId, r.Status, r.CustomerName, r.RentDate, r.ReturnDate,
       r.TotalDays, ISNULL(r.RescheduleFee, 0.00) AS RescheduleFee,
       c.Brand + ' ' + c.Model AS CarName
FROM Rentals r WITH (UPDLOCK, HOLDLOCK)
INNER JOIN Cars c ON r.CarId = c.CarId
WHERE r.RentalId = @RentalId", con, tx))
                    {
                        rentalCmd.Parameters.AddWithValue("@RentalId", rentalId);
                        using (SqlDataReader reader = rentalCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                found = true;
                                oldCarId = Convert.ToInt32(reader["CarId"]);
                                status = reader["Status"].ToString() ?? "";
                                customerName = reader["CustomerName"].ToString() ?? "";
                                oldCarName = reader["CarName"].ToString() ?? "";
                                pickupDate = Convert.ToDateTime(reader["RentDate"]).Date;
                                returnDate = Convert.ToDateTime(reader["ReturnDate"]).Date;
                                totalDays = Convert.ToInt32(reader["TotalDays"]);
                                rescheduleFee = Convert.ToDecimal(reader["RescheduleFee"]);
                            }
                        }
                    }

                    if (!found)
                    {
                        message = "Reservation #" + rentalId + " was not found.";
                        return false;
                    }
                    if (status != "Reserved" || pickupDate < DateTime.Today)
                    {
                        message = "Only Reserved rentals that have not reached their pick-up date can change vehicles.";
                        return false;
                    }
                    if (oldCarId == newCarId)
                    {
                        message = "Choose a different vehicle from the one already reserved.";
                        return false;
                    }

                    if (oldCarId < newCarId)
                    {
                        LockCarSchedule(con, tx, oldCarId);
                        LockCarSchedule(con, tx, newCarId);
                    }
                    else
                    {
                        LockCarSchedule(con, tx, newCarId);
                        LockCarSchedule(con, tx, oldCarId);
                    }

                    string newCarName = "";
                    string newCarStatus = "";
                    decimal newDailyRate = 0m;
                    using (SqlCommand carCmd = new SqlCommand(@"
SELECT Brand + ' ' + Model AS CarName, DailyRate, Status
FROM Cars
WHERE CarId = @CarId AND IsArchived = 0", con, tx))
                    {
                        carCmd.Parameters.AddWithValue("@CarId", newCarId);
                        using (SqlDataReader reader = carCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                newCarName = reader["CarName"].ToString() ?? "";
                                newCarStatus = reader["Status"].ToString() ?? "";
                                newDailyRate = Convert.ToDecimal(reader["DailyRate"]);
                            }
                        }
                    }

                    if (string.IsNullOrEmpty(newCarName))
                    {
                        message = "The selected vehicle is no longer available in inventory.";
                        return false;
                    }
                    if (string.Equals(newCarStatus, "Maintenance", StringComparison.OrdinalIgnoreCase))
                    {
                        message = "The selected vehicle is marked for maintenance and cannot be reserved.";
                        return false;
                    }
                    if (HasDateConflict(con, tx, newCarId, pickupDate, returnDate, rentalId))
                    {
                        message = "'" + newCarName + "' is already booked for " +
                                  pickupDate.ToString("yyyy-MM-dd") + " → " + returnDate.ToString("yyyy-MM-dd") +
                                  ". Choose a vehicle that is free for the full reservation period.";
                        return false;
                    }

                    decimal newTotalCost = newDailyRate * totalDays + rescheduleFee;
                    using (SqlCommand updateCmd = new SqlCommand(@"
UPDATE Rentals
SET CarId = @NewCarId, TotalCost = @TotalCost
WHERE RentalId = @RentalId AND Status = 'Reserved' AND RentDate >= @Today", con, tx))
                    {
                        updateCmd.Parameters.AddWithValue("@NewCarId", newCarId);
                        updateCmd.Parameters.AddWithValue("@TotalCost", newTotalCost);
                        updateCmd.Parameters.AddWithValue("@RentalId", rentalId);
                        updateCmd.Parameters.AddWithValue("@Today", DateTime.Today);
                        if (updateCmd.ExecuteNonQuery() != 1)
                        {
                            message = "The reservation changed while the vehicle was being updated. Refresh and try again.";
                            return false;
                        }
                    }

                    CreateNotification(
                        con,
                        tx,
                        rentalId,
                        "Reservation Vehicle Updated — #" + rentalId,
                        "The reserved vehicle for " + customerName + " was changed from " + oldCarName +
                        " to " + newCarName + ". Pick-up: " + pickupDate.ToString("yyyy-MM-dd") +
                        ". Updated rental total: ₱" + newTotalCost.ToString("F2") + ".",
                        "ReservationUpdated");

                    tx.Commit();
                    message = "Reservation #" + rentalId + " vehicle changed from " + oldCarName + " to " +
                              newCarName + ". Updated rental total: ₱" + newTotalCost.ToString("F2") + ".";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "Could not change the reserved vehicle: " + ex.Message;
                return false;
            }
        }

        public static bool CancelReservedRental(int rentalId, out string message)
        {
            message = "";
            if (rentalId <= 0)
            {
                message = "Invalid rental ID.";
                return false;
            }

            try
            {
                using (SqlConnection con = OpenConnection())
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    string status = "";
                    string customerName = "";
                    string carName = "";
                    DateTime pickupDate = DateTime.Today;
                    bool found = false;

                    using (SqlCommand rentalCmd = new SqlCommand(@"
SELECT r.Status, r.CustomerName, r.RentDate, c.Brand + ' ' + c.Model AS CarName
FROM Rentals r WITH (UPDLOCK, HOLDLOCK)
INNER JOIN Cars c ON r.CarId = c.CarId
WHERE r.RentalId = @RentalId", con, tx))
                    {
                        rentalCmd.Parameters.AddWithValue("@RentalId", rentalId);
                        using (SqlDataReader reader = rentalCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                found = true;
                                status = reader["Status"].ToString() ?? "";
                                customerName = reader["CustomerName"].ToString() ?? "";
                                carName = reader["CarName"].ToString() ?? "";
                                pickupDate = Convert.ToDateTime(reader["RentDate"]).Date;
                            }
                        }
                    }

                    if (!found)
                    {
                        message = "Reservation #" + rentalId + " was not found.";
                        return false;
                    }
                    if (status != "Reserved" || pickupDate < DateTime.Today)
                    {
                        message = "Only Reserved rentals that have not reached their pick-up date can be cancelled.";
                        return false;
                    }

                    using (SqlCommand cancelCmd = new SqlCommand(@"
UPDATE Rentals
SET Status = 'Cancelled'
WHERE RentalId = @RentalId AND Status = 'Reserved' AND RentDate >= @Today", con, tx))
                    {
                        cancelCmd.Parameters.AddWithValue("@RentalId", rentalId);
                        cancelCmd.Parameters.AddWithValue("@Today", DateTime.Today);
                        if (cancelCmd.ExecuteNonQuery() != 1)
                        {
                            message = "The reservation changed while cancellation was being processed. Refresh and try again.";
                            return false;
                        }
                    }

                    CreateNotification(
                        con,
                        tx,
                        rentalId,
                        "Reservation Cancelled — #" + rentalId,
                        "Reservation #" + rentalId + " for " + customerName + " (" + carName +
                        ") was cancelled before pick-up on " + pickupDate.ToString("yyyy-MM-dd") + ".",
                        "ReservationCancelled");

                    tx.Commit();
                    message = "Reservation #" + rentalId + " for " + customerName + " (" + carName +
                              ") was cancelled. Its value has been removed from total revenue.";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "Could not cancel the reservation: " + ex.Message;
                return false;
            }
        }

        // Checks availability of a car for a given date range before adding it to a multi-car list
        public static bool IsCarFreeForDates(int carId, DateTime pickupDate, DateTime returnDate, out string message)
        {
            message = "";
            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    if (HasDateConflict(con, null, carId, pickupDate.Date, returnDate.Date))
                    {
                        message = "This vehicle is already booked or rented during " +
                                  pickupDate.ToString("MMM dd, yyyy") + " to " + returnDate.ToString("MMM dd, yyyy") +
                                  ". Please choose different dates or another vehicle.";
                        return false;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "Could not verify availability: " + ex.Message;
                return false;
            }
        }

        private const string CarColumns = "CarId, Brand, Model, Category, PlateNumber, Seaters, DailyRate, Status, ExteriorPhoto, InteriorPhoto";

        private static Car MapCar(SqlDataReader reader)
        {
            return new Car
            {
                Id = Convert.ToInt32(reader["CarId"]),
                Brand = reader["Brand"].ToString()!,
                Model = reader["Model"].ToString()!,
                Category = reader["Category"].ToString()!,
                PlateNumber = reader["PlateNumber"].ToString()!,
                Seaters = Convert.ToInt32(reader["Seaters"]),
                DailyRate = Convert.ToDecimal(reader["DailyRate"]),
                Status = reader["Status"].ToString()!,
                ExteriorPhoto = ReadOptionalString(reader, "ExteriorPhoto"),
                InteriorPhoto = ReadOptionalString(reader, "InteriorPhoto")
            };
        }

        private static string ReadOptionalString(SqlDataReader reader, string column)
        {
            try
            {
                int ordinal = reader.GetOrdinal(column);
                return reader.IsDBNull(ordinal) ? "" : reader.GetString(ordinal);
            }
            catch (IndexOutOfRangeException)
            {
                return "";
            }
        }

        private static List<Car> ReadCars(string query)
        {
            var list = new List<Car>();
            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapCar(reader));
                        }
                    }
                }
            }
            catch
            {
            }
            return list;
        }

        // Resolves Assets\Ids relative to the project or application folder using Path (no hardcoded machine paths)
        public static string GetIdsRootFolder()
        {
            string current = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i < 6; i++)
            {
                string assetsDir = Path.Combine(current, "Assets");
                if (Directory.Exists(assetsDir))
                {
                    string idsDir = Path.Combine(assetsDir, "Ids");
                    Directory.CreateDirectory(idsDir);
                    return idsDir;
                }

                DirectoryInfo? parent = Directory.GetParent(current);
                if (parent == null) break;
                current = parent.FullName;
            }

            string fallback = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Ids");
            Directory.CreateDirectory(fallback);
            return fallback;
        }

        // Resolves a stored relative Assets\Ids\... path back to an absolute path on the current machine
        public static string ResolveAssetPath(string storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath)) return "";
            if (Path.IsPathRooted(storedPath)) return storedPath;

            string idsRoot = GetIdsRootFolder(); // ...\Assets\Ids
            string? assetsDir = Directory.GetParent(idsRoot)?.FullName;
            string? rootDir = assetsDir != null ? Directory.GetParent(assetsDir)?.FullName : null;
            if (!string.IsNullOrWhiteSpace(rootDir))
            {
                return Path.Combine(rootDir, storedPath);
            }
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, storedPath);
        }

        private static string SanitizeFolderOrFilePart(string text)
        {
            string clean = text.Trim();
            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                clean = clean.Replace(invalid, '_');
            }
            clean = clean.TrimEnd('.', ' ');
            return string.IsNullOrWhiteSpace(clean) ? "Customer" : clean;
        }

        // Reuses existing customer folder inside Assets\Ids if the customer already exists; otherwise creates a new one
        public static string GetOrCreateCustomerIdFolder(string customerName, out bool isExistingFolder)
        {
            string idsRoot = GetIdsRootFolder();
            string safeCustomerName = SanitizeFolderOrFilePart(customerName);

            foreach (string existingDir in Directory.GetDirectories(idsRoot))
            {
                string folderName = Path.GetFileName(existingDir);
                if (string.Equals(folderName, safeCustomerName, StringComparison.OrdinalIgnoreCase))
                {
                    isExistingFolder = true;
                    return existingDir;
                }
            }

            string newCustomerDir = Path.Combine(idsRoot, safeCustomerName);
            Directory.CreateDirectory(newCustomerDir);
            isExistingFolder = false;
            return newCustomerDir;
        }

        // Saves the required Driver's License and Valid ID photos into Assets\Ids\<CustomerName>\
        public static bool SaveCustomerIdPhotos(
            string customerName,
            string driverLicenseSourcePath,
            string validIdSourcePath,
            string idType,
            out string savedLicenseRelativePath,
            out string savedValidIdRelativePath,
            out bool reusedExistingFolder,
            out string error)
        {
            savedLicenseRelativePath = "";
            savedValidIdRelativePath = "";
            reusedExistingFolder = false;
            error = "";

            if (string.IsNullOrWhiteSpace(driverLicenseSourcePath) || !File.Exists(driverLicenseSourcePath))
            {
                error = "Driver's License photo file is missing or not found.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(validIdSourcePath) || !File.Exists(validIdSourcePath))
            {
                error = "Valid ID photo file is missing or not found.";
                return false;
            }

            try
            {
                string customerFolder = GetOrCreateCustomerIdFolder(customerName, out reusedExistingFolder);
                string folderName = Path.GetFileName(customerFolder);
                string folderPrefix = Path.GetFullPath(customerFolder) + Path.DirectorySeparatorChar;
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                if (Path.GetFullPath(driverLicenseSourcePath).StartsWith(folderPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    savedLicenseRelativePath = Path.Combine("Assets", "Ids", folderName, Path.GetFileName(driverLicenseSourcePath));
                }
                else
                {
                    string licenseExt = Path.GetExtension(driverLicenseSourcePath);
                    if (string.IsNullOrWhiteSpace(licenseExt)) licenseExt = ".jpg";
                    string licenseFileName = "DriversLicense_" + timestamp + licenseExt;
                    string licenseDest = Path.Combine(customerFolder, licenseFileName);
                    File.Copy(driverLicenseSourcePath, licenseDest, true);
                    savedLicenseRelativePath = Path.Combine("Assets", "Ids", folderName, licenseFileName);
                }

                if (Path.GetFullPath(validIdSourcePath).StartsWith(folderPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    savedValidIdRelativePath = Path.Combine("Assets", "Ids", folderName, Path.GetFileName(validIdSourcePath));
                }
                else
                {
                    string validIdExt = Path.GetExtension(validIdSourcePath);
                    if (string.IsNullOrWhiteSpace(validIdExt)) validIdExt = ".jpg";
                    string safeIdType = SanitizeFolderOrFilePart(string.IsNullOrWhiteSpace(idType) ? "ValidID" : idType).Replace(" ", "");
                    string validIdFileName = "ValidID_" + safeIdType + "_" + timestamp + validIdExt;
                    string validIdDest = Path.Combine(customerFolder, validIdFileName);
                    File.Copy(validIdSourcePath, validIdDest, true);
                    savedValidIdRelativePath = Path.Combine("Assets", "Ids", folderName, validIdFileName);
                }

                return true;
            }
            catch (Exception ex)
            {
                error = "Could not save ID photos: " + ex.Message;
                return false;
            }
        }

        public static List<CustomerProfile> GetCustomerHistory()
        {
            var list = new List<CustomerProfile>();
            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    string sql = @"
WITH Ranked AS (
    SELECT
        CustomerName,
        CustomerPhone,
        ISNULL(CustomerEmail, '') AS CustomerEmail,
        ISNULL(IdType, '') AS IdType,
        ISNULL(CustomerAddress, '') AS CustomerAddress,
        ISNULL(DriverLicensePath, '') AS DriverLicensePath,
        ISNULL(ValidIdPath, '') AS ValidIdPath,
        RentDate,
        RentalId,
        ROW_NUMBER() OVER (PARTITION BY LOWER(LTRIM(RTRIM(CustomerName))) ORDER BY RentalId DESC) AS rn,
        COUNT(*) OVER (PARTITION BY LOWER(LTRIM(RTRIM(CustomerName)))) AS TotalBookings
    FROM Rentals
    WHERE LTRIM(RTRIM(CustomerName)) <> ''
      AND Status <> 'Cancelled'
)
SELECT CustomerName, CustomerPhone, CustomerEmail, IdType, CustomerAddress,
       DriverLicensePath, ValidIdPath, RentDate AS LastBookingDate, TotalBookings
FROM Ranked
WHERE rn = 1
ORDER BY RentalId DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new CustomerProfile
                            {
                                CustomerName = reader["CustomerName"].ToString()!,
                                CustomerPhone = reader["CustomerPhone"].ToString()!,
                                CustomerEmail = reader["CustomerEmail"].ToString()!,
                                IdType = reader["IdType"].ToString()!,
                                CustomerAddress = reader["CustomerAddress"].ToString()!,
                                DriverLicensePath = reader["DriverLicensePath"].ToString()!,
                                ValidIdPath = reader["ValidIdPath"].ToString()!,
                                LastBookingDate = Convert.ToDateTime(reader["LastBookingDate"]),
                                TotalBookings = Convert.ToInt32(reader["TotalBookings"])
                            });
                        }
                    }
                }
            }
            catch
            {
            }
            return list;
        }

        public static int ComputeOverdueHours(DateTime returnDate, DateTime currentTime)
        {
            if (currentTime <= returnDate) return 0;
            return (int)Math.Ceiling((currentTime - returnDate).TotalHours);
        }

        // Automatically marks unreturned rentals past their ReturnDate as 'Overdue' and updates hourly penalties
        public static void SyncOverdueRentals()
        {
            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    var overdueList = new List<(int RentalId, DateTime ReturnDate, decimal Rate)>();
                    string selectSql = @"
SELECT RentalId, ReturnDate, ISNULL(PenaltyPerHour, 100.00) AS PenaltyPerHour
FROM Rentals
WHERE Status IN ('Active', 'Overdue')
  AND ReturnDate < @Now";

                    DateTime now = DateTime.Now;
                    using (SqlCommand cmd = new SqlCommand(selectSql, con))
                    {
                        cmd.Parameters.AddWithValue("@Now", now);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                overdueList.Add((
                                    Convert.ToInt32(reader["RentalId"]),
                                    Convert.ToDateTime(reader["ReturnDate"]),
                                    Convert.ToDecimal(reader["PenaltyPerHour"])
                                ));
                            }
                        }
                    }

                    foreach (var item in overdueList)
                    {
                        int hours = ComputeOverdueHours(item.ReturnDate, now);
                        decimal penalty = hours * item.Rate;
                        using (SqlCommand upd = new SqlCommand(@"
UPDATE Rentals
SET Status = 'Overdue',
    OverdueHours = @Hours,
    PenaltyAmount = @Penalty
WHERE RentalId = @Id", con))
                        {
                            upd.Parameters.AddWithValue("@Hours", hours);
                            upd.Parameters.AddWithValue("@Penalty", penalty);
                            upd.Parameters.AddWithValue("@Id", item.RentalId);
                            upd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch
            {
            }
        }

        // Allows staff to set or increase the hourly penalty rate for an unreturned (Active / Overdue) rental
        public static bool UpdateRentalPenaltyRate(int rentalId, decimal hourlyRate, out string message)
        {
            if (hourlyRate < 0)
            {
                message = "Penalty rate per hour cannot be negative.";
                return false;
            }

            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    string status = "";
                    DateTime returnDate = DateTime.Now;

                    using (SqlCommand getCmd = new SqlCommand(
                        "SELECT Status, ReturnDate FROM Rentals WHERE RentalId = @Id", con))
                    {
                        getCmd.Parameters.AddWithValue("@Id", rentalId);
                        using (SqlDataReader reader = getCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                message = "Rental #" + rentalId + " not found.";
                                return false;
                            }
                            status = reader["Status"].ToString()!;
                            returnDate = Convert.ToDateTime(reader["ReturnDate"]);
                        }
                    }

                    if (status != "Active" && status != "Overdue")
                    {
                        message = "Penalty rate can only be updated on unreturned (Active or Overdue) rentals. Rental #" + rentalId + " is " + status + ".";
                        return false;
                    }

                    DateTime now = DateTime.Now;
                    int hours = ComputeOverdueHours(returnDate, now);
                    string newStatus = hours > 0 ? "Overdue" : "Active";
                    decimal penaltyAmount = hours * hourlyRate;

                    using (SqlCommand updCmd = new SqlCommand(@"
UPDATE Rentals
SET Status = @Status,
    PenaltyPerHour = @Rate,
    OverdueHours = @Hours,
    PenaltyAmount = @Penalty
WHERE RentalId = @Id", con))
                    {
                        updCmd.Parameters.AddWithValue("@Status", newStatus);
                        updCmd.Parameters.AddWithValue("@Rate", hourlyRate);
                        updCmd.Parameters.AddWithValue("@Hours", hours);
                        updCmd.Parameters.AddWithValue("@Penalty", penaltyAmount);
                        updCmd.Parameters.AddWithValue("@Id", rentalId);
                        updCmd.ExecuteNonQuery();
                    }

                    if (hours > 0)
                    {
                        message = "Rental #" + rentalId + " marked OVERDUE (" + hours + " hr/s @ ₱" + hourlyRate.ToString("N2") +
                                  "/hr = ₱" + penaltyAmount.ToString("N2") + " penalty).";
                    }
                    else
                    {
                        message = "Rental #" + rentalId + " hourly penalty rate updated to ₱" + hourlyRate.ToString("N2") +
                                  "/hr (not overdue yet).";
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public static List<Rental> GetRentals()
        {
            SyncOverdueRentals();
            var list = new List<Rental>();
            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    string query = @"
SELECT r.RentalId, r.CustomerName, r.CustomerPhone,
       ISNULL(r.CustomerEmail, '') AS CustomerEmail,
       ISNULL(r.IdType, '') AS IdType,
       ISNULL(r.CustomerAddress, '') AS CustomerAddress,
       r.CarId,
       c.Brand + ' ' + c.Model AS CarName,
       r.RentDate, r.ReturnDate, r.TotalDays, r.TotalCost,
       ISNULL(r.RescheduleFee, 0.00) AS RescheduleFee,
       ISNULL(r.PickupLocation, '') AS PickupLocation,
       ISNULL(r.PaymentMethod, '') AS PaymentMethod,
       ISNULL(r.SpecialRequest, '') AS SpecialRequest,
       ISNULL(r.DriverLicensePath, '') AS DriverLicensePath,
       ISNULL(r.ValidIdPath, '') AS ValidIdPath,
       ISNULL(r.PenaltyPerHour, 100.00) AS PenaltyPerHour,
       ISNULL(r.OverdueHours, 0) AS OverdueHours,
       ISNULL(r.PenaltyAmount, 0.00) AS PenaltyAmount,
       r.Status
FROM Rentals r
INNER JOIN Cars c ON r.CarId = c.CarId
ORDER BY r.RentalId DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Rental rental = new Rental();
                            rental.RentalId = Convert.ToInt32(reader["RentalId"]);
                            rental.CustomerName = reader["CustomerName"].ToString()!;
                            rental.CustomerPhone = reader["CustomerPhone"].ToString()!;
                            rental.CustomerEmail = reader["CustomerEmail"].ToString()!;
                            rental.IdType = reader["IdType"].ToString()!;
                            rental.CustomerAddress = reader["CustomerAddress"].ToString()!;
                            rental.CarId = Convert.ToInt32(reader["CarId"]);
                            rental.CarName = reader["CarName"].ToString()!;
                            rental.RentDate = Convert.ToDateTime(reader["RentDate"]);
                            rental.ReturnDate = Convert.ToDateTime(reader["ReturnDate"]);
                            rental.TotalDays = Convert.ToInt32(reader["TotalDays"]);
                            rental.TotalCost = Convert.ToDecimal(reader["TotalCost"]);
                            rental.RescheduleFee = Convert.ToDecimal(reader["RescheduleFee"]);
                            rental.PickupLocation = reader["PickupLocation"].ToString()!;
                            rental.PaymentMethod = reader["PaymentMethod"].ToString()!;
                            rental.SpecialRequest = reader["SpecialRequest"].ToString()!;
                            rental.DriverLicensePath = reader["DriverLicensePath"].ToString()!;
                            rental.ValidIdPath = reader["ValidIdPath"].ToString()!;
                            rental.PenaltyPerHour = Convert.ToDecimal(reader["PenaltyPerHour"]);
                            rental.OverdueHours = Convert.ToInt32(reader["OverdueHours"]);
                            rental.PenaltyAmount = Convert.ToDecimal(reader["PenaltyAmount"]);
                            rental.Status = reader["Status"].ToString()!;
                            list.Add(rental);
                        }
                    }
                }
            }
            catch
            {
            }
            return list;
        }

        public static DashboardStats GetDashboardStats()
        {
            var stats = new DashboardStats();
            try
            {
                using (SqlConnection con = OpenConnection())
                {

                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Cars WHERE IsArchived = 0", con))
                    {
                        stats.TotalCars = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Cars WHERE IsArchived = 0 AND Status = 'Available'", con))
                    {
                        stats.AvailableCars = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Cars WHERE IsArchived = 0 AND Status = 'Rented'", con))
                    {
                        stats.RentedCars = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(SUM(TotalCost + ISNULL(PenaltyAmount, 0)), 0) FROM Rentals WHERE Status <> 'Cancelled'", con))
                    {
                        stats.TotalRevenue = Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
            }
            catch
            {
            }
            return stats;
        }

        private static bool ValidateCarFields(string brand, string model, string category, string plate, int seaters, decimal rate, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(model))
            {
                error = "Brand and Model are required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(category))
            {
                error = "Category is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(plate))
            {
                error = "Plate number is required.";
                return false;
            }
            if (seaters < 1 || seaters > 50)
            {
                error = "Seaters must be between 1 and 50.";
                return false;
            }
            if (rate <= 0)
            {
                error = "Daily rate must be greater than 0.";
                return false;
            }
            return true;
        }

        public static bool AddCar(string brand, string model, string category, string plate, decimal rate, out string error)
        {
            return AddCar(brand, model, category, plate, 5, rate, out error);
        }

        public static bool AddCar(string brand, string model, string category, string plate, int seaters, decimal rate, out string error, string exteriorPhoto = "", string interiorPhoto = "")
        {
            if (!ValidateCarFields(brand, model, category, plate, seaters, rate, out error))
            {
                return false;
            }

            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    string query = "INSERT INTO Cars (Brand, Model, Category, PlateNumber, Seaters, DailyRate, Status, ExteriorPhoto, InteriorPhoto) VALUES (@Brand, @Model, @Category, @Plate, @Seaters, @Rate, 'Available', @ExteriorPhoto, @InteriorPhoto)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Brand", brand.Trim());
                        cmd.Parameters.AddWithValue("@Model", model.Trim());
                        cmd.Parameters.AddWithValue("@Category", category.Trim());
                        cmd.Parameters.AddWithValue("@Plate", plate.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Seaters", seaters);
                        cmd.Parameters.AddWithValue("@Rate", rate);
                        cmd.Parameters.AddWithValue("@ExteriorPhoto", string.IsNullOrWhiteSpace(exteriorPhoto) ? DBNull.Value : Path.GetFileName(exteriorPhoto.Trim()));
                        cmd.Parameters.AddWithValue("@InteriorPhoto", string.IsNullOrWhiteSpace(interiorPhoto) ? DBNull.Value : Path.GetFileName(interiorPhoto.Trim()));
                        cmd.ExecuteNonQuery();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        // Updates an existing vehicle's inventory information in Cars table
        public static bool UpdateCar(int carId, string brand, string model, string category, string plate, int seaters, decimal rate, string status, out string error, string exteriorPhoto = "", string interiorPhoto = "")
        {
            if (carId <= 0)
            {
                error = "Invalid vehicle ID.";
                return false;
            }
            if (!ValidateCarFields(brand, model, category, plate, seaters, rate, out error))
            {
                return false;
            }

            string cleanStatus = string.IsNullOrWhiteSpace(status) ? "Available" : status.Trim();

            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    string query = @"
UPDATE Cars
SET Brand = @Brand,
    Model = @Model,
    Category = @Category,
    PlateNumber = @Plate,
    Seaters = @Seaters,
    DailyRate = @Rate,
    Status = @Status,
    ExteriorPhoto = @ExteriorPhoto,
    InteriorPhoto = @InteriorPhoto
WHERE CarId = @CarId AND IsArchived = 0";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CarId", carId);
                        cmd.Parameters.AddWithValue("@Brand", brand.Trim());
                        cmd.Parameters.AddWithValue("@Model", model.Trim());
                        cmd.Parameters.AddWithValue("@Category", category.Trim());
                        cmd.Parameters.AddWithValue("@Plate", plate.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Seaters", seaters);
                        cmd.Parameters.AddWithValue("@Rate", rate);
                        cmd.Parameters.AddWithValue("@Status", cleanStatus);
                        cmd.Parameters.AddWithValue("@ExteriorPhoto", string.IsNullOrWhiteSpace(exteriorPhoto) ? DBNull.Value : Path.GetFileName(exteriorPhoto.Trim()));
                        cmd.Parameters.AddWithValue("@InteriorPhoto", string.IsNullOrWhiteSpace(interiorPhoto) ? DBNull.Value : Path.GetFileName(interiorPhoto.Trim()));
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                        {
                            error = "Vehicle #" + carId + " was not found.";
                            return false;
                        }
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static bool RemoveCarFromInventory(int carId, out string error)
        {
            error = "";
            if (carId <= 0)
            {
                error = "Invalid vehicle ID.";
                return false;
            }

            try
            {
                using (SqlConnection con = OpenConnection())
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    string status = "";
                    bool found = false;
                    bool isArchived = false;
                    using (SqlCommand carCmd = new SqlCommand(
                        "SELECT Status, IsArchived FROM Cars WITH (UPDLOCK, HOLDLOCK) WHERE CarId = @CarId", con, tx))
                    {
                        carCmd.Parameters.AddWithValue("@CarId", carId);
                        using (SqlDataReader reader = carCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                found = true;
                                status = reader["Status"].ToString() ?? "";
                                isArchived = Convert.ToBoolean(reader["IsArchived"]);
                            }
                        }
                    }

                    if (!found)
                    {
                        tx.Rollback();
                        error = "The selected vehicle was not found.";
                        return false;
                    }
                    if (isArchived)
                    {
                        tx.Rollback();
                        error = "This vehicle has already been removed from the active inventory.";
                        return false;
                    }

                    string customerName = "";
                    string rentalStatus = "";
                    using (SqlCommand rentalCmd = new SqlCommand(@"
SELECT TOP 1 CustomerName, Status
FROM Rentals
WHERE CarId = @CarId AND Status IN ('Active', 'Overdue', 'Reserved')
ORDER BY CASE Status WHEN 'Active' THEN 1 WHEN 'Overdue' THEN 2 ELSE 3 END, RentDate", con, tx))
                    {
                        rentalCmd.Parameters.AddWithValue("@CarId", carId);
                        using (SqlDataReader reader = rentalCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                customerName = reader["CustomerName"].ToString() ?? "a client";
                                rentalStatus = reader["Status"].ToString() ?? "booked";
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(rentalStatus))
                    {
                        tx.Rollback();
                        error = "Cannot remove this vehicle because it has a " + rentalStatus +
                                " rental for " + customerName +
                                ". Return the vehicle or resolve the reservation first.";
                        return false;
                    }
                    if (string.Equals(status, "Rented", StringComparison.OrdinalIgnoreCase))
                    {
                        tx.Rollback();
                        error = "Cannot remove this vehicle while its status is Rented. Complete the return first.";
                        return false;
                    }

                    using (SqlCommand archiveCmd = new SqlCommand(
                        "UPDATE Cars SET IsArchived = 1 WHERE CarId = @CarId AND IsArchived = 0", con, tx))
                    {
                        archiveCmd.Parameters.AddWithValue("@CarId", carId);
                        if (archiveCmd.ExecuteNonQuery() != 1)
                        {
                            tx.Rollback();
                            error = "The vehicle could not be removed because its inventory record changed. Refresh and try again.";
                            return false;
                        }
                    }

                    tx.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = "Could not remove the vehicle from inventory: " + ex.Message;
                return false;
            }
        }

        public static bool BookCar(string customerName, string customerPhone, int carId, int days, out Rental? rental, out string error)
        {
            DateTime pickupDate = DateTime.Today;
            return BookCar(customerName, customerPhone, carId, pickupDate, pickupDate.AddDays(days), out rental, out error);
        }

        public static bool BookCar(string customerName, string customerPhone, int carId, DateTime pickupDate, DateTime returnDate, out Rental? rental, out string error)
        {
            return BookCar(customerName, customerPhone, "", "", "", carId, pickupDate, returnDate, "Main Office (Showroom)", "Cash", "", out rental, out error);
        }

        public static bool BookCar(
            string customerName,
            string customerPhone,
            string customerEmail,
            string idType,
            string customerAddress,
            int carId,
            DateTime pickupDate,
            DateTime returnDate,
            string pickupLocation,
            string paymentMethod,
            string specialRequest,
            out Rental? rental,
            out string error)
        {
            var items = new List<BookingCartItem>
            {
                new BookingCartItem
                {
                    CarId = carId,
                    PickupDate = pickupDate.Date,
                    ReturnDate = returnDate.Date
                }
            };

            bool ok = BookMultipleCars(
                customerName, customerPhone, customerEmail, idType, customerAddress,
                items, pickupLocation, paymentMethod, specialRequest,
                out List<Rental> rentals, out error);

            rental = ok && rentals.Count > 0 ? rentals[0] : null;
            return ok;
        }

        // Books one or multiple vehicles for a customer, each with its own pick-up and return deadline
        public static bool BookMultipleCars(
            string customerName,
            string customerPhone,
            string customerEmail,
            string idType,
            string customerAddress,
            List<BookingCartItem> items,
            string pickupLocation,
            string paymentMethod,
            string specialRequest,
            out List<Rental> rentals,
            out string error,
            string driverLicensePath = "",
            string validIdPath = "",
            decimal penaltyPerHour = 100.00m)
        {
            rentals = new List<Rental>();
            error = "";

            if (string.IsNullOrWhiteSpace(customerName))
            {
                error = "Customer name is required.";
                return false;
            }
            if (items == null || items.Count == 0)
            {
                error = "Please select at least one vehicle with pick-up and return dates.";
                return false;
            }

            try
            {
                using (SqlConnection con = OpenConnection())
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    var carIdsToLock = new List<int>();
                    foreach (BookingCartItem item in items)
                        carIdsToLock.Add(item.CarId);
                    carIdsToLock.Sort();
                    foreach (int carId in carIdsToLock)
                        LockCarSchedule(con, tx, carId);

                    foreach (BookingCartItem item in items)
                    {
                        DateTime rentDate = item.PickupDate.Date;
                        DateTime dueDate = item.ReturnDate.Date;
                        int days = (dueDate - rentDate).Days;

                        if (rentDate < DateTime.Today)
                        {
                            tx.Rollback();
                            error = "Pick-up date cannot be in the past.";
                            return false;
                        }
                        if (days < 1)
                        {
                            tx.Rollback();
                            error = "Return date must be at least 1 day after the pick-up date.";
                            return false;
                        }

                        decimal dailyRate = 0;
                        string carName = "";
                        string carCurrentStatus = "Available";

                        using (SqlCommand selectCmd = new SqlCommand(
                            "SELECT Brand + ' ' + Model AS CarName, DailyRate, Status FROM Cars WHERE CarId = @CarId AND IsArchived = 0", con, tx))
                        {
                            selectCmd.Parameters.AddWithValue("@CarId", item.CarId);
                            using (SqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    tx.Rollback();
                                    error = "Selected car (ID " + item.CarId + ") does not exist.";
                                    return false;
                                }
                                carName = reader["CarName"].ToString()!;
                                dailyRate = Convert.ToDecimal(reader["DailyRate"]);
                                carCurrentStatus = reader["Status"].ToString()!;
                            }
                        }

                        // Check for date conflicts against existing bookings and earlier items in this batch
                        if (HasDateConflict(con, tx, item.CarId, rentDate, dueDate))
                        {
                            tx.Rollback();
                            error = "'" + carName + "' is already booked or rented for " +
                                    rentDate.ToString("MMM dd, yyyy") + " → " + dueDate.ToString("MMM dd, yyyy") +
                                    ".\n\nPlease choose different dates or remove the conflicting schedule.";
                            return false;
                        }

                        decimal totalCost = dailyRate * days;
                        string reservationStatus = (rentDate == DateTime.Today) ? "Active" : "Reserved";

                        string insertSql = @"
INSERT INTO Rentals (CustomerName, CustomerPhone, CustomerEmail, IdType, CustomerAddress, CarId, RentDate, ReturnDate, TotalDays, TotalCost, PickupLocation, PaymentMethod, SpecialRequest, DriverLicensePath, ValidIdPath, PenaltyPerHour, Status)
VALUES (@Name, @Phone, @Email, @IdType, @Address, @CarId, @RentDate, @ReturnDate, @Days, @Cost, @PickupLocation, @PaymentMethod, @SpecialRequest, @DriverLicensePath, @ValidIdPath, @PenaltyPerHour, @Status);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int newRentalId;
                        using (SqlCommand insertCmd = new SqlCommand(insertSql, con, tx))
                        {
                            insertCmd.Parameters.AddWithValue("@Name", customerName.Trim());
                            insertCmd.Parameters.AddWithValue("@Phone", customerPhone.Trim());
                            insertCmd.Parameters.AddWithValue("@Email", customerEmail.Trim());
                            insertCmd.Parameters.AddWithValue("@IdType", idType.Trim());
                            insertCmd.Parameters.AddWithValue("@Address", customerAddress.Trim());
                            insertCmd.Parameters.AddWithValue("@CarId", item.CarId);
                            insertCmd.Parameters.AddWithValue("@RentDate", rentDate);
                            insertCmd.Parameters.AddWithValue("@ReturnDate", dueDate);
                            insertCmd.Parameters.AddWithValue("@Days", days);
                            insertCmd.Parameters.AddWithValue("@Cost", totalCost);
                            insertCmd.Parameters.AddWithValue("@PickupLocation", pickupLocation.Trim());
                            insertCmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod.Trim());
                            insertCmd.Parameters.AddWithValue("@SpecialRequest", specialRequest.Trim());
                            insertCmd.Parameters.AddWithValue("@DriverLicensePath", driverLicensePath.Trim());
                            insertCmd.Parameters.AddWithValue("@ValidIdPath", validIdPath.Trim());
                            insertCmd.Parameters.AddWithValue("@PenaltyPerHour", penaltyPerHour);
                            insertCmd.Parameters.AddWithValue("@Status", reservationStatus);
                            newRentalId = Convert.ToInt32(insertCmd.ExecuteScalar());
                        }

                        // Mark car as 'Rented' only if this rental starts today
                        if (reservationStatus == "Active")
                        {
                            using (SqlCommand updateCmd = new SqlCommand("UPDATE Cars SET Status = 'Rented' WHERE CarId = @CarId", con, tx))
                            {
                                updateCmd.Parameters.AddWithValue("@CarId", item.CarId);
                                updateCmd.ExecuteNonQuery();
                            }
                        }

                        Rental rental = new Rental();
                        rental.RentalId = newRentalId;
                        rental.CustomerName = customerName.Trim();
                        rental.CustomerPhone = customerPhone.Trim();
                        rental.CustomerEmail = customerEmail.Trim();
                        rental.IdType = idType.Trim();
                        rental.CustomerAddress = customerAddress.Trim();
                        rental.CarId = item.CarId;
                        rental.CarName = carName;
                        rental.RentDate = rentDate;
                        rental.ReturnDate = dueDate;
                        rental.TotalDays = days;
                        rental.TotalCost = totalCost;
                        rental.PickupLocation = pickupLocation.Trim();
                        rental.PaymentMethod = paymentMethod.Trim();
                        rental.SpecialRequest = specialRequest.Trim();
                        rental.DriverLicensePath = driverLicensePath.Trim();
                        rental.ValidIdPath = validIdPath.Trim();
                        rental.PenaltyPerHour = penaltyPerHour;
                        rental.Status = reservationStatus;
                        rental.IsCarCurrentlyRented = (carCurrentStatus == "Rented");
                        rentals.Add(rental);

                        string notifTitle;
                        string notifMsg;
                        if (reservationStatus == "Active")
                        {
                            notifTitle = "Ready for Pickup — #" + newRentalId;
                            notifMsg = carName + " is READY FOR PICKUP today by " + customerName.Trim() + " (" + customerPhone.Trim() + ") at " + pickupLocation.Trim() + ".";
                        }
                        else if (rental.IsCarCurrentlyRented)
                        {
                            notifTitle = "Advance Reservation (Pending Return) — #" + newRentalId;
                            notifMsg = carName + " is reserved for " + customerName.Trim() + " (" + customerPhone.Trim() + ") on " + rentDate.ToString("MMM dd, yyyy") + " at " + pickupLocation.Trim() + ". Vehicle is currently rented — a Ready for Pickup alert will be sent once returned.";
                        }
                        else
                        {
                            notifTitle = "Reservation Confirmed (" + rentDate.ToString("MMM dd") + ") — #" + newRentalId;
                            notifMsg = carName + " is reserved for " + customerName.Trim() + " (" + customerPhone.Trim() + ") — scheduled pickup on " + rentDate.ToString("MMM dd, yyyy") + " at " + pickupLocation.Trim() + ".";
                        }

                        CreateNotification(con, tx, newRentalId, notifTitle, notifMsg, "BookingReady");
                    }

                    tx.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                rentals.Clear();
                error = ex.Message;
                return false;
            }
        }

        public static bool ReturnCar(int rentalId, out string message)
        {
            return ReturnCar(rentalId, out message, out _);
        }

        public static bool ReturnCar(int rentalId, out string message, out string pickupNotificationMessage, decimal? overrideHourlyPenalty = null)
        {
            pickupNotificationMessage = "";
            try
            {
                using (SqlConnection con = OpenConnection())
                {

                    int carId = 0;
                    string status = "";
                    string carName = "";
                    DateTime returnDate = DateTime.Today;
                    decimal baseCost = 0;
                    decimal storedHourlyPenalty = 100.00m;

                    using (SqlCommand checkCmd = new SqlCommand(@"
SELECT r.CarId, r.Status, r.ReturnDate, r.TotalCost, ISNULL(r.PenaltyPerHour, 100.00) AS PenaltyPerHour, c.Brand + ' ' + c.Model AS CarName
FROM Rentals r
INNER JOIN Cars c ON r.CarId = c.CarId
WHERE r.RentalId = @RentalId", con))
                    {
                        checkCmd.Parameters.AddWithValue("@RentalId", rentalId);
                        using (SqlDataReader reader = checkCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                message = "Rental record not found.";
                                return false;
                            }
                            carId = Convert.ToInt32(reader["CarId"]);
                            status = reader["Status"].ToString()!;
                            returnDate = Convert.ToDateTime(reader["ReturnDate"]);
                            baseCost = Convert.ToDecimal(reader["TotalCost"]);
                            storedHourlyPenalty = Convert.ToDecimal(reader["PenaltyPerHour"]);
                            carName = reader["CarName"].ToString()!;
                        }
                    }

                    if (status == "Returned")
                    {
                        message = "This rental is already marked as returned.";
                        return false;
                    }

                    if (status != "Active" && status != "Overdue")
                    {
                        message = "Only Active or Overdue rentals can be checked in. Current status: " + status +
                                  "\n\nTo give a returned car to the next Reserved client, use 'Assign to Next Reserved'.";
                        return false;
                    }

                    decimal effectiveHourlyRate = overrideHourlyPenalty ?? storedHourlyPenalty;
                    int overdueHours = ComputeOverdueHours(returnDate, DateTime.Now);
                    decimal penaltyAmount = overdueHours * effectiveHourlyRate;

                    // Mark this rental as returned and record any hourly overdue penalty
                    using (SqlCommand updateRentCmd = new SqlCommand(@"
UPDATE Rentals
SET Status = 'Returned',
    PenaltyPerHour = @Rate,
    OverdueHours = @Hours,
    PenaltyAmount = @Penalty
WHERE RentalId = @RentalId", con))
                    {
                        updateRentCmd.Parameters.AddWithValue("@Rate", effectiveHourlyRate);
                        updateRentCmd.Parameters.AddWithValue("@Hours", overdueHours);
                        updateRentCmd.Parameters.AddWithValue("@Penalty", penaltyAmount);
                        updateRentCmd.Parameters.AddWithValue("@RentalId", rentalId);
                        updateRentCmd.ExecuteNonQuery();
                    }

                    string penaltySummary = overdueHours > 0
                        ? " [Overdue Penalty: " + overdueHours + " hr/s @ ₱" + effectiveHourlyRate.ToString("N2") +
                          "/hr = ₱" + penaltyAmount.ToString("N2") + " | Final Total: ₱" + (baseCost + penaltyAmount).ToString("N2") + "]"
                        : "";

                    // Find the next Reserved customer waiting for this car (today or future)
                    int nextReservedId = 0;
                    string nextCustomerName = "";
                    string nextCustomerPhone = "";
                    string nextPickupLocation = "";
                    DateTime nextPickupDate = DateTime.Today;

                    using (SqlCommand nextCmd = new SqlCommand(@"
SELECT TOP 1 RentalId, CustomerName, CustomerPhone, RentDate, ISNULL(PickupLocation, 'Main Office') AS PickupLocation
FROM Rentals
WHERE CarId = @CarId AND Status = 'Reserved' AND RentDate >= @Today
ORDER BY RentDate ASC, RentalId ASC", con))
                    {
                        nextCmd.Parameters.AddWithValue("@CarId", carId);
                        nextCmd.Parameters.AddWithValue("@Today", DateTime.Today);
                        using (SqlDataReader reader = nextCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nextReservedId = Convert.ToInt32(reader["RentalId"]);
                                nextCustomerName = reader["CustomerName"].ToString()!;
                                nextCustomerPhone = reader["CustomerPhone"].ToString()!;
                                nextPickupDate = Convert.ToDateTime(reader["RentDate"]);
                                nextPickupLocation = reader["PickupLocation"].ToString()!;
                            }
                        }
                    }

                    if (nextReservedId > 0 && nextPickupDate.Date == DateTime.Today)
                    {
                        // Activate the next booking that starts today
                        using (SqlCommand activateCmd = new SqlCommand(
                            "UPDATE Rentals SET Status = 'Active' WHERE RentalId = @Id", con))
                        {
                            activateCmd.Parameters.AddWithValue("@Id", nextReservedId);
                            activateCmd.ExecuteNonQuery();
                        }
                        // Keep car as Rented
                        using (SqlCommand updateCarCmd = new SqlCommand("UPDATE Cars SET Status = 'Rented' WHERE CarId = @CarId", con))
                        {
                            updateCarCmd.Parameters.AddWithValue("@CarId", carId);
                            updateCarCmd.ExecuteNonQuery();
                        }

                        string notifTitle = "Ready for Pickup (Returned) — #" + nextReservedId;
                        pickupNotificationMessage = carName + " has been returned and is now READY FOR PICKUP by reserved customer " +
                            nextCustomerName + " (" + nextCustomerPhone + ") — Reservation #" + nextReservedId + " at " + nextPickupLocation + "!";
                        CreateNotification(con, null, nextReservedId, notifTitle, pickupNotificationMessage, "ReturnReadyForReserved");

                        message = "Rental #" + rentalId + " returned." + penaltySummary + " Next reservation #" + nextReservedId + " (" + nextCustomerName + ") is now READY FOR PICKUP and automatically activated!";
                    }
                    else
                    {
                        // No booking today — set car to Available
                        using (SqlCommand updateCarCmd = new SqlCommand("UPDATE Cars SET Status = 'Available' WHERE CarId = @CarId", con))
                        {
                            updateCarCmd.Parameters.AddWithValue("@CarId", carId);
                            updateCarCmd.ExecuteNonQuery();
                        }

                        if (nextReservedId > 0)
                        {
                            string notifTitle = "Vehicle Returned — Upcoming Pickup Ready (#" + nextReservedId + ")";
                            pickupNotificationMessage = carName + " has been returned and is now READY FOR PICKUP for reserved customer " +
                                nextCustomerName + " (" + nextCustomerPhone + ") — Reservation #" + nextReservedId +
                                " (Pick-up: " + nextPickupDate.ToString("MMM dd, yyyy") + " at " + nextPickupLocation + ").";
                            CreateNotification(con, null, nextReservedId, notifTitle, pickupNotificationMessage, "ReturnReadyForReserved");

                            message = "Rental #" + rentalId + " returned." + penaltySummary + " Vehicle is now Available and ready for reserved customer " +
                                nextCustomerName + " (Reservation #" + nextReservedId + " on " + nextPickupDate.ToString("MMM dd, yyyy") + ").";
                        }
                        else
                        {
                            message = "Rental #" + rentalId + " returned successfully!" + penaltySummary + " Vehicle is now Available.";
                        }
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public static void CreateNotification(SqlConnection con, SqlTransaction? tx, int rentalId, string title, string message, string notificationType)
        {
            string sql = @"
INSERT INTO Notifications (RentalId, Title, Message, NotificationType, IsRead)
VALUES (@RentalId, @Title, @Message, @Type, 0);";
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddWithValue("@RentalId", rentalId);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Message", message);
                cmd.Parameters.AddWithValue("@Type", notificationType);
                cmd.ExecuteNonQuery();
            }
        }

        public static List<PickupNotification> GetNotifications()
        {
            var list = new List<PickupNotification>();
            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    string sql = @"
SELECT TOP 50 NotificationId, RentalId, Title, Message, NotificationType, IsRead, CreatedAt
FROM Notifications
ORDER BY IsRead ASC, NotificationId DESC";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PickupNotification
                            {
                                NotificationId = Convert.ToInt32(reader["NotificationId"]),
                                RentalId = Convert.ToInt32(reader["RentalId"]),
                                Title = reader["Title"].ToString()!,
                                Message = reader["Message"].ToString()!,
                                NotificationType = reader["NotificationType"].ToString()!,
                                IsRead = Convert.ToBoolean(reader["IsRead"]),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                            });
                        }
                    }
                }
            }
            catch
            {
            }
            return list;
        }

        public static int GetUnreadNotificationCount()
        {
            try
            {
                using (SqlConnection con = OpenConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Notifications WHERE IsRead = 0", con))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch
            {
                return 0;
            }
        }

        public static void MarkNotificationRead(int notificationId)
        {
            try
            {
                using (SqlConnection con = OpenConnection())
                using (SqlCommand cmd = new SqlCommand("UPDATE Notifications SET IsRead = 1 WHERE NotificationId = @Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", notificationId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
            }
        }

        public static void MarkAllNotificationsRead()
        {
            try
            {
                using (SqlConnection con = OpenConnection())
                using (SqlCommand cmd = new SqlCommand("UPDATE Notifications SET IsRead = 1 WHERE IsRead = 0", con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
            }
        }

        // Manually activate a 'Reserved' rental — staff confirms car is ready for pickup
        public static bool ActivateReservation(int rentalId, out string message)
        {
            try
            {
                using (SqlConnection con = OpenConnection())
                {

                    // Get the rental and check its status
                    string status = "";
                    int carId = 0;
                    using (SqlCommand getCmd = new SqlCommand(
                        "SELECT Status, CarId FROM Rentals WHERE RentalId = @RentalId", con))
                    {
                        getCmd.Parameters.AddWithValue("@RentalId", rentalId);
                        using (SqlDataReader reader = getCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                message = "Rental #" + rentalId + " not found.";
                                return false;
                            }
                            status = reader["Status"].ToString()!;
                            carId = Convert.ToInt32(reader["CarId"]);
                        }
                    }

                    // Only allow activating a Reserved rental
                    if (status != "Reserved")
                    {
                        if (status == "Active")
                            message = "This booking is already Active.";
                        else if (status == "Returned")
                            message = "This rental has already been returned and cannot be activated.";
                        else
                            message = "Only Reserved bookings can be activated. Current status: " + status;
                        return false;
                    }

                    // Check if the car is currently free (no Active or Overdue rental on it)
                    bool carBusy = false;
                    using (SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Rentals WHERE CarId = @CarId AND Status IN ('Active', 'Overdue')", con))
                    {
                        checkCmd.Parameters.AddWithValue("@CarId", carId);
                        carBusy = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                    }

                    if (carBusy)
                    {
                        message = "The vehicle still has an active rental in progress. Please process the current return first before activating this reservation.";
                        return false;
                    }

                    // Activate the reservation
                    using (SqlCommand activateCmd = new SqlCommand(
                        "UPDATE Rentals SET Status = 'Active' WHERE RentalId = @RentalId", con))
                    {
                        activateCmd.Parameters.AddWithValue("@RentalId", rentalId);
                        activateCmd.ExecuteNonQuery();
                    }

                    // Mark the car as Rented
                    using (SqlCommand updateCarCmd = new SqlCommand(
                        "UPDATE Cars SET Status = 'Rented' WHERE CarId = @CarId", con))
                    {
                        updateCarCmd.Parameters.AddWithValue("@CarId", carId);
                        updateCarCmd.ExecuteNonQuery();
                    }

                    message = "Reservation #" + rentalId + " is now ACTIVE! Vehicle has been marked as Rented and is ready for pickup.";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        // After a check-in, assign the now-available car to the next Reserved booking for that vehicle
        public static bool AssignReturnedCarToNextReservation(int returnedRentalId, out string message)
        {
            try
            {
                using (SqlConnection con = OpenConnection())
                {

                    int carId = 0;
                    string status = "";
                    string carName = "";

                    using (SqlCommand getCmd = new SqlCommand(@"
SELECT r.CarId, r.Status, c.Brand + ' ' + c.Model AS CarName
FROM Rentals r
INNER JOIN Cars c ON r.CarId = c.CarId
WHERE r.RentalId = @RentalId", con))
                    {
                        getCmd.Parameters.AddWithValue("@RentalId", returnedRentalId);
                        using (SqlDataReader reader = getCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                message = "Rental #" + returnedRentalId + " not found.";
                                return false;
                            }
                            carId = Convert.ToInt32(reader["CarId"]);
                            status = reader["Status"].ToString()!;
                            carName = reader["CarName"].ToString()!;
                        }
                    }

                    if (status != "Returned")
                    {
                        if (status == "Active" || status == "Overdue")
                            message = "This rental is still " + status + ". Process the return / check-in first so the car becomes Available.";
                        else if (status == "Reserved")
                            message = "This row is already a Reserved booking. Use this button after selecting a Returned rental, or activate this reservation directly.";
                        else
                            message = "Select a Returned rental so the Available car can be given to the next Reserved client. Current status: " + status;
                        return false;
                    }

                    bool carBusy = false;
                    using (SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Rentals WHERE CarId = @CarId AND Status IN ('Active', 'Overdue')", con))
                    {
                        checkCmd.Parameters.AddWithValue("@CarId", carId);
                        carBusy = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                    }

                    if (carBusy)
                    {
                        message = "'" + carName + "' still has an unreturned rental. Process that return first.";
                        return false;
                    }

                    int nextReservedId = 0;
                    string nextCustomer = "";
                    DateTime nextPickup = DateTime.Today;

                    using (SqlCommand nextCmd = new SqlCommand(@"
SELECT TOP 1 RentalId, CustomerName, RentDate
FROM Rentals
WHERE CarId = @CarId AND Status = 'Reserved' AND RentDate >= @Today
ORDER BY RentDate ASC, RentalId ASC", con))
                    {
                        nextCmd.Parameters.AddWithValue("@CarId", carId);
                        nextCmd.Parameters.AddWithValue("@Today", DateTime.Today);
                        using (SqlDataReader reader = nextCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nextReservedId = Convert.ToInt32(reader["RentalId"]);
                                nextCustomer = reader["CustomerName"].ToString()!;
                                nextPickup = Convert.ToDateTime(reader["RentDate"]);
                            }
                        }
                    }

                    if (nextReservedId == 0)
                    {
                        using (SqlCommand availCmd = new SqlCommand(
                            "UPDATE Cars SET Status = 'Available' WHERE CarId = @CarId", con))
                        {
                            availCmd.Parameters.AddWithValue("@CarId", carId);
                            availCmd.ExecuteNonQuery();
                        }
                        message = "'" + carName + "' is Available. There is no upcoming Reserved client waiting for this vehicle.";
                        return false;
                    }

                    using (SqlCommand activateCmd = new SqlCommand(
                        "UPDATE Rentals SET Status = 'Active' WHERE RentalId = @Id", con))
                    {
                        activateCmd.Parameters.AddWithValue("@Id", nextReservedId);
                        activateCmd.ExecuteNonQuery();
                    }

                    using (SqlCommand updateCarCmd = new SqlCommand(
                        "UPDATE Cars SET Status = 'Rented' WHERE CarId = @CarId", con))
                    {
                        updateCarCmd.Parameters.AddWithValue("@CarId", carId);
                        updateCarCmd.ExecuteNonQuery();
                    }

                    message = "'" + carName + "' from returned rental #" + returnedRentalId +
                              " is now assigned to Reserved client " + nextCustomer +
                              " (reservation #" + nextReservedId + ", pickup " + nextPickup.ToString("yyyy-MM-dd") +
                              "). Booking is now Active and the vehicle is Rented.";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection con = OpenConnection())
                {
                    message = "Connected to CarRentalDB successfully!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }
    }
}
