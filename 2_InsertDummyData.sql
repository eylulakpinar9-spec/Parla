USE PaslaDB;
GO

-- Insert Users
INSERT INTO Users (Name, Email, PasswordHash, Role) VALUES 
('Acun Ilicali', 'acun@pasla.com', '123456', 'Organizer'),
('Eylul Akpinar', 'eylul@pasla.com', '123456', 'Admin'),
('Ahmet Yilmaz', 'ahmet@test.com', '123456', 'User'),
('Ayse Demir', 'ayse@test.com', '123456', 'User');

-- Insert Events
INSERT INTO Events (Title, Location, EventDate, Category, TicketCapacity, Price) VALUES
('Tarkan Konseri', 'Harbiye Acik Hava', '2025-07-20 21:00:00', 'Concert', 5000, 750.00),
('Galatasaray vs Fenerbahce', 'RAMS Park', '2025-05-19 19:00:00', 'Sports', 52000, 1500.00),
('Yapay Zeka Zirvesi', 'ICC Istanbul', '2025-09-10 09:00:00', 'Conference', 1000, 200.00);

-- Insert Tickets (owned by users)
INSERT INTO Tickets (EventID, UserID, Code, Status) VALUES
(1, 3, 'TKT-001-ARK', 'Active'), -- Ahmet owns Tarkan Ticket
(2, 4, 'TKT-002-DER', 'Active'); -- Ayse owns Derby Ticket

-- Insert Notifications
INSERT INTO Notifications (UserID, Message) VALUES
(3, 'Welcome to Pasla! Start browsing events now.');
GO
