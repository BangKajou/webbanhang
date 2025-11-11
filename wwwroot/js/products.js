// Products Page Scripts
let allProducts = [];
let filteredProducts = [];
let currentPage = 1;
const itemsPerPage = 12;

document.addEventListener('DOMContentLoaded', async () => {
    await loadCategories();
    await loadProducts();
    setupSearch();
    setupFilters();
});

// Load Categories for Filters
async function loadCategories() {
    try {
        const categories = await categoryAPI.getAll();
        const container = document.getElementById('categoryFilters');
        
        if (container) {
            container.innerHTML = categories.map(cat => `
                <label>
                    <input type="checkbox" value="${cat.id}" data-filter="category">
                    ${cat.name}
                </label>
            `).join('');
        }
    } catch (error) {
        console.error('Error loading categories:', error);
    }
}

// Load Products
async function loadProducts() {
    try {
        // Check for search parameter
        const urlParams = new URLSearchParams(window.location.search);
        const searchKeyword = urlParams.get('search');
        const categoryId = urlParams.get('category');

        if (searchKeyword) {
            // Use search API
            const searchResults = await productAPI.search(searchKeyword);
            // Map search results to products (you may need to fetch full product details)
            allProducts = await Promise.all(
                searchResults.map(result => productAPI.getById(result.productId))
            );
        } else if (categoryId) {
            allProducts = await productAPI.getByCategory(categoryId);
        } else {
            allProducts = await productAPI.getAll();
        }

        filteredProducts = [...allProducts];
        extractBrands();
        updateProductCount();
        renderProducts();
        renderPagination();
    } catch (error) {
        console.error('Error loading products:', error);
        const grid = document.getElementById('productsGrid');
        if (grid) {
            grid.innerHTML = '<p class="loading">Không thể tải sản phẩm</p>';
        }
    }
}

// Extract Brands for Filter
function extractBrands() {
    const brands = [...new Set(allProducts.map(p => p.brand).filter(Boolean))];
    const container = document.getElementById('brandFilters');
    
    if (container) {
        container.innerHTML = brands.map(brand => `
            <label>
                <input type="checkbox" value="${brand}" data-filter="brand">
                ${brand}
            </label>
        `).join('');
    }
}

// Setup Filters
function setupFilters() {
    const priceRange = document.getElementById('priceRange');
    if (priceRange) {
        priceRange.addEventListener('input', (e) => {
            const maxPrice = parseInt(e.target.value);
            document.getElementById('maxPrice').textContent = formatCurrency(maxPrice);
        });
    }
}

// Apply Filters
function applyFilters() {
    const selectedCategories = Array.from(document.querySelectorAll('input[data-filter="category"]:checked'))
        .map(cb => cb.value);
    const selectedBrands = Array.from(document.querySelectorAll('input[data-filter="brand"]:checked'))
        .map(cb => cb.value);
    const selectedSkinTypes = Array.from(document.querySelectorAll('input[type="checkbox"]:checked'))
        .filter(cb => !cb.dataset.filter)
        .map(cb => cb.value);
    const maxPrice = parseInt(document.getElementById('priceRange').value);

    filteredProducts = allProducts.filter(product => {
        // Category filter
        if (selectedCategories.length > 0 && !selectedCategories.includes(product.categoryId)) {
            return false;
        }

        // Brand filter
        if (selectedBrands.length > 0 && !selectedBrands.includes(product.brand)) {
            return false;
        }

        // Skin type filter
        if (selectedSkinTypes.length > 0) {
            const productSkinTypes = product.skinType || [];
            const hasMatchingSkinType = selectedSkinTypes.some(st => 
                productSkinTypes.some(pst => pst.toLowerCase().includes(st.replace('_', ' ')))
            );
            if (!hasMatchingSkinType) return false;
        }

        // Price filter
        if (product.price > maxPrice) {
            return false;
        }

        return true;
    });

    currentPage = 1;
    updateProductCount();
    renderProducts();
    renderPagination();
}

// Clear Filters
function clearFilters() {
    document.querySelectorAll('input[type="checkbox"]').forEach(cb => cb.checked = false);
    document.getElementById('priceRange').value = 5000000;
    document.getElementById('maxPrice').textContent = formatCurrency(5000000);
    
    filteredProducts = [...allProducts];
    currentPage = 1;
    updateProductCount();
    renderProducts();
    renderPagination();
}

// Sort Products
function sortProducts() {
    const sortValue = document.getElementById('sortSelect').value;
    
    switch(sortValue) {
        case 'price-asc':
            filteredProducts.sort((a, b) => a.price - b.price);
            break;
        case 'price-desc':
            filteredProducts.sort((a, b) => b.price - a.price);
            break;
        case 'name-asc':
            filteredProducts.sort((a, b) => a.name.localeCompare(b.name));
            break;
        case 'name-desc':
            filteredProducts.sort((a, b) => b.name.localeCompare(a.name));
            break;
        case 'rating-desc':
            filteredProducts.sort((a, b) => (b.rating || 0) - (a.rating || 0));
            break;
        default:
            // Keep original order
            break;
    }
    
    currentPage = 1;
    renderProducts();
    renderPagination();
}

// Render Products
function renderProducts() {
    const grid = document.getElementById('productsGrid');
    if (!grid) return;

    const startIndex = (currentPage - 1) * itemsPerPage;
    const endIndex = startIndex + itemsPerPage;
    const pageProducts = filteredProducts.slice(startIndex, endIndex);

    if (pageProducts.length === 0) {
        grid.innerHTML = '<p class="loading">Không tìm thấy sản phẩm nào</p>';
        return;
    }

    grid.innerHTML = pageProducts.map(product => createProductCard(product)).join('');
    attachAddToCartListeners();
}

// Create Product Card (reuse from index.js)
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

// Render Pagination
function renderPagination() {
    const pagination = document.getElementById('pagination');
    if (!pagination) return;

    const totalPages = Math.ceil(filteredProducts.length / itemsPerPage);
    
    if (totalPages <= 1) {
        pagination.innerHTML = '';
        return;
    }

    let html = '';
    
    // Previous button
    html += `<button onclick="changePage(${currentPage - 1})" ${currentPage === 1 ? 'disabled' : ''}>
        <i class="fas fa-chevron-left"></i>
    </button>`;

    // Page numbers
    for (let i = 1; i <= totalPages; i++) {
        if (i === 1 || i === totalPages || (i >= currentPage - 2 && i <= currentPage + 2)) {
            html += `<button onclick="changePage(${i})" class="${i === currentPage ? 'active' : ''}">${i}</button>`;
        } else if (i === currentPage - 3 || i === currentPage + 3) {
            html += `<span>...</span>`;
        }
    }

    // Next button
    html += `<button onclick="changePage(${currentPage + 1})" ${currentPage === totalPages ? 'disabled' : ''}>
        <i class="fas fa-chevron-right"></i>
    </button>`;

    pagination.innerHTML = html;
}

// Change Page
function changePage(page) {
    const totalPages = Math.ceil(filteredProducts.length / itemsPerPage);
    if (page < 1 || page > totalPages) return;
    
    currentPage = page;
    renderProducts();
    renderPagination();
    window.scrollTo({ top: 0, behavior: 'smooth' });
}

// Update Product Count
function updateProductCount() {
    const countEl = document.getElementById('productCount');
    if (countEl) {
        countEl.textContent = `Tìm thấy ${filteredProducts.length} sản phẩm`;
    }
}

// Setup Search
function setupSearch() {
    const searchBtn = document.getElementById('searchBtn');
    const searchInput = document.getElementById('searchInput');
    
    // Set search input value if coming from search
    const urlParams = new URLSearchParams(window.location.search);
    const searchKeyword = urlParams.get('search');
    if (searchInput && searchKeyword) {
        searchInput.value = decodeURIComponent(searchKeyword);
    }
    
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

// Make functions available globally
window.addToCart = addToCart;
window.applyFilters = applyFilters;
window.clearFilters = clearFilters;
window.sortProducts = sortProducts;
window.changePage = changePage;

