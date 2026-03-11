// Site JavaScript

$(document).ready(function() {
    // Initialize tooltips
    $('[data-bs-toggle="tooltip"]').tooltip();
    
    // Auto-hide alerts after 5 seconds
    setTimeout(function() {
        $('.alert').fadeOut('slow');
    }, 5000);
    
    // Add fade-in class to elements on load
    $('.pet-card, .category-card, .stat-card').addClass('fade-in');
    
    // Favorite button toggle
    $('.favorite-btn').click(function(e) {
        e.preventDefault();
        $(this).toggleClass('active');
        const icon = $(this).find('i');
        if ($(this).hasClass('active')) {
            icon.removeClass('far');
            icon.addClass('fas');
        } else {
            icon.removeClass('fas');
            icon.addClass('far');
        }
    });
    
    // Search form enhancement
    $('.search-box form').submit(function(e) {
        const searchInput = $(this).find('input[name="search"]').val();
        const categoryId = $(this).find('select').val();
        
        if (!searchInput && !categoryId) {
            e.preventDefault();
            window.location.href = '/Pets';
        }
    });
    
    // Confirm delete
    $('a[href*="Delete"]').click(function(e) {
        if (!confirm('Are you sure you want to delete this item?')) {
            e.preventDefault();
        }
    });
});
