using Newtonsoft.Json;
using webapi.Schema;

namespace webapi.Services
{
    /// <summary>
    /// Service for loading and managing mock dealer and car data from JSON files.
    /// </summary>
    public class MockDataService
    {
        public List<DealerBase>? dealers;

        /// <summary>
        /// Initializes the MockDataService and loads data from JSON files.
        /// </summary>
        public MockDataService()
        {
            LoadDealersFromJson();
            LoadCarsFromJson();
        }

        /// <summary>
        /// Loads dealer data from the JSON file and initializes the dealers list.
        /// </summary>
        private void LoadDealersFromJson()
        {
            var dataPath = GetDataFilePath("dealers.json");
            if (!File.Exists(dataPath))
            {
                throw new FileNotFoundException($"Dealers data file not found at {dataPath}");
            }

            var jsonContent = File.ReadAllText(dataPath);
            var dealerData = JsonConvert.DeserializeObject<List<DealerDto>>(jsonContent);

            dealers = new List<DealerBase>();

            if (dealerData != null)
            {
                foreach (var dto in dealerData)
                {
                    DealerBase dealer;

                    // Create appropriate dealer type based on dealerType field
                    if (dto.DealerType == "Dealer1")
                    {
                        dealer = new Dealer1
                        {
                            Id = dto.Id,
                            Name = dto.Name,
                            Status = dto.Status,
                            Cars = new List<Car>()
                        };
                    }
                    else if (dto.DealerType == "Dealer2")
                    {
                        dealer = new Dealer2
                        {
                            Id = dto.Id,
                            Name = dto.Name,
                            Status = dto.Status,
                            Cars = new List<Car>()
                        };
                    }
                    else
                    {
                        dealer = new DealerBase
                        {
                            Id = dto.Id,
                            Name = dto.Name,
                            Status = dto.Status,
                            Cars = new List<Car>()
                        };
                    }

                    dealers.Add(dealer);
                }
            }
        }

        /// <summary>
        /// Loads car data from the JSON file and associates cars with their respective dealers.
        /// </summary>
        private void LoadCarsFromJson()
        {
            var dataPath = GetDataFilePath("cars.json");
            if (!File.Exists(dataPath))
            {
                throw new FileNotFoundException($"Cars data file not found at {dataPath}");
            }

            var jsonContent = File.ReadAllText(dataPath);
            var carData = JsonConvert.DeserializeObject<List<CarDto>>(jsonContent);

            if (carData != null && dealers != null)
            {
                foreach (var carDto in carData)
                {
                    var dealer = dealers.FirstOrDefault(d => d.Id == carDto.DealerId);
                    if (dealer != null)
                    {
                        var car = new Car
                        {
                            Brand = carDto.Brand,
                            Model = carDto.Model,
                            Price = carDto.Price,
                            Mileage = carDto.Mileage,
                            Color = carDto.Color,
                            Dealer = dealer
                        };

                        dealer.Cars.Add(car);
                    }
                }
            }
        }

        /// <summary>
        /// Resolves the full path to a data file in the Data directory.
        /// Uses the content root path from the application context.
        /// </summary>
        /// <param name="fileName">The name of the data file (e.g., "dealers.json")</param>
        /// <returns>The full path to the data file</returns>
        private string GetDataFilePath(string fileName)
        {
            // Get the directory of the current executable or use the base directory for ASP.NET Core
            var baseDir = AppContext.BaseDirectory;
            return Path.Combine(baseDir, "Data", fileName);
        }

        public string GetCars(int? dealerId) 
        {
            var carList = new List<Car>();
            
            if (dealers != null)
            {
                var currentDealer = dealers.Find(d => d.Id == dealerId);
                if (currentDealer != null)
                {
                    carList = currentDealer.Cars;
                }
            }

            var jsonData = JsonConvert.SerializeObject(new { cars = carList }, Formatting.Indented, 
                new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });

            return jsonData;
        }

        public string GetDealers()
        {
            var dealersInfo = new List<dynamic>();
            if (dealers != null)
            {
                dealersInfo = dealers.Select(d => new { Id = d.Id, Name = d.Name }).Cast<dynamic>().ToList();
            }

            var jsonData = JsonConvert.SerializeObject(new { dealers = dealersInfo }, Formatting.Indented,
                new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });

            return jsonData;
        }
    }

    /// <summary>
    /// Data Transfer Object for dealer data from JSON files.
    /// </summary>
    internal class DealerDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("status")]
        public string Status { get; set; } = "Inactive";

        [JsonProperty("dealerType")]
        public string DealerType { get; set; } = "DealerBase";
    }

    /// <summary>
    /// Data Transfer Object for car data from JSON files.
    /// </summary>
    internal class CarDto
    {
        [JsonProperty("dealerId")]
        public int DealerId { get; set; }

        [JsonProperty("brand")]
        public string Brand { get; set; } = string.Empty;

        [JsonProperty("model")]
        public string Model { get; set; } = string.Empty;

        [JsonProperty("price")]
        public int Price { get; set; }

        [JsonProperty("mileage")]
        public int Mileage { get; set; }

        [JsonProperty("color")]
        public string Color { get; set; } = string.Empty;
    }
}
