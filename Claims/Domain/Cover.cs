using MongoDB.Bson.Serialization.Attributes;

namespace Claims.Domain
{
    public class Cover
    {
        [BsonId]
        public string Id { get; set; } = string.Empty;

        [BsonElement("startDate")]
        //[BsonDateTimeOptions(DateOnly = true)]
        public DateTime StartDate { get; set; }

        [BsonElement("endDate")]
        //[BsonDateTimeOptions(DateOnly = true)]
        public DateTime EndDate { get; set; }

        [BsonElement("coverType")]
        public CoverType Type { get; set; }

        [BsonElement("premium")]
        public decimal Premium { get; set; }
    }
}