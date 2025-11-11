// Categories Page Scripts
document.addEventListener('DOMContentLoaded', async () => {
    await loadCategories();
    setupSearch();
});

// Load Categories
async function loadCategories() {
    try {
        const categories = await categoryAPI.getAll();
        const container = document.getElementById('categoriesContainer');
        
        if (!container) return;
        
        if (categories.length === 0) {
            container.innerHTML = '<p class="loading">Chưa có danh mục nào</p>';
            return;
        }

        const categoryIcons = {
            'kem_duong_da': 'fa-spa',
            'serum': 'fa-flask',
            'son_moi': 'fa-lips',
            'kem_chong_nang': 'fa-sun',
            'toner': 'fa-tint',
            'mat_na': 'fa-mask',
            'phan_nen': 'fa-palette',
            'mascara': 'fa-eye',
            'dau_goi': 'fa-shampoo',
            'sua_tam': 'fa-soap',
            'nuoc_hoa': 'fa-spray-can'
        };

        // Load product count for each category
        const categoriesWithCount = await Promise.all(
            categories.map(async (category) => {
                try {
                    const products = await productAPI.getByCategory(category.id);
                    return {
                        ...category,
                        productCount: products.length
                    };
                } catch (error) {
                    return {
                        ...category,
                        productCount: 0
                    };
                }
            })
        );

        container.innerHTML = `
            <div class="categories-grid">
                ${categoriesWithCount.map(category => {
                    const icon = categoryIcons[category.name.toLowerCase().replace(/\s+/g, '_')] || 'fa-box';
                    return `
                        <a href="products.html?category=${category.id}" class="category-card-large">
                            <div class="category-header">
                                <div class="category-icon">
                                    <i class="fas ${icon}"></i>
                                </div>
                                <h2>${category.name}</h2>
                            </div>
                            <div class="category-body">
                                <p class="category-description">
                                    ${category.description || 'Khám phá các sản phẩm mỹ phẩm chất lượng cao trong danh mục này'}
                                </p>
                                <div class="category-stats">
                                    <div class="stat-item">
                                        <span class="stat-value">${category.productCount}</span>
                                        <span class="stat-label">Sản phẩm</span>
                                    </div>
                                </div>
                            </div>
                        </a>
                    `;
                }).join('')}
            </div>
        `;
    } catch (error) {
        console.error('Error loading categories:', error);
        const container = document.getElementById('categoriesContainer');
        if (container) {
            container.innerHTML = '<p class="loading">Không thể tải danh mục</p>';
        }
    }
}

// Setup Search
function setupSearch() {
    const searchBtn = document.getElementById('searchBtn');
    const searchInput = document.getElementById('searchInput');
    
    const performSearch = () => {
        const keyword = searchInput.value.trim();
        if (keyword) {
            window.location.href = `products.html?search=${encodeURIComponent(keyword)}`;
        }
    };
    
    if (searchBtn) {
        searchBtn.addEventListener('click', performSearch);
    }
    
    if (searchInput) {
        searchInput.addEventListener('keypress', (e) => {
            if (e.key === 'Enter') {
                performSearch();
            }
        });
    }
}

