using Microsoft.Extensions.VectorData;

namespace semantickernl.Models
{


    public class ChunkModel
    {
        [VectorStoreKey]
        public Guid ChunkId { get; set; }

        [VectorStoreData]
        public string SourceDocument { get; set; } = string.Empty;

        [VectorStoreData]
        public string TextContent { get; set; } = string.Empty;

        [VectorStoreVector(1536, DistanceFunction = DistanceFunction.CosineSimilarity, IndexKind = IndexKind.Hnsw, StorageName = "hotel_description_embedding")]
        public ReadOnlyMemory<float> Embedding { get; set; }
    }
}
