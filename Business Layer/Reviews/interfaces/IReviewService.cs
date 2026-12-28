using Models.DTO;

namespace Business_Layer;

public interface IReviewService
{
    Task<ReviewDTO> AddReviewAsync(ReviewPostDTO reviewDTO);
    Task<List<ReviewDTO>?> GetReviewAsync(ReviewsRequest review, int? userId);
    Task<int?> GetUserIdByReviewIdAsync(int ReviewId);
    Task<bool> DeleteReviewByReviewIdAsync(int reviewId);
    Task<ReviewDTO> UpdateReviewAsync(ReviewsPutDTO newReview);
}
