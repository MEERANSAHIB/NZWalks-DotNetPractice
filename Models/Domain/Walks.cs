namespace NZWalks.API.Models.Domain
{
    public class Walks
    {
        public Guid id { get; set; }

        public string Name { get; set; }

        public int Description { get; set; }

        public double LengthInKm { get; set; }

        public string? WalkImageUrl { get; set; }

        public Guid Difficultyid { get; set; }

        //Navigation Property
        public Difficulty Difficulty { get; set; }

        public Region Region { get; set; }
    }
}
