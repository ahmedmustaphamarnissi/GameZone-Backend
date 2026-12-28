using Models.DTO;

namespace Data_Access_Layer;

public interface ICommentsData
{
    Task<CommentDTO?> AddCommentAsync(CommentPostDTO Comment);
    Task<GetCommentsData?> GetCommentsAsync(CommentsRequest comment, int? userId);
    Task<int?> GetUserIdByCommentIdAsync(int CommentId);
    Task<bool> DeleteCommentAsync(int commentId);
    Task<CommentDTO?> UpdateCommentAsync(CommentPutDTO newComment);
}
