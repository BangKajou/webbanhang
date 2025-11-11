// API Configuration
const API_BASE_URL = window.location.origin;

// API Helper Functions
const api = {
    async get(url) {
        try {
            const response = await fetch(`${API_BASE_URL}${url}`);
            if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
            return await response.json();
        } catch (error) {
            console.error('API GET Error:', error);
            throw error;
        }
    },

    async post(url, data) {
        try {
            const response = await fetch(`${API_BASE_URL}${url}`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(data)
            });
            if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
            return await response.json();
        } catch (error) {
            console.error('API POST Error:', error);
            throw error;
        }
    },

    async put(url, data) {
        try {
            const response = await fetch(`${API_BASE_URL}${url}`, {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(data)
            });
            if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
            return await response.json();
        } catch (error) {
            console.error('API PUT Error:', error);
            throw error;
        }
    },

    async delete(url) {
        try {
            const response = await fetch(`${API_BASE_URL}${url}`, {
                method: 'DELETE'
            });
            if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
            return await response.json();
        } catch (error) {
            console.error('API DELETE Error:', error);
            throw error;
        }
    }
};

// Product API
const productAPI = {
    getAll: () => api.get('/api/products'),
    getById: (id) => api.get(`/api/products/${id}`),
    getByCategory: (categoryId) => api.get(`/api/products?categoryId=${categoryId}`),
    create: (product) => api.post('/api/products', product),
    update: (id, product) => api.put(`/api/products/${id}`, product),
    delete: (id) => api.delete(`/api/products/${id}`),
    search: (keyword) => api.get(`/api/search?keyword=${encodeURIComponent(keyword)}`),
    getTopProducts: (top = 10) => api.get(`/api/topproducts?top=${top}`)
};

// Category API
const categoryAPI = {
    getAll: () => api.get('/api/categories'),
    getById: (id) => api.get(`/api/categories/${id}`),
    create: (category) => api.post('/api/categories', category),
    update: (id, category) => api.put(`/api/categories/${id}`, category),
    delete: (id) => api.delete(`/api/categories/${id}`)
};

// Order API
const orderAPI = {
    getAll: (userId) => api.get(userId ? `/api/orders?userId=${userId}` : '/api/orders'),
    getById: (id) => api.get(`/api/orders/${id}`),
    create: (order) => api.post('/api/orders', order),
    updateStatus: (id, status) => api.put(`/api/orders/${id}/status`, { status }),
    delete: (id) => api.delete(`/api/orders/${id}`)
};

// Format currency
function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', {
        style: 'currency',
        currency: 'VND'
    }).format(amount);
}

// Format date
function formatDate(dateString) {
    if (!dateString) return '';
    const date = new Date(dateString);
    return date.toLocaleDateString('vi-VN');
}

