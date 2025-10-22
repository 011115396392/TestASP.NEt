$(document).ready(function () {
    // Attach click handler for delete buttons on categories (can extend for others)
    $('.delete-category').click(function () {
        if (!confirm('Are you sure you want to delete this category?')) return;

        var categoryId = $(this).data('id');
        var row = $('#categoryRow_' + categoryId);
        var token = $('input[name="__RequestVerificationToken"]').val();

        $.ajax({
            url: '/Category/DeleteCategory',
            type: 'POST',
            data: {
                id: categoryId,
                __RequestVerificationToken: token
            },
            success: function (response) {
                if (response.success) {
                    row.fadeOut(500, function () { $(this).remove(); });
                } else {
                    alert(response.message);
                }
            },
            error: function () {
                alert('Error occurred while deleting category.');
            }
        });
    });
});
