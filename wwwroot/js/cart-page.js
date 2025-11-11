// Cart Page Scripts
document.addEventListener('DOMContentLoaded', () => {
    renderCart();
    setupSearch();
});

// Render Cart
function renderCart() {
    const items = cart.getItems();
    const container = document.getElementById('cartItems');
    
    if (!container) return;
    
    if (items.length === 0) {
        container.innerHTML = `
            <div class="empty-cart">
                <i class="fas fa-shopping-cart"></i>
                <h2>Giỏ hàng của bạn đang trống</h2>
                <p>Hãy thêm sản phẩm vào giỏ hàng để tiếp tục mua sắm</p>
                <a href="products.html" class="btn btn-primary" style="margin-top: 1rem;">
                    Mua sắm ngay
                </a>
            </div>
        `;
        updateSummary(0);
        return;
    }
    
    container.innerHTML = items.map(item => `
        <div class="cart-item" data-item-id="${item.id}">
            <img src="${item.imageUrl || 'https://via.placeholder.com/120x120?text=No+Image'}" 
                 alt="${item.name}" 
                 class="cart-item-image"
                 onerror="this.src='https://via.placeholder.com/120x120?text=No+Image'">
            <div class="cart-item-info">
                <h3 class="cart-item-name">${item.name}</h3>
                ${item.brand ? `<div class="cart-item-brand">${item.brand}</div>` : ''}
                <div class="cart-item-price">${formatCurrency(item.price)}</div>
                <div class="cart-item-actions">
                    <div class="quantity-controls">
                        <button onclick="updateCartQuantity('${item.id}', ${item.quantity - 1})">-</button>
                        <input type="number" value="${item.quantity}" min="1" 
                               onchange="updateCartQuantity('${item.id}', parseInt(this.value))">
                        <button onclick="updateCartQuantity('${item.id}', ${item.quantity + 1})">+</button>
                    </div>
                    <button class="btn-remove" onclick="removeFromCart('${item.id}')" title="Xóa">
                        <i class="fas fa-trash"></i>
                    </button>
                </div>
            </div>
        </div>
    `).join('');
    
    updateSummary(cart.getTotal());
}

// Update Cart Quantity
function updateCartQuantity(productId, quantity) {
    cart.updateQuantity(productId, quantity);
    renderCart();
}

// Remove from Cart
function removeFromCart(productId) {
    if (confirm('Bạn có chắc muốn xóa sản phẩm này khỏi giỏ hàng?')) {
        cart.removeItem(productId);
        renderCart();
    }
}

// Update Summary
function updateSummary(total) {
    const subtotalEl = document.getElementById('subtotal');
    const totalEl = document.getElementById('total');
    
    if (subtotalEl) subtotalEl.textContent = formatCurrency(total);
    if (totalEl) totalEl.textContent = formatCurrency(total);
}

// Checkout
async function checkout() {
    const items = cart.getItems();
    
    if (items.length === 0) {
        alert('Giỏ hàng của bạn đang trống!');
        return;
    }
    
    // Get shipping address from user
    const address = prompt('Vui lòng nhập địa chỉ giao hàng:');
    
    if (!address || address.trim() === '') {
        alert('Vui lòng nhập địa chỉ giao hàng!');
        return;
    }
    
    // Create order
    const order = {
        userId: localStorage.getItem('userId') || 'guest', // You can implement user authentication later
        items: items.map(item => ({
            productId: item.id,
            productName: item.name,
            quantity: item.quantity,
            price: item.price
        })),
        shippingAddress: address.trim(),
        status: 'Pending'
    };
    
    try {
        const result = await orderAPI.create(order);
        alert('Đặt hàng thành công! Mã đơn hàng: ' + (result.id || 'N/A'));
        cart.clear();
        window.location.href = 'index.html';
    } catch (error) {
        console.error('Error creating order:', error);
        alert('Có lỗi xảy ra khi đặt hàng. Vui lòng thử lại!');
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
window.updateCartQuantity = updateCartQuantity;
window.removeFromCart = removeFromCart;
window.checkout = checkout;

