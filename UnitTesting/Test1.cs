namespace UnitTesting
{
    using givers.Controllers;
    using givers.Models;
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestDonation()
        {
            Donation donation = new Donation();
            donation.Amount = 1;
            donation.ReceiptNumber = "123";
            donation.Status = "Paid";
            donation.Currency = "ZAR";
            donation.DonationType = "Monetary";
            donation.DonorId = "donor-001";
            donation.PaymentMethod = "Credit Card";
            donation.DonationId = Guid.NewGuid();
            donation.TransactionReference = "txn-001";
            donation.IsAnonymous = false;

            Assert.AreEqual(donation.Amount ,1);
            Assert.AreEqual("Paid", donation.Status);
            Assert.AreEqual("ZAR", donation.Currency);
            Assert.AreEqual("Monetary", donation.DonationType);
            Assert.AreEqual("donor-001", donation.DonorId);

        }
        [TestMethod]
        public void TestApplicationUser()
        {
            var user = new ApplicationUser
            {
                FirstName = "John",
                LastName = "Doe",
                Role = "Admin",
                ProfileImageUrl = "http://image.url",
                IsActive = true
            };
            Assert.AreEqual("John", user.FirstName);
            Assert.AreEqual("Doe", user.LastName);
            Assert.AreEqual("John Doe", user.FullName);
            Assert.AreEqual("Admin", user.Role);
            Assert.AreEqual("http://image.url", user.ProfileImageUrl);
            Assert.IsTrue(user.IsActive);
        }

        [TestMethod]
        public void TestRegisterViewModel()
        {
            var model = new givers.ViewModels.RegisterViewModel
            {
                Email = "test@example.com",
                Password = "Password123",
                ConfirmPassword = "Password123",
                FirstName = "Jane",
                LastName = "Smith",
                PhoneNumber = "1234567890",
                Role = "User"
            };
            Assert.AreEqual("test@example.com", model.Email);
            Assert.AreEqual("Password123", model.Password);
            Assert.AreEqual("Password123", model.ConfirmPassword);
            Assert.AreEqual("Jane", model.FirstName);
            Assert.AreEqual("Smith", model.LastName);
            Assert.AreEqual("1234567890", model.PhoneNumber);
            Assert.AreEqual("User", model.Role);
        }

        [TestMethod]
        public void TestLoginViewModel()
        {
            var model = new givers.ViewModels.LoginViewModel
            {
                Email = "login@example.com",
                Password = "Secret!",
                RememberMe = true
            };
            Assert.AreEqual("login@example.com", model.Email);
            Assert.AreEqual("Secret!", model.Password);
            Assert.IsTrue(model.RememberMe);
        }

        [TestMethod]
        public void TestLoginWith2faViewModel()
        {
            var model = new givers.ViewModels.LoginWith2faViewModel
            {
                TwoFactorCode = "123456",
                RememberMachine = true,
                RememberMe = false
            };
            Assert.AreEqual("123456", model.TwoFactorCode);
            Assert.IsTrue(model.RememberMachine);
            Assert.IsFalse(model.RememberMe);
        }

        [TestMethod]
        public void TestUserProfileViewModel()
        {
            var model = new givers.ViewModels.UserProfileViewModel
            {
                Email = "profile@example.com",
                FirstName = "Alice",
                LastName = "Wonderland",
                PhoneNumber = "0987654321",
                Role = "Moderator"
            };
            Assert.AreEqual("profile@example.com", model.Email);
            Assert.AreEqual("Alice", model.FirstName);
            Assert.AreEqual("Wonderland", model.LastName);
            Assert.AreEqual("0987654321", model.PhoneNumber);
            Assert.AreEqual("Moderator", model.Role);
        }

        [TestMethod]
        public void TestIncident()
        {
            var incident = new Incident
            {
                IncidentType = "Flood",
                Severity = 4,
                Description = "Severe flooding in area",
                Priority = 2,
                EstimatedAffected = 100,
                Status = "Reported",
                ReporterId = "user-001",
                LocationId = Guid.NewGuid()
            };
            Assert.AreEqual("Flood", incident.IncidentType);
            Assert.AreEqual(4, incident.Severity);
            Assert.AreEqual("Severe flooding in area", incident.Description);
            Assert.AreEqual(2, incident.Priority);
            Assert.AreEqual(100, incident.EstimatedAffected);
            Assert.AreEqual("Reported", incident.Status);
            Assert.AreEqual("user-001", incident.ReporterId);
        }

        [TestMethod]
        public void TestResource()
        {
            var resource = new Resource
            {
                ResourceType = "Food",
                Quantity = 50,
                Unit = "kg",
                Description = "Rice bags",
                EstimatedValue = 500.00m,
                StorageLocation = "Warehouse 1",
                Status = "Available"
            };
            Assert.AreEqual("Food", resource.ResourceType);
            Assert.AreEqual(50, resource.Quantity);
            Assert.AreEqual("kg", resource.Unit);
            Assert.AreEqual("Rice bags", resource.Description);
            Assert.AreEqual(500.00m, resource.EstimatedValue);
            Assert.AreEqual("Warehouse 1", resource.StorageLocation);
            Assert.AreEqual("Available", resource.Status);
        }

        [TestMethod]
        public void TestVolunteer()
        {
            var volunteer = new Volunteer
            {
                Skills = "First Aid",
                Availability = "Weekends",
                EmergencyContact = "Jane Doe, 555-1234",
                PreferredTasks = "Medical Assistance",
                BackgroundCheckStatus = "Approved",
                HoursContributed = 12.5m,
                Rating = 4.8m,
                IsActive = true,
                UserId = "user-002"
            };
            Assert.AreEqual("First Aid", volunteer.Skills);
            Assert.AreEqual("Weekends", volunteer.Availability);
            Assert.AreEqual("Jane Doe, 555-1234", volunteer.EmergencyContact);
            Assert.AreEqual("Medical Assistance", volunteer.PreferredTasks);
            Assert.AreEqual("Approved", volunteer.BackgroundCheckStatus);
            Assert.AreEqual(12.5m, volunteer.HoursContributed);
            Assert.AreEqual(4.8m, volunteer.Rating);
            Assert.IsTrue(volunteer.IsActive);
            Assert.AreEqual("user-002", volunteer.UserId);
        }
    }
}
