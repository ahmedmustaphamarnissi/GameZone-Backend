using Models.DTO;

namespace Data_Access_Layer;

public interface IReviewData
{
    Task<ReviewDTO?> AddReviewAsync(ReviewPostDTO reviewDTO);
    Task<List<ReviewDTO>?> GetReviewAsync(ReviewsRequest review, int? userId);
    Task<int?> GetUserIdByReviewIdAsync(int ReviewId);
    Task<bool> DeleteReviewByReviewIdAsync(int reviewId);
    Task<ReviewDTO?> UpdateReviewAsync(ReviewsPutDTO newReview);
}
