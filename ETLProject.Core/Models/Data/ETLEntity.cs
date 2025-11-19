namespace ETLProject.Core.Models.Data
{
    public class ETLEntity
    {
        public long Id { get; set; }

        public DateTime? Tpep_pickup_datetime { get; set; }
        public DateTime? Tpep_dropoff_datetime { get; set; }

        public int Passenger_count { get; set; }

        public double Trip_distance { get; set; }

        public string? Store_and_fwd_flag { get; set; }

        public int PULocationID { get; set; }

        public int DOLocationID { get; set; }

        public double Fare_amount { get; set; }

        public double Tip_amount { get; set; }
    }
}
