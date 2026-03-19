using ContractorFinder.Models;

namespace ContractorFinder.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (context.Contractors.Any()) return;

        context.Contractors.AddRange(
            // Toronto, ON (43.65, -79.38)
            new Contractor
            {
                Name = "Toronto Elite Plumbing",
                ContractorType = "Plumber",
                Address = "123 King St W",
                City = "Toronto",
                StateProvince = "ON",
                PostalCode = "M5H 1J9",
                Country = "CA",
                Phone = "416-555-0101",
                Email = "info@torontoeliteplumbing.ca",
                Website = "https://torontoeliteplumbing.ca",
                Latitude = 43.648,
                Longitude = -79.382
            },
            new Contractor
            {
                Name = "Downtown Electric Toronto",
                ContractorType = "Electrician",
                Address = "456 Bay St",
                City = "Toronto",
                StateProvince = "ON",
                PostalCode = "M5G 2L3",
                Country = "CA",
                Phone = "416-555-0202",
                Email = "contact@downtownelectric.ca",
                Website = "https://downtownelectric.ca",
                Latitude = 43.655,
                Longitude = -79.379
            },
            new Contractor
            {
                Name = "Toronto Roofing Pros",
                ContractorType = "Roofer",
                Address = "789 Bloor St W",
                City = "Toronto",
                StateProvince = "ON",
                PostalCode = "M6G 1L4",
                Country = "CA",
                Phone = "416-555-0303",
                Email = "info@torontoroofers.ca",
                Latitude = 43.664,
                Longitude = -79.411
            },

            // Mississauga, ON (43.59, -79.64)
            new Contractor
            {
                Name = "Mississauga HVAC Solutions",
                ContractorType = "HVAC",
                Address = "100 City Centre Dr",
                City = "Mississauga",
                StateProvince = "ON",
                PostalCode = "L5B 2C9",
                Country = "CA",
                Phone = "905-555-0401",
                Email = "service@mississaugahvac.ca",
                Website = "https://mississaugahvac.ca",
                Latitude = 43.593,
                Longitude = -79.644
            },
            new Contractor
            {
                Name = "Peel Region Painters",
                ContractorType = "Painter",
                Address = "55 Hurontario St",
                City = "Mississauga",
                StateProvince = "ON",
                PostalCode = "L5G 3G8",
                Country = "CA",
                Phone = "905-555-0402",
                Email = "quote@peelpainters.ca",
                Latitude = 43.587,
                Longitude = -79.632
            },

            // Brampton, ON (43.73, -79.76)
            new Contractor
            {
                Name = "Brampton General Contracting",
                ContractorType = "General Contractor",
                Address = "10 Queen St E",
                City = "Brampton",
                StateProvince = "ON",
                PostalCode = "L6V 1A3",
                Country = "CA",
                Phone = "905-555-0501",
                Email = "jobs@bramptongc.ca",
                Website = "https://bramptongc.ca",
                Latitude = 43.731,
                Longitude = -79.759
            },
            new Contractor
            {
                Name = "Brampton Landscaping & Gardens",
                ContractorType = "Landscaper",
                Address = "222 Main St N",
                City = "Brampton",
                StateProvince = "ON",
                PostalCode = "L6X 1N1",
                Country = "CA",
                Phone = "905-555-0502",
                Email = "info@bramptonlandscaping.ca",
                Latitude = 43.725,
                Longitude = -79.764
            },

            // Vancouver, BC (49.28, -123.12)
            new Contractor
            {
                Name = "Pacific Plumbing Vancouver",
                ContractorType = "Plumber",
                Address = "800 Robson St",
                City = "Vancouver",
                StateProvince = "BC",
                PostalCode = "V6Z 3B7",
                Country = "CA",
                Phone = "604-555-0601",
                Email = "info@pacificplumbing.ca",
                Website = "https://pacificplumbing.ca",
                Latitude = 49.281,
                Longitude = -123.124
            },
            new Contractor
            {
                Name = "West Coast Electricians",
                ContractorType = "Electrician",
                Address = "1200 Burrard St",
                City = "Vancouver",
                StateProvince = "BC",
                PostalCode = "V6Z 1Z5",
                Country = "CA",
                Phone = "604-555-0602",
                Email = "service@westcoastelec.ca",
                Latitude = 49.276,
                Longitude = -123.132
            },
            new Contractor
            {
                Name = "Vancouver Flooring Specialists",
                ContractorType = "Flooring",
                Address = "333 Seymour St",
                City = "Vancouver",
                StateProvince = "BC",
                PostalCode = "V6B 3H6",
                Country = "CA",
                Phone = "604-555-0603",
                Email = "floors@vancflooring.ca",
                Latitude = 49.285,
                Longitude = -123.113
            },

            // Calgary, AB (51.04, -114.07)
            new Contractor
            {
                Name = "Calgary HVAC Masters",
                ContractorType = "HVAC",
                Address = "101 9th Ave SW",
                City = "Calgary",
                StateProvince = "AB",
                PostalCode = "T2P 1K7",
                Country = "CA",
                Phone = "403-555-0701",
                Email = "info@calgaryhvac.ca",
                Website = "https://calgaryhvac.ca",
                Latitude = 51.044,
                Longitude = -114.072
            },
            new Contractor
            {
                Name = "Stampede Roofing Calgary",
                ContractorType = "Roofer",
                Address = "500 Centre St S",
                City = "Calgary",
                StateProvince = "AB",
                PostalCode = "T2G 2C1",
                Country = "CA",
                Phone = "403-555-0702",
                Email = "roofs@stampedefroofing.ca",
                Latitude = 51.037,
                Longitude = -114.063
            },

            // Montreal, QC (45.50, -73.57)
            new Contractor
            {
                Name = "Montreal Masonry Experts",
                ContractorType = "Masonry",
                Address = "1000 Rue Sainte-Catherine O",
                City = "Montreal",
                StateProvince = "QC",
                PostalCode = "H3B 1H7",
                Country = "CA",
                Phone = "514-555-0801",
                Email = "info@montrealmasonry.ca",
                Latitude = 45.501,
                Longitude = -73.572
            },
            new Contractor
            {
                Name = "Quebec Carpenter Collective",
                ContractorType = "Carpenter",
                Address = "250 Rue McGill",
                City = "Montreal",
                StateProvince = "QC",
                PostalCode = "H2Y 2E1",
                Country = "CA",
                Phone = "514-555-0802",
                Email = "woodwork@qccarpenter.ca",
                Website = "https://qccarpenter.ca",
                Latitude = 45.503,
                Longitude = -73.556
            },

            // New York, NY (40.71, -74.00)
            new Contractor
            {
                Name = "Manhattan Plumbing Co.",
                ContractorType = "Plumber",
                Address = "350 5th Ave",
                City = "New York",
                StateProvince = "NY",
                PostalCode = "10118",
                Country = "US",
                Phone = "212-555-0901",
                Email = "info@manhattanplumbing.com",
                Website = "https://manhattanplumbing.com",
                Latitude = 40.748,
                Longitude = -73.985
            },
            new Contractor
            {
                Name = "NYC Electric Solutions",
                ContractorType = "Electrician",
                Address = "100 Broadway",
                City = "New York",
                StateProvince = "NY",
                PostalCode = "10005",
                Country = "US",
                Phone = "212-555-0902",
                Email = "contact@nycelectric.com",
                Latitude = 40.708,
                Longitude = -74.011
            },
            new Contractor
            {
                Name = "Brooklyn General Contractors",
                ContractorType = "General Contractor",
                Address = "45 Flatbush Ave",
                City = "Brooklyn",
                StateProvince = "NY",
                PostalCode = "11217",
                Country = "US",
                Phone = "718-555-0903",
                Email = "builds@brooklyngc.com",
                Website = "https://brooklyngc.com",
                Latitude = 40.682,
                Longitude = -73.979
            },

            // Los Angeles, CA (34.05, -118.24)
            new Contractor
            {
                Name = "LA Painters Guild",
                ContractorType = "Painter",
                Address = "6200 Hollywood Blvd",
                City = "Los Angeles",
                StateProvince = "CA",
                PostalCode = "90028",
                Country = "US",
                Phone = "323-555-1001",
                Email = "paint@lapainters.com",
                Website = "https://lapainters.com",
                Latitude = 34.101,
                Longitude = -118.327
            },
            new Contractor
            {
                Name = "SoCal Roofing & Repair",
                ContractorType = "Roofer",
                Address = "1500 S Figueroa St",
                City = "Los Angeles",
                StateProvince = "CA",
                PostalCode = "90015",
                Country = "US",
                Phone = "213-555-1002",
                Email = "info@socalroofing.com",
                Latitude = 34.040,
                Longitude = -118.267
            },

            // Chicago, IL (41.85, -87.65)
            new Contractor
            {
                Name = "Windy City HVAC",
                ContractorType = "HVAC",
                Address = "233 S Wacker Dr",
                City = "Chicago",
                StateProvince = "IL",
                PostalCode = "60606",
                Country = "US",
                Phone = "312-555-1101",
                Email = "service@windycityhvac.com",
                Website = "https://windycityhvac.com",
                Latitude = 41.879,
                Longitude = -87.636
            },
            new Contractor
            {
                Name = "Chicago Flooring Experts",
                ContractorType = "Flooring",
                Address = "1000 N Michigan Ave",
                City = "Chicago",
                StateProvince = "IL",
                PostalCode = "60611",
                Country = "US",
                Phone = "312-555-1102",
                Email = "floors@chicagoflooring.com",
                Latitude = 41.900,
                Longitude = -87.624
            },

            // Houston, TX (29.76, -95.37)
            new Contractor
            {
                Name = "Bayou City Plumbing",
                ContractorType = "Plumber",
                Address = "500 Texas Ave",
                City = "Houston",
                StateProvince = "TX",
                PostalCode = "77002",
                Country = "US",
                Phone = "713-555-1201",
                Email = "info@bayoucityplumbing.com",
                Website = "https://bayoucityplumbing.com",
                Latitude = 29.762,
                Longitude = -95.369
            },
            new Contractor
            {
                Name = "Houston Masonry & Stone",
                ContractorType = "Masonry",
                Address = "3000 Main St",
                City = "Houston",
                StateProvince = "TX",
                PostalCode = "77002",
                Country = "US",
                Phone = "713-555-1202",
                Email = "stone@houstonmasonry.com",
                Latitude = 29.748,
                Longitude = -95.374
            },

            // Phoenix, AZ (33.45, -112.07)
            new Contractor
            {
                Name = "Desert Sun Landscaping",
                ContractorType = "Landscaper",
                Address = "100 W Washington St",
                City = "Phoenix",
                StateProvince = "AZ",
                PostalCode = "85003",
                Country = "US",
                Phone = "602-555-1301",
                Email = "info@desertsunlandscape.com",
                Website = "https://desertsunlandscape.com",
                Latitude = 33.449,
                Longitude = -112.074
            },
            new Contractor
            {
                Name = "Phoenix Carpentry Workshop",
                ContractorType = "Carpenter",
                Address = "2020 N 7th St",
                City = "Phoenix",
                StateProvince = "AZ",
                PostalCode = "85006",
                Country = "US",
                Phone = "602-555-1302",
                Email = "woodwork@phoenixcarpentry.com",
                Latitude = 33.465,
                Longitude = -112.059
            },

            // Philadelphia, PA (39.95, -75.16)
            new Contractor
            {
                Name = "Philly Electric Works",
                ContractorType = "Electrician",
                Address = "1 Liberty Bell Pl",
                City = "Philadelphia",
                StateProvince = "PA",
                PostalCode = "19106",
                Country = "US",
                Phone = "215-555-1401",
                Email = "info@phillyelectric.com",
                Website = "https://phillyelectric.com",
                Latitude = 39.949,
                Longitude = -75.150
            },
            new Contractor
            {
                Name = "City of Brotherly Painters",
                ContractorType = "Painter",
                Address = "1500 Market St",
                City = "Philadelphia",
                StateProvince = "PA",
                PostalCode = "19102",
                Country = "US",
                Phone = "215-555-1402",
                Email = "paint@phillypainters.com",
                Latitude = 39.953,
                Longitude = -75.168
            },

            // Seattle, WA (47.61, -122.33)
            new Contractor
            {
                Name = "Emerald City Plumbing",
                ContractorType = "Plumber",
                Address = "600 Pine St",
                City = "Seattle",
                StateProvince = "WA",
                PostalCode = "98101",
                Country = "US",
                Phone = "206-555-1501",
                Email = "info@emeraldcityplumbing.com",
                Website = "https://emeraldcityplumbing.com",
                Latitude = 47.613,
                Longitude = -122.335
            },
            new Contractor
            {
                Name = "Pacific Northwest General Contractors",
                ContractorType = "General Contractor",
                Address = "1400 1st Ave",
                City = "Seattle",
                StateProvince = "WA",
                PostalCode = "98101",
                Country = "US",
                Phone = "206-555-1502",
                Email = "builds@pnwgc.com",
                Latitude = 47.607,
                Longitude = -122.339
            },
            new Contractor
            {
                Name = "Seattle Roofing & Gutters",
                ContractorType = "Roofer",
                Address = "2200 Westlake Ave",
                City = "Seattle",
                StateProvince = "WA",
                PostalCode = "98121",
                Country = "US",
                Phone = "206-555-1503",
                Email = "roofs@seattleroofing.com",
                Latitude = 47.620,
                Longitude = -122.341
            }
        );

        context.SaveChanges();
    }
}
