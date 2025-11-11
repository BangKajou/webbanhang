// Product Detail Page Scripts
let currentProduct = null;

document.addEventListener('DOMContentLoaded', async () => {
    await loadProductDetail();
    setupSearch();
});

// Load Product Detail
async function loadProductDetail() {
    try {
        const urlParams = new URLSearchParams(window.location.search);
        const productId = urlParams.get('id');

        if (!productId) {
            document.getElementById('productDetail').innerHTML = 
                '<p class="loading">Không tìm thấy sản phẩm</p>';
            return;
        }

        currentProduct = await productAPI.getById(productId);
        renderProductDetail(currentProduct);
    } catch (error) {
        console.error('Error loading product detail:', error);
        document.getElementById('productDetail').innerHTML = 
            '<p class="loading">Không thể tải thông tin sản phẩm</p>';
    }
}

// Render Product Detail
function renderProductDetail(product) {
    const container = document.getElementById('productDetail');
    const imageUrl = product.imageUrl || 'https://via.placeholder.com/500x500?text=No+Image';
    const brand = product.brand || 'Chưa có thông tin';
    const volume = product.volume || 'Chưa có thông tin';
    const origin = product.origin || 'Chưa có thông tin';
    const skinTypes = product.skinType || [];
    const ingredients = product.ingredients || [];
    const rating = product.rating || 0;
    const reviewCount = product.reviewCount || 0;
    const expiryDate = product.expiryDate ? formatDate(product.expiryDate) : 'Chưa có thông tin';

    container.innerHTML = `
        <div class="product-detail-content">
            <div class="product-images">
                <img src="${imageUrl}" alt="${product.name}" class="main-image" id="mainImage"
                     onerror="this.src='https://via.placeholder.com/500x500?text=No+Image'">
                <div class="thumbnail-images">
                    <img src="${imageUrl}" alt="${product.name}" class="thumbnail active"
                         onclick="changeMainImage(this.src)"
                         onerror="this.src='https://via.placeholder.com/80x80?text=No+Image'">
                </div>
            </div>
            
            <div class="product-info">
                <div class="product-brand">${brand}</div>
                <h1>${product.name}</h1>
                
                ${rating > 0 ? `
                    <div class="product-rating">
                        <div>
                            ${generateStars(rating)}
                            <span>${rating.toFixed(1)}</span>
                        </div>
                        <span>(${reviewCount} đánh giá)</span>
                    </div>
                ` : ''}
                
                <div class="product-price">${formatCurrency(product.price)}</div>
                
                <div class="product-specs">
                    <div class="spec-item">
                        <span class="spec-label">Thương hiệu:</span>
                        <span class="spec-value">${brand}</span>
                    </div>
                    <div class="spec-item">
                        <span class="spec-label">Dung tích:</span>
                        <span class="spec-value">${volume}</span>
                    </div>
                    <div class="spec-item">
                        <span class="spec-label">Xuất xứ:</span>
                        <span class="spec-value">${origin}</span>
                    </div>
                    ${skinTypes.length > 0 ? `
                        <div class="spec-item">
                            <span class="spec-label">Loại da:</span>
                            <span class="spec-value">
                                <ul>
                                    ${skinTypes.map(st => `<li>${st}</li>`).join('')}
                                </ul>
                            </span>
                        </div>
                    ` : ''}
                    ${ingredients.length > 0 ? `
                        <div class="spec-item">
                            <span class="spec-label">Thành phần:</span>
                            <span class="spec-value">
                                <ul>
                                    ${ingredients.map(ing => `<li>${ing}</li>`).join('')}
                                </ul>
                            </span>
                        </div>
                    ` : ''}
                    <div class="spec-item">
                        <span class="spec-label">Hạn sử dụng:</span>
                        <span class="spec-value">${expiryDate}</span>
                    </div>
                    <div class="spec-item">
                        <span class="spec-label">Tồn kho:</span>
                        <span class="spec-value">${product.stock > 0 ? `${product.stock} sản phẩm` : 'Hết hàng'}</span>
                    </div>
                </div>
                
                ${product.description ? `
                    <div class="product-description">
                        <h3>Mô tả sản phẩm</h3>
                        <p>${product.description}</p>
                    </div>
                ` : ''}
                
                <div class="product-actions">
                    <div class="quantity-selector">
                        <label>Số lượng:</label>
                        <div class="quantity-controls">
                            <button onclick="decreaseQuantity()">-</button>
                            <input type="number" id="quantity" value="1" min="1" max="${product.stock}" 
                                   onchange="validateQuantity()">
                            <button onclick="increaseQuantity()">+</button>
                        </div>
                    </div>
                </div>
                
                <button class="btn btn-primary btn-add-to-cart" onclick="addToCartFromDetail()" 
                        ${product.stock === 0 ? 'disabled' : ''}>
                    <i class="fas fa-cart-plus"></i> 
                    ${product.stock === 0 ? 'Hết hàng' : 'Thêm vào giỏ hàng'}
                </button>
            </div>
        </div>
    `;
}

// Generate Stars
function generateStars(rating) {
    const fullStars = Math.floor(rating);
    const hasHalfStar = rating % 1 >= 0.5;
    let html = '';
    
    for (let i = 0; i < fullStars; i++) {
        html += '<i class="fas fa-star"></i>';
    }
    
    if (hasHalfStar) {
        html += '<i class="fas fa-star-half-alt"></i>';
    }
    
    const emptyStars = 5 - fullStars - (hasHalfStar ? 1 : 0);
    for (let i = 0; i < emptyStars; i++) {
        html += '<i class="far fa-star"></i>';
    }
    
    return html;
}

// Change Main Image
function changeMainImage(src) {
    document.getElementById('mainImage').src = src;
    document.querySelectorAll('.thumbnail').forEach(thumb => {
        thumb.classList.remove('active');
        if (thumb.src === src) {
            thumb.classList.add('active');
        }
    });
}

// Quantity Controls
function increaseQuantity() {
    const input = document.getElementById('quantity');
    const max = parseInt(input.max);
    const current = parseInt(input.value);
    if (current < max) {
        input.value = current + 1;
    }
}

function decreaseQuantity() {
    const input = document.getElementById('quantity');
    const current = parseInt(input.value);
    if (current > 1) {
        input.value = current - 1;
    }
}

function validateQuantity() {
    const input = document.getElementById('quantity');
    const max = parseInt(input.max);
    const value = parseInt(input.value);
    
    if (value < 1) input.value = 1;
    if (value > max) input.value = max;
}

// Add to Cart from Detail
async function addToCartFromDetail() {
    if (!currentProduct) return;
    
    const quantity = parseInt(document.getElementById('quantity').value) || 1;
    
    try {
        cart.addItem(currentProduct, quantity);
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

// Make functions available globally
window.changeMainImage = changeMainImage;
window.increaseQuantity = increaseQuantity;
window.decreaseQuantity = decreaseQuantity;
window.validateQuantity = validateQuantity;
window.addToCartFromDetail = addToCartFromDetail;

