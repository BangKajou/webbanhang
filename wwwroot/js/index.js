// Home Page Scripts
document.addEventListener('DOMContentLoaded', async () => {
    await loadCategories();
    await loadFeaturedProducts();
    await loadTopProducts();
    setupSearch();
});

// Load Categories
async function loadCategories() {
    try {
        const categories = await categoryAPI.getAll();
        const grid = document.getElementById('categoriesGrid');
        
        if (!grid) return;
        
        if (categories.length === 0) {
            grid.innerHTML = '<p class="loading">Chưa có danh mục nào</p>';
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
            'mascara': 'fa-eye'
        };

        grid.innerHTML = categories.slice(0, 8).map(category => {
            const icon = categoryIcons[category.name.toLowerCase().replace(/\s+/g, '_')] || 'fa-box';
            return `
                <a href="products.html?category=${category.id}" class="category-card">
                    <i class="fas ${icon}"></i>
                    <h3>${category.name}</h3>
                    <p>${category.description || ''}</p>
                </a>
            `;
        }).join('');
    } catch (error) {
        console.error('Error loading categories:', error);
        const grid = document.getElementById('categoriesGrid');
        if (grid) {
            grid.innerHTML = '<p class="loading">Không thể tải danh mục</p>';
        }
    }
}

// Load Featured Products
async function loadFeaturedProducts() {
    try {
        const products = await productAPI.getAll();
        const grid = document.getElementById('featuredProducts');
        
        if (!grid) return;
        
        if (products.length === 0) {
            grid.innerHTML = '<p class="loading">Chưa có sản phẩm nào</p>';
            return;
        }

        const featured = products.slice(0, 8);
        grid.innerHTML = featured.map(product => createProductCard(product)).join('');
        
        // Add event listeners for add to cart buttons
        attachAddToCartListeners();
    } catch (error) {
        console.error('Error loading featured products:', error);
        const grid = document.getElementById('featuredProducts');
        if (grid) {
            grid.innerHTML = '<p class="loading">Không thể tải sản phẩm</p>';
        }
    }
}

// Load Top Products
async function loadTopProducts() {
    try {
        const topProducts = await productAPI.getTopProducts(8);
        const grid = document.getElementById('topProducts');
        
        if (!grid) return;
        
        if (topProducts.length === 0) {
            // Fallback to regular products if top products not available
            const products = await productAPI.getAll();
            const top = products.slice(0, 8);
            grid.innerHTML = top.map(product => createProductCard(product)).join('');
        } else {
            // Fetch full product details for top products
            const productPromises = topProducts.map(tp => productAPI.getById(tp.productId));
            const products = await Promise.all(productPromises);
            grid.innerHTML = products.map(product => createProductCard(product)).join('');
        }
        
        attachAddToCartListeners();
    } catch (error) {
        console.error('Error loading top products:', error);
        const grid = document.getElementById('topProducts');
        if (grid) {
            grid.innerHTML = '<p class="loading">Không thể tải sản phẩm bán chạy</p>';
        }
    }
}

// Create Product Card HTML
function createProductCard(product) {
    const imageUrl = product.imageUrl || 'https://via.placeholder.com/250x250?text=No+Image';
    const brand = product.brand || '';
    const rating = product.rating || 0;
    const reviewCount = product.reviewCount || 0;
    
    return `
        <div class="product-card" data-product-id="${product.id}">
            <img src="${imageUrl}" alt="${product.name}" class="product-image" 
                 onerror="this.src='https://via.placeholder.com/250x250?text=No+Image'">
            <div class="product-info">
                <div class="product-brand">${brand}</div>
                <h3 class="product-name">${product.name}</h3>
                ${rating > 0 ? `
                    <div class="product-rating">
                        <i class="fas fa-star"></i>
                        <span>${rating.toFixed(1)} (${reviewCount})</span>
                    </div>
                ` : ''}
                <div class="product-price">${formatCurrency(product.price)}</div>
                <div class="product-actions">
                    <a href="product-detail.html?id=${product.id}" class="btn btn-secondary" style="flex: 1; text-align: center; padding: 0.75rem;">Xem chi tiết</a>
                    <button class="btn-add-cart" onclick="addToCart('${product.id}')">
                        <i class="fas fa-cart-plus"></i>
                    </button>
                </div>
            </div>
        </div>
    `;
}

// Attach Add to Cart Listeners
function attachAddToCartListeners() {
    document.querySelectorAll('.btn-add-cart').forEach(btn => {
        btn.addEventListener('click', async (e) => {
            e.preventDefault();
            const productId = btn.closest('.product-card')?.dataset.productId;
            if (productId) {
                await addToCart(productId);
            }
        });
    });
}

// Add to Cart Function
async function addToCart(productId) {
    try {
        const product = await productAPI.getById(productId);
        cart.addItem(product, 1);
    } catch (error) {
        console.error('Error adding to cart:', error);
        alert('Không thể thêm sản phẩm vào giỏ hàng');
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

// Make addToCart available globally
window.addToCart = addToCart;

