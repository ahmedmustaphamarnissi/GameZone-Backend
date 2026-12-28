using Models.DTO;

namespace Business_Layer;

public interface ICommentsService
{
    Task<CommentDTO?> AddCommentAsync(CommentPostDTO Comment);
    Task<GetCommentsData?> GetCommentsAsync(CommentsRequest comment, int? userId);
    Task<int?> GetUserIdByCommentIdAsync(int CommentId);
    Task<bool> DeleteCommentAsync(int commentId);
    Task<CommentDTO?> UpdateCommentAsync(CommentPutDTO newComment);
}
