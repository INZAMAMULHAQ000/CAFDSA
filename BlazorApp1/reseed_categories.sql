-- Reseed Categories with professional data from reference image
DELETE FROM Categories;

INSERT INTO Categories (Id, Code, Description) VALUES (1, 'MECH', 'Mechanical');
INSERT INTO Categories (Id, Code, Description) VALUES (2, 'HVAC', 'Heating Ventillation Air-Conditioning');
INSERT INTO Categories (Id, Code, Description) VALUES (3, 'CHWS', 'Chilled Water Systems');
INSERT INTO Categories (Id, Code, Description) VALUES (4, 'ELEC', 'Electrical Systems');
INSERT INTO Categories (Id, Code, Description) VALUES (5, 'PLMB', 'Plumbing Systems');
INSERT INTO Categories (Id, Code, Description) VALUES (6, 'ELVV', 'Elevators & Vertical Transport');
INSERT INTO Categories (Id, Code, Description) VALUES (7, 'ARC', 'Architectural Assets');
INSERT INTO Categories (Id, Code, Description) VALUES (8, 'CVL', 'Civil Assets');
INSERT INTO Categories (Id, Code, Description) VALUES (9, 'STR', 'Structural Assets');
INSERT INTO Categories (Id, Code, Description) VALUES (10, 'ICT', 'Information & Communication Technology');
INSERT INTO Categories (Id, Code, Description) VALUES (11, 'SEC', 'Security Systems');
INSERT INTO Categories (Id, Code, Description) VALUES (12, 'FLS', 'Fire & Life Safety');
INSERT INTO Categories (Id, Code, Description) VALUES (13, 'VEH', 'Buggies & Operational Vehicles');
INSERT INTO Categories (Id, Code, Description) VALUES (14, 'BIO', 'Biological Assets');
INSERT INTO Categories (Id, Code, Description) VALUES (15, 'TOOL', 'Operational Tools & Cleaning Equipement');
